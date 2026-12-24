import argparse
from pathlib import Path
from compile_game import SHADER_FILES, sources
from lub_tools import link_native, to_c

# Builds a VR game as one native program, without .NET: its C#, turned to C, linked with lub.
# The program loads the shared libraries of lub_tools.NATIVE, except liblub.so, which is in it.
parser = argparse.ArgumentParser()
parser.add_argument('--lub', type=Path, required=True)
parser.add_argument('--game', choices=SHADER_FILES, required=True)
parser.add_argument('--executable', type=Path, required=True)
args = parser.parse_args()
output = Path('build/frame-c') / args.game
to_c(args.lub, sources(args.game), output)
link_native(args.lub, output / 'native', output / 'game.c', args.executable)
