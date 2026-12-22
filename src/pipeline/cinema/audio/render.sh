#!/bin/bash
# Standalone cinema pass. Prior master.wav and sfx.wav are read-only references.
set -eu
cd "$(dirname "$0")"
python_bin="${CINEMA_PYTHON:-$PWD/../../../suri07/render-env/bin/python}"
"$python_bin" mix_cinema.py > mix.log
"$python_bin" meter.py master.wav > regions.log
cat mix.log
