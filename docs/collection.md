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

The collection is itself a lub game (`native/Collection.cs`). It opens each
game, compiled to its own module, as an app inside it (`App.Use`), so every
game starts with fresh state and has its own files, sounds and GPU resources.
A game that is left has one last frame, in which it writes its record; its
sounds and GPU resources are released with it. A game that stops on an error
returns to the list, which shows the error.

Each game saves to its own directory, `$XDG_DATA_HOME/<game id>/` (by default
`~/.local/share/<game id>/`), the same place as the existing native games.
Do not delete these directories when updating the game files.

## Build

Use .NET SDK 11 and the pinned lub checkout (`tools/setup_lub.sh`).
Prepare assets using `tools/build.py`, then unpack the lub release of the same
revision for the target, `lub-linux-x64.tar.gz` or `lub-linux-arm64.tar.gz`.
It provides the player and its native libraries.

```
python3 tools/build_collection.py --lub .cache/lub --native ../lub --rid linux-x64
```

The games and the list are bytecode, which is the same on every machine. The
native files are lub, the libraries it loads and `Ode.so`, the physics of
Mu-cade. `tools/build_mucade_native.py` builds `Ode.so` for the machine it runs
on; for another architecture, use `--physics` with a prebuilt library that has
its ODE license files beside it. The builder checks ELF architectures and does
not install or register anything in Steam. `--game` builds a package with a
part of the list, and `--bytecode-only` leaves `native/` out; neither is a
release package.

The output is `build/collection/publish/`. Keep the native libraries, per-game
data, fonts and all license files together. `native/THIRD_PARTY_NOTICES.txt`,
the notices inside the sources of the native libraries, comes from lub's list
for its ARM64 libraries and is in the ARM64 package only.

The existing Click-to-Install entry and release workflow still describe and
package the three previously released games. They do not install this new
collection or register it in Steam. The collection is currently a separately
built review candidate; its release jobs and easy-install path need updating
before an RC is published. Building the candidate never changes a Steam library.

Native assets can be prepared independently of the WebAssembly build:

```
python3 tools/prepare_collection_assets.py --lub .cache/lub
python3 tools/build_collection.py --lub .cache/lub --dist build/collection-assets --native ../lub --rid linux-x64
```

## Check

`tools/check_collection_package.py` verifies the final file set, ELF
architectures, audio/images and dependency metadata. `tools/check_collection.py`
plays a package for the machine it runs on, without a window and on a device
that draws with the CPU: it opens every game, returns to the list, opens one
again, and reads what they saved.

```
python3 tools/check_collection_package.py build/collection/publish --rid linux-x64
python3 tools/check_collection.py
```

The native files of lub v0.2.0-rc.9 for x64 and ARM64 require GLIBC 2.39,
GLIBCXX 3.4.32 and CXXABI 1.3.9 or newer. These requirements come from
inspecting the binaries, not from testing a particular SteamOS image. An older
Linux baseline needs the native files rebuilt against its sysroot and C++
toolchain; changing a user's system libraries is not part of installation.

Desktop builds use Vulkan, on Wayland or X11. VR needs an active OpenXR runtime
and uses the existing dummy-window OpenXR path. Neither a Steam Deck nor a Steam
Frame was used to check this package.

## Web

The web root is the thirteen-game list. Each game is launched in its own frame.
Use the visible return button or Alt+Escape to leave the game; browser Back also
returns to the list. Each return shuts the game down before discarding its
frame. Original save keys are retained.
