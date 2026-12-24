#!/usr/bin/env python3
"""Build the native collection: one program with the list of native/ and its games, the libraries it loads, and the assets of the games.

Prepare the games first, with tools/prepare_collection_assets.py. The package is made anew in build/collection/publish/, for the kind of
machine that builds it. Nothing is installed, and no Steam library is changed.
"""
import argparse
import json
import os
from pathlib import Path
import platform
import shutil
import subprocess
import sys
import tempfile
from compile_collection import BUILD, compile_collection
from lub_tools import NATIVE
from mucade_ode import fetch as fetch_ode
from prepare_collection_assets import ASSETS

ROOT = Path(__file__).resolve().parent.parent
OUTPUT = ROOT / 'build/collection/publish'
PROGRAM = 'aba-games'
# The source of the program, by commit. The GPL of Masashikun Hi!, which is linked into it, asks to say where the source is.
SOURCE = 'https://github.com/neguse/aba-games-unofficial-ports/tree/'
# What the program loads. The engine is not among it: it is in the program.
LIBRARIES = [name for name in NATIVE if name != 'liblub.so']
RID = 'linux-arm64' if platform.machine() in ('aarch64', 'arm64') else 'linux-x64'


def copy_libraries(lub, native):
    for name in LIBRARIES:
        built = lub / 'third_party/slang' if 'slang' in name else BUILD / 'lub/deps'
        shutil.copy2(built / 'lib' / name, native / name)


def copy_licenses(lub, native):
    """The licenses of what is linked into the program and of the libraries it loads. Those of the games are in their folders."""
    for name in ['LICENSE', 'THIRD_PARTY_LICENSES.md']:
        shutil.copy2(lub / name, native / f'LUB-{name}')
    for path in sorted((lub / 'third_party').glob('*/*')):
        if path.is_file() and ('LICENSE' in path.name or 'NOTICES' in path.name):
            target = native / 'licenses' / path.parent.name / path.name
            target.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(path, target)
    ode, _ = fetch_ode()
    for path in ode.glob('LICENSE*.TXT'):
        shutil.copy2(path, native / f'ODE-{path.name}')
    if RID == 'linux-arm64':
        # The notices that only the sources of the libraries have. The tool of lub knows the set of its ARM64 build, where the engine is
        # liblub.so. Here the program has the engine in it.
        with tempfile.TemporaryDirectory() as folder:
            for name in NATIVE:
                shutil.copy2(native / (name if name in LIBRARIES else PROGRAM), Path(folder) / name)
            subprocess.run([sys.executable, str(lub / 'tools/package-frame-licenses.py'), folder], check=True)
            shutil.copy2(Path(folder) / 'THIRD_PARTY_NOTICES.txt', native / 'THIRD_PARTY_NOTICES.txt')


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('--lub', type=Path, required=True, help='a lub checkout')
    lub = parser.parse_args().lub.resolve()
    os.chdir(ROOT)
    catalog = json.loads(Path('native/catalog.json').read_text())
    commit = subprocess.check_output(['git', 'rev-parse', 'HEAD'], text=True).strip()
    compile_collection(lub, catalog, BUILD / PROGRAM)
    shutil.rmtree(OUTPUT, ignore_errors=True)
    native = OUTPUT / 'native'
    native.mkdir(parents=True)
    shutil.copy2(BUILD / PROGRAM, native / PROGRAM)
    copy_libraries(lub, native)
    copy_licenses(lub, native)
    for game in catalog:
        shutil.copytree(ASSETS / game['id'], OUTPUT / 'games' / game['id'])
    fonts = lub / 'samples/21_iroha/data/fonts'
    for path, name in [(Path('native/collection.slang'), 'collection.slang'), (Path('native/run.sh'), 'run.sh'), (Path('docs/collection.md'), 'README.md'),
                       (fonts / 'MPLUS1p-subset.ttf', 'font.ttf'), (fonts / 'MPLUS1p-OFL.txt', 'FONT-LICENSE.txt')]:
        shutil.copy2(path, OUTPUT / name)
    (OUTPUT / 'run.sh').chmod(0o755)
    (OUTPUT / 'package.json').write_text(json.dumps({'runtime': RID, 'source': SOURCE + commit, 'games': catalog}, indent=2))
    print(OUTPUT)


if __name__ == '__main__':
    main()
