#!/usr/bin/env python3
"""Check Ode.so in lub itself, against the numbers that the original ODE gave.

Builds Ode.so and a small project under build/native-physics, whose reference scenes come from tests/mu-cade/BrowserHooks.cs, so that the web and the
native library run the same ones, and runs it with `lub --virtual`.
"""
import argparse
from pathlib import Path
import re
import shutil
import subprocess
import sys

ROOT = Path(__file__).resolve().parents[1]
PROJECT = '''<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <LubRoot>{lub}</LubRoot>
  </PropertyGroup>
  <Import Project="$(LubRoot)/dotnet/Lub/Game.props" />
</Project>
'''


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--lub', type=Path, required=True, help='a lub checkout')
    parser.add_argument('--program', type=Path, help='the lub to run (default: build-release-linux/lub of the checkout)')
    parser.add_argument('--skip-native-build', action='store_true')
    args = parser.parse_args()
    lub = args.lub.resolve()
    program = (args.program or lub / 'build-release-linux/lub').resolve()
    output = ROOT / 'build/native-physics'
    output.mkdir(parents=True, exist_ok=True)
    declared = re.findall(r'public static partial [^;(]+ (\w+)\(', (ROOT / 'games/mu-cade/Ode.ref.cs').read_text())
    written = re.findall(r'^LUB_NATIVE\(Ode_(\w+)\)', (ROOT / 'games/mu-cade/ode_host.c').read_text(), re.M)
    if sorted(declared) != sorted(written):
        raise AssertionError(f'Ode.ref.cs and ode_host.c differ: {set(declared) ^ set(written)}')
    print(f'PASS: ode_host.c has all {len(declared)} functions of Ode.ref.cs', flush=True)
    if not args.skip_native_build:
        library = output / ('Ode.dylib' if sys.platform == 'darwin' else 'Ode.so')
        subprocess.run([sys.executable, str(ROOT / 'tools/build_mucade_native.py'), '--lub', str(lub), '--output', str(library)], check=True)
    hooks = (ROOT / 'tests/mu-cade/BrowserHooks.cs').read_text()
    (output / 'OdeReference.cs').write_text('using Lub;\n\n' + hooks[hooks.index('static class OdeReference'):])
    shutil.copyfile(ROOT / 'games/mu-cade/Ode.ref.cs', output / 'Ode.ref.cs')
    shutil.copyfile(ROOT / 'tests/native-physics/MucadePhysicsTests.cs', output / 'MucadePhysicsTests.cs')
    project = output / 'PhysicsTests.csproj'
    project.write_text(PROJECT.format(lub=lub))

    def run(*words):
        commands = '{"cmd":"run","frames":2}\n{"cmd":"quit"}\n'
        result = subprocess.run([str(program), str(project), '--virtual', '--', *words], input=commands,
                                stdout=subprocess.PIPE, stderr=subprocess.STDOUT, text=True, timeout=60)
        print(result.stdout, end='', flush=True)
        return result
    result = run()
    if result.returncode != 0 or 'PASS Mu-cade native ODE' not in result.stdout:
        raise SystemExit('The native ODE failed')
    # A bug in the C# that ODE calls stops the game with its place, and lub goes on.
    result = run('bug')
    if 'MucadePhysicsTests.cs' not in result.stdout or 'FAIL' in result.stdout:
        raise SystemExit('A bug in a callback did not stop the game')
    print('PASS: a bug in a callback of ODE stops the game with its place')


if __name__ == '__main__':
    main()
