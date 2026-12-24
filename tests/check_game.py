import argparse
import os
from pathlib import Path
import subprocess
import sys
from null_lub import build
from compile_game import GAMES, sources

parser = argparse.ArgumentParser()
parser.add_argument('--lub', type=Path, required=True)
parser.add_argument('--game', choices=GAMES, default='tumiki')
parser.add_argument('--cc', default=os.environ.get('CC', 'cc'))
args = parser.parse_args()
# The game with a static Main that runs its checks and ends with the line "RESULT <failures>".
verification = Path('tests' if args.game == 'tumiki' else f'tests/{args.game}') / 'GameVerification.cs'
native = []
if args.game == 'mu-cade':
    # Mu-cade's physics is ODE, which its C# calls through games/mu-cade/ode_host.c.
    subprocess.run([sys.executable, 'tools/build_mucade_runtime.py', '--native'], check=True)
    native = ['-DLUB_EXTENSION_LINKED', '-I', '.cache/ode/odedevs-ode-7bac210f051b/include', 'games/mu-cade/ode_host.c',
              'build/mu-cade/native/libode.a', '-lstdc++']
program = build(args.lub, sources(args.game, verification, ['tests/NullLub.ref.cs']), Path('build/tests') / args.game, args.cc, native)
result = subprocess.run([str(program)], text=True, stdout=subprocess.PIPE)
print(result.stdout, end='')
if result.returncode:
    print(f'exit {result.returncode}')
sys.exit(0 if result.returncode == 0 and result.stdout.rstrip().endswith('RESULT 0') else 1)
