using HealthTracker.DataExchange.Entities;
using HealthTracker.DataExchange.Exceptions;
using HealthTracker.Entities.Interfaces;

namespace HealthTracker.DataExchange.Import
{
    public abstract class DeviceMeasurementImporter<T> : MeasurementImporter<T> where T : ExportableDeviceMeasurement
    {
        private static readonly StringComparer _nameComparer = StringComparer.OrdinalIgnoreCase;

        private static readonly EqualityComparer<(string Manufacturer, string Name)> _deviceNameComparer =
            EqualityComparer<(string Manufacturer, string Name)>.Create(
                (left, right) => _nameComparer.Equals(left.Manufacturer, right.Manufacturer)
                              && _nameComparer.Equals(left.Name, right.Name),
                key => HashCode.Combine(_nameComparer.GetHashCode(key.Manufacturer), _nameComparer.GetHashCode(key.Name)));

        private ILookup<(string Manufacturer, string Name), int> _deviceIds;

        /// <summary>Creates an importer for readings with optional measurement devices.</summary>
        /// <param name="factory">The business logic factory.</param>
        /// <param name="format">The expected CSV record format.</param>
        protected DeviceMeasurementImporter(IHealthTrackerFactory factory, string format) : base(factory, format, true)
        {
        }

        /// <inheritdoc />
        public override Task ImportAsync(IEnumerable<string> records)
        {
            // Materialise the logical records once so both passes validate and import the same input.
            return base.ImportAsync(JoinQuotedRecords(records).ToList());
        }

        /// <summary>Reassembles quoted records that span physical lines.</summary>
        /// <param name="lines">The input lines, including the header.</param>
        /// <returns>The complete records.</returns>
        private static IEnumerable<string> JoinQuotedRecords(IEnumerable<string> lines)
        {
            string pending = null;
            var first = true;
            foreach (var line in lines)
            {
                if (!first && pending == null && string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                first = false;
                pending = pending == null ? line : pending + "\n" + line;
                if (pending.Count(character => character == '"') % 2 == 0)
                {
                    yield return pending;
                    pending = null;
                }
            }

            if (pending != null)
            {
                // Leave an unfinished record for the usual CSV format validation.
                yield return pending;
            }
        }

        /// <summary>Loads the people and registered devices used during validation.</summary>
        protected override async Task Prepare()
        {
            await base.Prepare();
            var devices = await _factory.MeasurementDevices.ListAsync(1, int.MaxValue);
            _deviceIds = devices.ToLookup(device => (device.Manufacturer.Name, device.Name), device => device.Id, _deviceNameComparer);
        }

        /// <summary>Checks the required fields for a reading that specifies a device.</summary>
        /// <param name="measurement">The reading being validated.</param>
        /// <param name="recordCount">The record number in the input.</param>
        protected void ValidateDevice(T measurement, int recordCount)
        {
            if (!HasDeviceDetails(measurement))
            {
                return;
            }

            ValidateField<string>(value => !string.IsNullOrWhiteSpace(value), measurement.Manufacturer, "Manufacturer", recordCount);
            ValidateField<string>(value => !string.IsNullOrWhiteSpace(value), measurement.DeviceName, "Device Name", recordCount);
            var key = (measurement.Manufacturer, measurement.DeviceName);
            ValidateField<(string, string)>(_deviceIds.Contains, key, "Manufacturer / Device Name", recordCount);
            if (_deviceIds[key].Skip(1).Any())
            {
                throw new InvalidFieldValueException(
                    $"Multiple devices match '{measurement.DeviceName}' by '{measurement.Manufacturer}' at record {recordCount}");
            }
        }

        /// <summary>Gets the ID associated with the validated device details.</summary>
        /// <param name="measurement">The validated reading.</param>
        /// <returns>The registered device ID, or null if no device was specified.</returns>
        protected int? GetDeviceId(T measurement)
            => HasDeviceDetails(measurement) ? _deviceIds[(measurement.Manufacturer, measurement.DeviceName)].Single() : null;

        /// <summary>Checks whether the input specifies any device detail.</summary>
        /// <param name="measurement">The reading to check.</param>
        /// <returns>Whether any device field contains a value.</returns>
        private static bool HasDeviceDetails(T measurement)
            => !string.IsNullOrWhiteSpace(measurement.Manufacturer)
            || !string.IsNullOrWhiteSpace(measurement.DeviceName)
            || !string.IsNullOrWhiteSpace(measurement.DeviceModel)
            || !string.IsNullOrWhiteSpace(measurement.SerialNumber);
    }
}
