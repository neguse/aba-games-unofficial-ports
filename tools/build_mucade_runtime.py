import argparse
from pathlib import Path
import subprocess
from mucade_ode import HOST, compile_objects, fetch

parser = argparse.ArgumentParser()
parser.add_argument('--native', action='store_true', help='build ODE as a native library instead of the web CMake file')
args = parser.parse_args()
ode, sources = fetch()
output = Path('build/mu-cade')
output.mkdir(parents=True, exist_ok=True)
if args.native:
    # ODE as a native library, which the game's C calls through games/mu-cade/ode_host.c (tests/check_game.py).
    objects = compile_objects(ode, sources, output / 'native', 'c++')
    library = output / 'native/libode.a'
    library.unlink(missing_ok=True)
    subprocess.run(['ar', 'rcs', str(library), *map(str, objects)], check=True)
    raise SystemExit(0)
# Included by lub's project(): the deferred call runs once lub's own targets exist, and links the C that calls ODE into the game.
files = '\n'.join(f'"{source.as_posix()}"' for source in sources)
(output / 'ode.cmake').write_text(f'''function(mcd_ode)
add_library(mcd_ode STATIC
{files}
)
target_include_directories(mcd_ode PUBLIC "{(ode / 'include').as_posix()}")
target_compile_definitions(mcd_ode PRIVATE dNODEBUG)
target_sources(lub PRIVATE "{HOST.as_posix()}")
set_source_files_properties("{HOST.as_posix()}" TARGET_DIRECTORY lub PROPERTIES COMPILE_DEFINITIONS LUB_EXTENSION_LINKED)
target_link_libraries(lub PRIVATE mcd_ode)
endfunction()
cmake_language(DEFER CALL mcd_ode)
''')
