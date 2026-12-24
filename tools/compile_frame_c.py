import argparse
from pathlib import Path
import shutil
import subprocess
from compile_game import SHADER_FILES, sources
from lub_tools import to_c

# Builds a VR game as one native program, without .NET: its C#, turned to C, linked with lub.
# The program loads the shared libraries of lub_tools.NATIVE, except liblub.so, which is in it.
parser = argparse.ArgumentParser()
parser.add_argument('--lub', type=Path, required=True)
parser.add_argument('--game', choices=SHADER_FILES, required=True)
parser.add_argument('--executable', type=Path, required=True)
args = parser.parse_args()
output = (Path('build/frame-c') / args.game).resolve()
to_c(args.lub, sources(args.game), output)
subprocess.run(['cmake', '-S', str(args.lub.resolve()), '-B', str(output / 'native'), '-G', 'Ninja',
                '-DCMAKE_BUILD_TYPE=Release', f'-DLUB_GAME_C={(output / "game.c").as_posix()}'], check=True)
subprocess.run(['cmake', '--build', str(output / 'native'), '--target', 'lub', '-j', '4'], check=True)
args.executable.parent.mkdir(parents=True, exist_ok=True)
shutil.copy2(output / 'native/lub', args.executable)
