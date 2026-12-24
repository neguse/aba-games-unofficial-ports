"""The source of the collection's program, which goes with the package.

Masashikun Hi! is under the GPL, and the program has it linked with everything else, so the source of all of the program goes with it.
"""
import io
import json
from pathlib import Path
import subprocess
import tarfile
from originals import ARCHIVES, UNPACKED

FOLDER = 'aba-games-source'
# What the build of lub does not read: the documents, the samples and the site. The font of the list comes from a sample.
LUB_LEFT_OUT = ('docs/', 'samples/', 'web/')
LUB_FONT = 'samples/21_iroha/data/fonts/'
# What nothing in the program is made of: the programs of the originals and their sound, which the package has as files.
# The length of the music of Wok is in its C#.
ORIGINAL_LEFT_OUT = {'.exe', '.dll', '.lib', '.a', '.obj', '.res', '.wav', '.mp3', '.ogg'}

README = '''The source of native/aba-games
==============================

native/aba-games is one program: the list, its thirteen games, the physics of
Mu-cade (ODE) and lub, the engine. Masashikun Hi! is GPL-2.0-or-later, so the
program as a whole is distributed under the GPL. Its other parts are under
licenses that the GPL allows, which stay valid for them: see LICENSE,
games/*/LICENSE.txt, the documents in .cache/original/ and the licenses in
.cache/lub/.

This archive has the layout of the repository, with what the build downloads
in .cache/:

    .cache/original/       the originals, without their programs and sounds
    .cache/ode-0.5.0.tar.gz
    .cache/lub/            lub, without its documents, samples and site

Build
-----
Requirements: Linux, Python 3.12+, .NET SDK 11, CMake 3.22+, Ninja, a C/C++
compiler and the development packages that SDL3, OpenXR and Vulkan need
(.github/workflows/release.yml lists them for Ubuntu).

    python3 tools/originals.py
    python3 tools/compile_collection.py --lub .cache/lub --executable aba-games

The first command makes the C# of the games from the originals. The second one
turns all the C# to C and links it with lub. aba-games replaces
native/aba-games of the package.

The program loads SDL, the OpenXR loader and the Slang compiler from its own
folder. The first two are built from .cache/lub/third_party/ on the way, into
build/collection/c/lub/deps/lib/. The build downloads the release of Slang,
whose source is https://github.com/shader-slang/slang/tree/v2026.24.2
(Apache-2.0 WITH LLVM-exception).

If you give the program to others, give them this archive too, with your
changes in it.
'''


def tracked(repository):
    """The files that Git tracks, with those of the submodules. No history goes along.

    A new file that Git does not know is an error: the build may have taken it, and the archive would go without it.
    """
    def names(*options):
        return [name for name in subprocess.check_output(['git', '-C', str(repository), 'ls-files', '-z', *options]).decode().split('\0') if name]
    new = names('--others', '--exclude-standard')
    if new:
        raise ValueError(f'{repository}: add these files to Git, or remove them: {", ".join(new)}')
    return [name for name in names('--recurse-submodules') if (repository / name).is_file() and not (repository / name).is_symlink()]


def sources(root, lub):
    """The files that the program is made of, by their names in the archive."""
    files = {name: root / name for name in tracked(root)}
    for name in tracked(lub):
        if not name.startswith(LUB_LEFT_OUT) or name.startswith(LUB_FONT):
            files[f'.cache/lub/{name}'] = lub / name
    for _, _, folder in ARCHIVES.values():
        top = UNPACKED / Path(folder).parts[0]
        for path in sorted((root / top).rglob('*')):
            if path.is_file() and (path.suffix.lower() not in ORIGINAL_LEFT_OUT or folder == 'wok'):
                files[path.relative_to(root).as_posix()] = path
    files['.cache/ode-0.5.0.tar.gz'] = root / '.cache/ode-0.5.0.tar.gz'
    return files


def write_source(files, lub, output):
    """Write source.tar.gz, with the `files` of sources(), and SOURCE-README.txt into `output`."""
    revision = subprocess.check_output(['git', '-C', str(lub), 'rev-parse', 'HEAD'], text=True).strip()
    with tarfile.open(output / 'source.tar.gz', 'w:gz') as archive:
        def put(name, data, mode=0o644):
            entry = tarfile.TarInfo(f'{FOLDER}/{name}')
            entry.size, entry.mode = len(data), mode
            archive.addfile(entry, io.BytesIO(data))
        put('SOURCE-README.txt', README.encode())
        put('DEPENDENCIES.json', json.dumps({'lub': revision}, indent=2).encode())
        for name, path in files.items():
            put(name, path.read_bytes(), 0o755 if path.stat().st_mode & 0o100 else 0o644)
    (output / 'SOURCE-README.txt').write_text(README, encoding='utf-8')
