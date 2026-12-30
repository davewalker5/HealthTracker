"""Convert English-language Hilo PDF reports to Health Tracker CSV.

Usage: hilo-to-csv --pdf report.pdf --person-id 1 --name "Example Person"

Reads the DATE TIME SBP DBP HR tables, ignoring introductory pages.
The CSV uses local report times and defaults to Hilo Band for regular readings
and Hilo Cuff for readings marked as calibration. Identical timestamps are retained.
"""

import argparse
import csv
import re
import sys
from datetime import date, time
from pathlib import Path

import pdfplumber

FIELDS = (
    "Person ID",
    "Name",
    "Date",
    "Systolic",
    "Diastolic",
    "Assessment",
    "Manufacturer",
    "Device Name",
    "Device Model",
    "Serial Number",
    "Pulse",
)
HEADER = ("DATE", "TIME", "SBP", "DBP", "HR")
MONTH_NAMES = (
    "January February March April May June July August September October "
    "November December"
).split()
MONTHS = {name.lower(): number for number, name in enumerate(MONTH_NAMES, 1)}
ROW = re.compile(
    r"(\d{1,2})\s+([A-Za-z]+),?\s+(\d{4}|\d{2})\s+"
    r"(\d{1,2}):(\d{2})\s+(\d+)\s+(\d+)"
    r"(?:\s+(\d+|[-–—]|N/A))?",
    re.IGNORECASE,
)
FOOTER = re.compile(
    r"Calibration with cuff|Cuff measurement|On demand phone measurement|"
    r"This report was offered|For any inquiries",
    re.IGNORECASE,
)


def word_lines(page):
    """Group PDF words into physical lines, tolerant of small y differences."""
    lines = []
    for word in sorted(page.extract_words(), key=lambda w: w["top"]):
        if not lines or word["top"] - lines[-1][0]["top"] > 2:
            lines.append([word])
        else:
            lines[-1].append(word)

    return [sorted(line, key=lambda w: w["x0"]) for line in lines]


def parse_row(line):
    match = ROW.fullmatch(line.strip())
    if not match:
        raise ValueError(f"Unrecognised measurement row: {line!r}")

    day, month, year, hour, minute, sbp, dbp, pulse = match.groups()
    year = int(year) + (2000 if len(year) == 2 else 0)
    try:
        measured_date = date(year, MONTHS[month.lower()], int(day))
        measured_time = time(int(hour), int(minute))
    except (KeyError, ValueError) as exc:
        raise ValueError(f"Invalid date/time in row: {line!r}") from exc

    return (
        measured_date,
        measured_time,
        int(sbp),
        int(dbp),
        int(pulse) if pulse and pulse.isdigit() else "",
    )


def calibration_icon_centres(page):
    """Find placements of the image used in the calibration legend."""
    labels = page.search("Calibration with cuff", regex=False, return_chars=False)
    for label in labels:
        # The legend icon sits immediately to the left of its label.
        icon = max(
            (
                image
                for image in page.images
                if 0 <= label["x0"] - image["x1"] <= 2 * (label["bottom"] - label["top"])
                and label["top"] <= (image["top"] + image["bottom"]) / 2 <= label["bottom"]
            ),
            key=lambda image: image["x1"],
            default=None,
        )
        if icon is not None:
            return [
                ((image["x0"] + image["x1"]) / 2, (image["top"] + image["bottom"]) / 2)
                for image in page.images
                if image["stream"] is icon["stream"]
            ]

    return []


def extract_page(page):
    """Locate the table header(s), then read each column independently."""
    lines = word_lines(page)
    for line in lines:
        labels = [w["text"].upper() for w in line]
        starts = [
            i
            for i in range(len(labels) - len(HEADER) + 1)
            if tuple(labels[i : i + len(HEADER)]) == HEADER
        ]
        if starts:
            break
    else:
        # Do not silently skip a page explicitly labelled as a data table.
        if (
            "blood pressure & heart rate measurements"
            in (page.extract_text() or "").lower()
        ):
            raise ValueError("Measurement heading found but table headers missing")

        return None

    headers = [line[i : i + len(HEADER)] for i in starts]
    top = max(w["bottom"] for h in headers for w in h) + 0.5

    # End the table before its measurement-type legend or report footer.
    bottom = page.bbox[3]
    for other_line in lines:
        y = min(w["top"] for w in other_line)
        if y > top and FOOTER.search(" ".join(w["text"] for w in other_line)):
            bottom = min(bottom, y - 0.5)

    calibration_icons = calibration_icon_centres(page)
    rows = []
    for i, header in enumerate(headers):
        left = max(page.bbox[0], header[0]["x0"] - 2)
        right = (
            headers[i + 1][0]["x0"] - 2
            if i + 1 < len(headers)
            else min(page.bbox[2], header[-1]["x1"] + 24)
        )
        # Separate the columns rather than relying on PDF reading order.
        region = page.crop((left, top, right, bottom))
        icon_rows = [
            y
            for x, y in calibration_icons
            if header[-1]["x1"] <= x < right and top <= y < bottom
        ]
        for row in region.extract_text_lines(
            x_tolerance=2, y_tolerance=2, return_chars=False
        ):
            try:
                is_calibration = any(row["top"] <= y <= row["bottom"] for y in icon_rows)
                rows.append((*parse_row(row["text"]), is_calibration))
            except ValueError as exc:
                raise ValueError(f"Table {i + 1}: {exc}") from exc

    if not rows:
        raise ValueError("Table headers found, but no measurements extracted")

    return rows


def extract_readings(pdf_path):
    rows = []
    with pdfplumber.open(pdf_path) as pdf:
        for number, page in enumerate(pdf.pages, 1):
            try:
                page_rows = extract_page(page)
                if page_rows is not None:
                    rows.extend(page_rows)
            except ValueError as exc:
                raise ValueError(f"PDF page {number}: {exc}") from exc

    if not rows:
        raise ValueError("No Hilo measurement tables found in the PDF")
    # Stable sort: preserve source order for identical timestamps.
    return sorted(rows, key=lambda row: (row[0], row[1]))


def main():
    parser = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    parser.add_argument(
        "-p", "--pdf", type=Path, required=True, help="Input Hilo PDF report"
    )
    parser.add_argument("-c", "--csv", type=Path, help="Output CSV path")
    parser.add_argument(
        "-f", "--force", action="store_true", help="Overwrite an existing CSV"
    )
    parser.add_argument(
        "-pid", "--person-id", type=int, required=True, help="Health Tracker person ID"
    )
    parser.add_argument(
        "-n", "--name", required=True, help="Name of the person in Health Tracker"
    )
    parser.add_argument(
        "-m", "--manufacturer", default="AKTIIA", help="Registered manufacturer"
    )
    parser.add_argument(
        "-bdn", "--band-device-name", default="Hilo Band", help="Registered device name"
    )
    parser.add_argument(
        "-cdn", "--cuff-device-name", default="Hilo Cuff",
        help="Registered device name for calibration readings (default: %(default)s)",
    )
    args = parser.parse_args()
    if not 0 < args.person_id <= 2_147_483_647:
        parser.error("--person-id must be a positive 32-bit integer")

    name = args.name.strip()
    manufacturer = args.manufacturer.strip()
    if not name or not manufacturer:
        parser.error("--name and --manufacturer must not be blank")

    band_device_name = args.band_device_name.strip()
    if not band_device_name:
        parser.error("--band-device-name must not be blank")

    cuff_device_name = args.cuff_device_name.strip()
    if not cuff_device_name:
        parser.error("--cuff-device-name must not be blank")

    output = args.csv or args.pdf.with_suffix(".csv")

    if args.pdf.resolve() == output.resolve():
        parser.error("Input and output must be different files")

    try:
        # Validate every page before opening the output file.
        readings = extract_readings(args.pdf)
        with output.open(
            "w" if args.force else "x", encoding="utf-8", newline=""
        ) as stream:
            writer = csv.writer(stream)
            writer.writerow(FIELDS)
            # The importer requires every field in a data row to be quoted.
            writer = csv.writer(stream, quoting=csv.QUOTE_ALL)
            for measured_date, measured_time, systolic, diastolic, pulse, is_calibration in readings:
                month = MONTH_NAMES[measured_date.month - 1][:3]
                timestamp = (
                    f"{measured_date.day:02d}-{month}-{measured_date.year:04d} "
                    f"{measured_time:%H:%M:%S}"
                )
                writer.writerow(
                    (
                        args.person_id,
                        name,
                        timestamp,
                        systolic,
                        diastolic,
                        "",
                        manufacturer,
                        cuff_device_name if is_calibration else band_device_name,
                        "",
                        "",
                        pulse,
                    )
                )
    except Exception as exc:
        print(f"Error: {exc}", file=sys.stderr)
        return 1

    print(f"Exported {len(readings)} measurements to {output}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
