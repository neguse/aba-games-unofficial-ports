"""ODE 0.5, the physics of Mu-cade: its sources at the revision that the web and the native builds share, and their compilation."""
from concurrent.futures import ThreadPoolExecutor
import hashlib
from pathlib import Path
import shutil
import subprocess
import tarfile
import tempfile
import urllib.request

ROOT = Path(__file__).resolve().parent.parent
REVISION = '7bac210f051b3ffcfaf9a168db3d7c302f7a49a4'
SHA256 = '538f050c5882d6b03afa5d54dd894eb7df62df4d635ef459ce2f02de059cd4c9'
# The C that calls ODE for the game's C#.
HOST = ROOT / 'games/mu-cade/ode_host.c'
CONFIG = '''#ifndef _ODE_CONFIG_H_
#define _ODE_CONFIG_H_
#include <stdio.h>
#include <stdlib.h>
#include <math.h>
#include <string.h>
#include <stdarg.h>
#include <alloca.h>
#include <float.h>
#include <stdint.h>
typedef char int8;
typedef unsigned char uint8;
typedef short int16;
typedef unsigned short uint16;
typedef int int32;
typedef unsigned int uint32;
typedef uintptr_t intP;
#define dDOUBLE 1
#define dInfinity DBL_MAX
/* The cell of a place too far away for an int is INT32_MIN, as x86 makes it. Other machines make it INT32_MAX, and a loop up to that never ends. */
static inline int32_t dCell(double at) { return at >= INT32_MIN && at < INT32_MAX ? (int32_t)at : INT32_MIN; }
#endif
'''
# The one change to ODE's own code: the hash space takes its cells from dCell.
CELL = ('(int)\n\t\t\t      floor (geom->aabb[i]/cellsize)', 'dCell (floor (geom->aabb[i]/cellsize))')


def fetch():
    """Unpack ODE into .cache/ode, if it is not there, and return its folder and its C++ and C files."""
    cache = ROOT / '.cache/ode'
    ode = cache / f'odedevs-ode-{REVISION[:12]}'
    archive = ROOT / '.cache/ode-0.5.0.tar.gz'
    cache.mkdir(parents=True, exist_ok=True)
    if not archive.exists():
        temporary = archive.with_suffix('.download')
        urllib.request.urlretrieve(f'https://bitbucket.org/odedevs/ode/get/{REVISION}.tar.gz', temporary)
        temporary.replace(archive)
    if hashlib.sha256(archive.read_bytes()).hexdigest() != SHA256:
        raise ValueError('ODE archive checksum mismatch')
    config = ode / 'include/ode/config.h'
    if not config.exists() or config.read_text() != CONFIG:
        # Two builds can do this at once: the folder appears when it is whole.
        with tempfile.TemporaryDirectory(dir=cache) as folder:
            with tarfile.open(archive) as source:
                source.extractall(folder, filter='data')
            made = Path(folder) / ode.name
            (made / 'include/ode/config.h').write_text(CONFIG)
            space = made / 'ode/src/collision_space.cpp'
            space.write_text(space.read_text().replace(*CELL))
            shutil.rmtree(ode, ignore_errors=True)
            made.rename(ode)
    makefile = (ode / 'Makefile').read_text()
    sources = []
    for start, end in [('ODE_SRC =', 'ifdef OPCODE_DIRECTORY'), ('ODE_PREGEN_SRC =', 'ifeq ($(WINDOWS),1)')]:
        text = makefile.split(start, 1)[1].split(end, 1)[0]
        sources += [ode / word for word in text.split() if word.endswith(('.cpp', '.c'))]
    return ode, sources


def compile_objects(ode, sources, output, cxx):
    """Compile ODE into `output` and return the object files."""
    output.mkdir(parents=True, exist_ok=True)
    objects = [output / f'{index}-{source.stem}.o' for index, source in enumerate(sources)]

    def compile_one(pair):
        # -ffp-contract=off is lub's own flag for every C and C++ file: a * b + c is rounded twice, also where the machine can round once.
        subprocess.run([cxx, '-O2', '-ffp-contract=off', '-w', '-DdNODEBUG', f'-I{ode / "include"}', '-c', str(pair[0]), '-o', str(pair[1])], check=True)
    with ThreadPoolExecutor(4) as pool:
        list(pool.map(compile_one, zip(sources, objects)))
    return objects
