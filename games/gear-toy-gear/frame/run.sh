#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
export SDL_VIDEO_DRIVER=dummy
export LD_LIBRARY_PATH="$PWD/native${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
exec ./GearToyGear --backend openxr "$@"
