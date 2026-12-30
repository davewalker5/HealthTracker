#!/usr/bin/env bash

# Example Usage:
# tools/scripts/run-hilo.sh --pdf report.pdf --person-id 1 --name "Example Person" --device-name "My Hilo Band"

set -e

PROJECT_ROOT=$(cd -- "$(dirname -- "$0")/.." && pwd -P)
exec "$PROJECT_ROOT/venv/bin/python" -m hilo "$@"
