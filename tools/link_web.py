import argparse
from pathlib import Path
import shutil
import subprocess

# link() arguments that add ODE and the C that calls it to Mu-cade (see build_mucade_runtime.py).
mucade = dict(build=Path('build/web-c-mu-cade'), project=Path('build/mu-cade/ode.cmake'))


def link(lub, emsdk, source, output, build=None, project=None):
    """Link the game.c in `source` with lub into `output`/lub.{js,wasm}.

    A game with C of its own passes a private `build` tree and a `project` CMake file, which lub's project() includes and which adds that C to the target lub.
    """
    root = Path(__file__).resolve().parent.parent
    # One build tree serves every game without a `build` of its own: only game.c differs.
    build = build.resolve() if build else root / 'build/web-c'
    build.mkdir(parents=True, exist_ok=True)
    game = build / 'game.c'
    shutil.copyfile(source / 'game.c', game)
    subprocess.run(['cmake', '-S', str(lub.resolve()), '-B', str(build / 'wasm'), '-G', 'Ninja',
                    f'-DCMAKE_TOOLCHAIN_FILE={emsdk.resolve().as_posix()}/upstream/emscripten/cmake/Modules/Platform/Emscripten.cmake',
                    '-DCMAKE_BUILD_TYPE=Release', f'-DLUB_GAME_C={game.as_posix()}',
                    *([f'-DCMAKE_PROJECT_lub_INCLUDE={project.resolve().as_posix()}'] if project else [])], check=True)
    subprocess.run(['cmake', '--build', str(build / 'wasm'), '--target', 'lub', '-j', '4'], check=True)
    output.mkdir(parents=True, exist_ok=True)
    for name in ['lub.js', 'lub.wasm']:
        shutil.copy2(build / 'wasm' / name, output / name)


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--lub', type=Path, required=True)
    parser.add_argument('--emsdk', type=Path, required=True)
    parser.add_argument('--c', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    args = parser.parse_args()
    link(args.lub, args.emsdk, args.c, args.output)
