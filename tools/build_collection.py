#!/usr/bin/env python3
"""Build the native collection: the list of native/, the games it opens, and the lub that runs them.

Prepare the data and the assets of the games first, with tools/build.py or tools/prepare_collection_assets.py.
--native is an unpacked release of lub for the target (lub-linux-x64.tar.gz or lub-linux-arm64.tar.gz) of the revision of --lub.
Nothing is installed, and no Steam library is changed.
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
from build_mucade_native import build as build_ode
from compile_game import sources
from lub_tools import NATIVE, program, tcs

ROOT = Path(__file__).resolve().parent.parent
# What native/ of the package has of lub: the player, in place of the engine as a library, and what it loads.
RUNTIME = ['lub', *(name for name in NATIVE if name != 'liblub.so')]
MACHINES = {'linux-x64': 62, 'linux-arm64': 183}


def bytecode(lub, files, output):
    """Write the module that lub runs. The paths in it, which a stopped game shows, are the ones from the root of the repository."""
    output.parent.mkdir(parents=True, exist_ok=True)
    subprocess.run([*tcs(lub), 'vm', str(output), *program(Path(os.path.relpath(lub)), files)], check=True)


def catalog_source(catalog):
    """Write the catalog as the C# class Catalog."""
    lines = ['static class Catalog', '{', '    public static readonly List<GameInfo> Games = [']
    lines += [f'        new GameInfo({json.dumps(game["id"])}, {json.dumps(game["title"], ensure_ascii=False)}, {json.dumps(game["vr"])}),' for game in catalog]
    path = Path('build/collection/Catalog.cs')
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text('\n'.join([*lines, '    ];', '}', '']), encoding='utf-8')
    return path


def copy_assets(game, dist, output):
    source = dist if game == 'tumiki' else dist / game
    for name in ['audio', 'images', 'fonts']:
        shutil.rmtree(output / name, ignore_errors=True)
        if (source / name).is_dir():
            shutil.copytree(source / name, output / name)
    names = ['LICENSE.txt']
    if game == 'masashikun-hi':
        names += ['source.tar.gz', 'SOURCE-README.txt']
    files = [source / name for name in names]
    if game in ['gear-toy-gear', 'mazer-mayhem']:
        files += [Path('games') / game / 'game.vs.slang', Path('games') / game / 'game.fs.slang', Path('games/frame/scene.output.slang')]
    elif game == 'torus-trooper':
        files += sorted(Path('games/torus-trooper/frame').glob('mesh.*.slang'))
    for path in files:
        if not path.is_file():
            raise FileNotFoundError(f'{path}: run tools/prepare_collection_assets.py first')
        shutil.copy2(path, output / path.name)


def check_machine(path, rid):
    header = path.read_bytes()[:20]
    if header[:4] != b'\x7fELF' or int.from_bytes(header[18:20], 'little') != MACHINES[rid]:
        raise ValueError(f'{path} is not for {rid}')


def copy_ode(lub, physics, rid, native):
    """The ODE of Mu-cade with its licenses."""
    if physics:
        for path in [physics, *physics.parent.glob('ODE-LICENSE*.TXT')]:
            shutil.copy2(path, native / path.name)
    else:
        build_ode(lub, native / 'Ode.so', os.environ.get('CC', 'cc'), os.environ.get('CXX', 'c++'))
    check_machine(native / 'Ode.so', rid)


def copy_player(lub, release, rid, native):
    """The player with what it loads, and the licenses of them all."""
    revision = subprocess.check_output(['git', '-C', str(lub), 'rev-parse', 'HEAD'], text=True).strip()
    if (release / 'COMMIT').read_text().strip() != revision:
        raise ValueError(f'{release} is not the release of the lub that compiles the games ({revision})')
    for name in RUNTIME:
        check_machine(release / 'bin' / name, rid)
        shutil.copy2(release / 'bin' / name, native / name)
    for name in ['LICENSE', 'THIRD_PARTY_LICENSES.md']:
        shutil.copy2(release / name, native / f'LUB-{name}')
    # The release brings the licenses that are not in the checkout, the checkout those of the sources that are linked in.
    for folder in [release / 'third_party', lub / 'third_party']:
        for path in sorted(folder.glob('*/*')):
            if path.is_file() and ('LICENSE' in path.name or 'NOTICES' in path.name):
                target = native / 'licenses' / path.parent.name / path.name
                target.parent.mkdir(parents=True, exist_ok=True)
                shutil.copy2(path, target)
    if rid == 'linux-arm64':
        # The notices that only the sources of the libraries have. The tool of lub knows the ones of its ARM64 build.
        with tempfile.TemporaryDirectory() as folder:
            for name in NATIVE:
                shutil.copy2(release / 'bin' / name, Path(folder) / name)
            subprocess.run([sys.executable, str(lub / 'tools/package-frame-licenses.py'), folder], check=True)
            shutil.copy2(Path(folder) / 'THIRD_PARTY_NOTICES.txt', native / 'THIRD_PARTY_NOTICES.txt')


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('--lub', type=Path, required=True, help='a lub checkout')
    parser.add_argument('--dist', type=Path, default=ROOT / 'dist', help='the assets of the games')
    parser.add_argument('--output', type=Path, default=ROOT / 'build/collection/publish')
    parser.add_argument('--native', type=Path, help='an unpacked release of lub for the target')
    parser.add_argument('--physics', type=Path, help='a prebuilt Ode.so for the target, with the licenses of ODE beside it')
    parser.add_argument('--rid', choices=MACHINES, default='linux-arm64' if platform.machine() in ('aarch64', 'arm64') else 'linux-x64')
    parser.add_argument('--game', action='append', help='only this game (can be repeated)')
    parser.add_argument('--bytecode-only', action='store_true', help='leave native/ out: the result runs with a lub that is already there')
    args = parser.parse_args()
    if args.native is None and not args.bytecode_only:
        parser.error('--native is required for a playable package')
    lub, out, dist = args.lub.resolve(), args.output.resolve(), args.dist.resolve()
    release, physics = (path and path.resolve() for path in (args.native, args.physics))
    os.chdir(ROOT)
    catalog = [game for game in json.loads(Path('native/catalog.json').read_text()) if not args.game or game['id'] in args.game]
    if args.game and len(catalog) != len(set(args.game)):
        parser.error('--game is not in native/catalog.json')
    for game in catalog:
        target = out / 'games' / game['id']
        bytecode(lub, sources(game['id']), target / 'Entry.tcsb')
        copy_assets(game['id'], dist, target)
        print(f'Built {game["id"]}', flush=True)
    bytecode(lub, [*sorted(Path('native').glob('*.cs')), catalog_source(catalog)], out / 'Collection.tcsb')
    fonts = lub / 'samples/21_iroha/data/fonts'
    for path, name in [(Path('native/collection.slang'), 'collection.slang'), (Path('native/run.sh'), 'run.sh'), (Path('docs/collection.md'), 'README.md'),
                       (fonts / 'MPLUS1p-subset.ttf', 'font.ttf'), (fonts / 'MPLUS1p-OFL.txt', 'FONT-LICENSE.txt')]:
        shutil.copy2(path, out / name)
    (out / 'run.sh').chmod(0o755)
    if not args.bytecode_only:
        native = out / 'native'
        native.mkdir(exist_ok=True)
        copy_player(lub, release, args.rid, native)
        if any(game['id'] == 'mu-cade' for game in catalog):
            copy_ode(lub, physics, args.rid, native)
    (out / 'package.json').write_text(json.dumps({'runtime': args.rid, 'games': catalog}, indent=2))
    print(out)


if __name__ == '__main__':
    main()
