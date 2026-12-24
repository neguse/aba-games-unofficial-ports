#!/usr/bin/env python3
"""Build Ode.so, the C behind games/mu-cade/Ode.ref.cs, with the ODE that the web version has.

lub loads the library from the folder of Ode.ref.cs, by the name Ode.so (or Ode.dylib).
"""
import argparse
import os
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
from mucade_ode import HOST, compile_objects, fetch


def build(lub, output, cc, cxx):
    if sys.platform not in ('linux', 'darwin'):
        raise SystemExit('Ode.so is built on Linux and macOS only.')
    ode, sources = fetch()
    output = output.resolve()
    output.parent.mkdir(parents=True, exist_ok=True)
    with tempfile.TemporaryDirectory() as folder:
        folder = Path(folder)
        flags = ['-fPIC', '-fvisibility=hidden']
        # Without it, the library that GCC makes stays in the process after lub has closed it. Clang has no such option, nor the need.
        if sys.platform == 'linux' and 'clang' not in subprocess.check_output([cxx, '--version'], text=True):
            flags.append('-fno-gnu-unique')
        objects = compile_objects(ode, sources, folder, cxx, flags)
        host = folder / 'ode_host.o'
        subprocess.run([cc, '-std=gnu11', '-O2', '-Wall', '-fPIC', '-fvisibility=hidden', f'-I{lub / "include"}', f'-I{lub / "src/tcs-runtime"}',
                        f'-I{ode / "include"}', '-c', str(HOST), '-o', str(host)], check=True)
        library = folder / output.name
        subprocess.run([cxx, '-dynamiclib' if sys.platform == 'darwin' else '-shared', str(host), *map(str, objects), '-lm', '-o', str(library)],
                       check=True)
        # lub can be running with the library that is there: replace the file, and do not write into it.
        shutil.copy(library, output.with_suffix('.new'))
        output.with_suffix('.new').replace(output)
    # Keep the licenses of ODE beside what is redistributed.
    for name in ['LICENSE.TXT', 'LICENSE-BSD.TXT', 'LICENSE-GPL.TXT']:
        if (ode / name).exists():
            shutil.copyfile(ode / name, output.parent / f'ODE-{name}')
    print(output)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--lub', type=Path, required=True, help='a lub checkout')
    parser.add_argument('--output', type=Path, required=True, help='the library to write, Ode.so or Ode.dylib')
    parser.add_argument('--cc', default=os.environ.get('CC', 'cc'))
    parser.add_argument('--cxx', default=os.environ.get('CXX', 'c++'))
    args = parser.parse_args()
    build(args.lub.resolve(), args.output, args.cc, args.cxx)
