import os
from pathlib import Path
import subprocess

# The C# of lub that every game gets: the standard library, the engine's declarations and lubx.
LIBRARIES = ['src/tcs-system/*.cs', 'src/tcs-system/tcs/*.cs', 'cs-lib/*.cs', 'cs-lib/lub/*.cs', 'cs-lib/lubx/*.cs']
# The shared libraries that a native package carries in native/: the engine and what it loads.
NATIVE = ['liblub.so', 'libSDL3.so.0', 'libopenxr_loader.so.1', 'libslang-compiler.so.0.2026.24.2']


def tcs(lub):
    """The command that starts tcs: LUB_TCS if set (lub reads the same variable), otherwise the .NET tcs of lub, built when a source of it is newer."""
    if os.environ.get('LUB_TCS'):
        return os.environ['LUB_TCS'].split()
    subprocess.run(['bash', str(lub / 'scripts/build-tcs-dotnet.sh')], check=True, stdout=subprocess.DEVNULL)
    return ['dotnet', str(lub / 'build-tcs/tcs.dll')]


def program(lub, sources):
    """The arguments that name a program to tcs: the libraries of lub and the C# `sources`."""
    libraries = [path for pattern in LIBRARIES for path in sorted(lub.glob(pattern))]
    return [*[argument for path in libraries for argument in ['--lib', str(path)]], *map(str, sources)]


def check(lub, sources):
    """Say what is wrong in the C# `sources`. True when nothing is."""
    lub = Path(lub).resolve()
    return subprocess.run([*tcs(lub), 'check', *program(lub, sources)]).returncode == 0


def to_c(lub, sources, output):
    """Write game.c for the C# `sources` into `output`. A .ref.cs among them declares C functions, which whoever links game.c brings along."""
    lub, output = Path(lub).resolve(), Path(output)
    output.mkdir(parents=True, exist_ok=True)
    subprocess.run([*tcs(lub), 'c', str(output / 'game.c'), *program(lub, sources)], check=True)
