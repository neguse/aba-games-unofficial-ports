"""Builds the collection as one native program: the list of native/ and the games it opens, each turned to C, linked with lub.

It takes the C# and the images that prepare_collection_assets.py makes of the originals.
The program loads the shared libraries of lub_tools.NATIVE from its own folder, except liblub.so, which is in it.
"""
import argparse
import json
from pathlib import Path
import shutil
import subprocess
import sys
from compile_game import sources
from lub_tools import link_native, to_c

BUILD = Path('build/collection/c')


def catalog_source(catalog):
    """Write the catalog as the C# class Catalog."""
    lines = ['static class Catalog', '{', '    public static readonly List<GameInfo> Games = [']
    lines += [f'        new GameInfo({json.dumps(game["id"])}, {json.dumps(game["title"], ensure_ascii=False)}, {json.dumps(game["vr"])}),' for game in catalog]
    BUILD.mkdir(parents=True, exist_ok=True)
    path = BUILD / 'Catalog.cs'
    path.write_text('\n'.join([*lines, '    ];', '}', '']), encoding='utf-8')
    return path


def compile_collection(lub, catalog, executable):
    """Build the list and the games of `catalog` into `executable`. Run it in the root of the repository."""
    apps = []
    for game in catalog:
        output = (BUILD / game['id']).resolve()
        to_c(lub, sources(game['id']), output)
        # What native/Collection.cs calls the game in App.Use
        apps.append(f'games/{game["id"]}/Entry={(output / "game.c").as_posix()}')
    to_c(lub, [*sorted(Path('native').glob('*.cs')), catalog_source(catalog)], BUILD / 'collection')
    # The physics of Mu-cade
    subprocess.run([sys.executable, 'tools/build_mucade_runtime.py'], check=True)
    link_native(lub, BUILD / 'lub', BUILD / 'collection/game.c', executable, '-DLUB_GAME_APPS=' + ';'.join(apps),
                f'-DCMAKE_PROJECT_lub_INCLUDE={Path("build/mu-cade/ode.cmake").resolve().as_posix()}')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('--lub', type=Path, required=True)
    parser.add_argument('--executable', type=Path, required=True)
    args = parser.parse_args()
    compile_collection(args.lub, json.loads(Path('native/catalog.json').read_text()), args.executable)
