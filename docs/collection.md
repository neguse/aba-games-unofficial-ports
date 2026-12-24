# ABA Games collection

The collection contains all thirteen games. `./run.sh` opens the Linux desktop
selector; `./run.sh --vr` opens the selector in OpenXR. Select a game with the
arrow keys, controller stick or D-pad, then press Enter, A or the right VR
trigger. Mouse selection is also available on desktop.

Return to the list with F12, controller Back + Start, or both VR stick clicks.
This ends the current game session and saves its normal persistent data. It does
not add a pause state or change the game's rules. Escape and the original pause
buttons keep their original in-game meanings. From the list, Escape or B exits.

GearToyGear, Torus Trooper and Mazer Mayhem retain their existing VR views.
The other ten games appear on an anchored 2D screen. R recenters the selector.
The desktop window and OpenXR session remain alive while switching.

The collection is itself a lub game (`native/Collection.cs`). Its C# and that of
the thirteen games are each turned to C and linked with lub into one program,
`native/aba-games`, which needs no .NET. The list opens a game as an app inside
it (`App.Use`), so every game starts with fresh state and has its own files,
sounds and GPU resources. A game that is left has one last frame, in which it
writes its record; its sounds and GPU resources are released with it. A game
that stops on an error returns to the list, which shows the error.

Each game saves to its own directory, `$XDG_DATA_HOME/<game id>/` (by default
`~/.local/share/<game id>/`), the same place as the existing native games.
Do not delete these directories when updating the game files.

## Build

Use .NET SDK 11, Python 3.12, FFmpeg, CMake, Ninja, a C/C++ compiler and the
development packages that the `collection` job of `.github/workflows/release.yml`
installs on Ubuntu.

```
bash tools/setup_lub.sh
python3 tools/prepare_collection_assets.py --lub .cache/lub
python3 tools/build_collection.py --lub .cache/lub
```

The first command gets the pinned lub, and the second one gets the originals and
makes the C# and the assets of them. The third one compiles the program and
writes the package to `build/collection/publish/`. Keep the native libraries,
per-game data, fonts, all license files and `source.tar.gz` together. Nothing is
installed or registered in Steam.

The package is for the architecture of the machine that builds it, and needs
its GLIBC or a newer one. The workflow builds the packages for x64 and ARM64 on
Ubuntu 24.04 and keeps them as the artifacts `collection-linux-x64` and
`collection-linux-arm64`. They need GLIBC 2.39 and GLIBCXX 3.4.32, which comes
from inspecting the binaries, not from testing a particular SteamOS image.

`native/THIRD_PARTY_NOTICES.txt`, the notices inside the sources of the native
libraries, comes from lub's list for its ARM64 libraries and is in the ARM64
package only.

A release still has the three previously released games only, and Click-to-Install
installs only them. Building the collection never changes a Steam library.

## Source

Masashikun Hi! is GPL-2.0-or-later and is linked into `native/aba-games` with
everything else, so the program as a whole is distributed under the GPL, and the
package has the source of all of it: `source.tar.gz`, with `SOURCE-README.txt`
on how to build the program from it. The other games, ODE and lub keep their own
licenses.

The archive has the files that Git tracks here and in lub, the originals without
their programs and sounds, and ODE. `tools/build_collection.py` stops at a file
that Git neither tracks nor ignores, because the archive would lack it.

## Check

```
python3 tools/check_collection_package.py build/collection/publish --rid linux-x64
python3 tools/check_collection.py
python3 tools/check_collection_source.py
```

The first one verifies the final file set, ELF architectures, audio/images and
dependency metadata. The second one plays a package for the machine it runs on,
without a window and on a device that draws with the CPU: it opens every game,
returns to the list, opens one again, and reads what they saved. The third one
builds the program again from `source.tar.gz` and compares it with the one in
the package, on the machine that built it.

Desktop builds use Vulkan, on Wayland or X11. VR needs an active OpenXR runtime
and uses the existing dummy-window OpenXR path. Neither a Steam Deck nor a Steam
Frame was used to check this package.

## Web

The web root is the thirteen-game list. Each game is launched in its own frame.
Use the visible return button or Alt+Escape to leave the game; browser Back also
returns to the list. Each return shuts the game down before discarding its
frame. Original save keys are retained.
