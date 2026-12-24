#!/usr/bin/env sh
set -eu
cd "$(dirname -- "$0")"
mode="${ABA_MODE:-desktop}"
case "${1:-}" in
  --vr) mode=vr; shift ;;
  --desktop) mode=desktop; shift ;;
esac
case "$mode" in
  vr) backend=openxr; export SDL_VIDEO_DRIVER=dummy ;;
  desktop) backend=vulkan; unset SDL_VIDEO_DRIVER ;;
  *) printf 'Unknown ABA_MODE: %s\n' "$mode" >&2; exit 2 ;;
esac
if [ -f native/Ode.so ]; then set -- --extension native/Ode.so -- "$@"; else set -- -- "$@"; fi
exec native/lub Collection.tcsb --backend "$backend" "$@"
