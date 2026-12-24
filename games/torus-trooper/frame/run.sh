#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
export SDL_VIDEO_DRIVER=dummy
export LUB_NATIVE_LIB="$PWD/native/liblub.so"
export LD_LIBRARY_PATH="$PWD/native${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
options=(--backend openxr "$@" ${LUB_PROFILE:+-- profile})
case "${LUB_RUNTIME:-coreclr}" in
    coreclr) exec taskset -c 2-7 ./TorusTrooper "${options[@]}" ;;
    tcs2c) exec taskset -c 2-7 ./TorusTrooper-c "${options[@]}" ;;
    *) echo "LUB_RUNTIME must be coreclr or tcs2c" >&2; exit 2 ;;
esac
