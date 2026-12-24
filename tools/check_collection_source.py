#!/usr/bin/env python3
"""Build the program of a collection again from the source that goes with it, with the commands of its SOURCE-README.txt, and compare the two.

It must run on the machine that built the package: another compiler makes another program.
"""
import argparse
from pathlib import Path
import shlex
import subprocess
import sys
import tarfile
import tempfile
from build_collection import OUTPUT, PROGRAM
from collection_source import FOLDER


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('package', type=Path, nargs='?', default=OUTPUT)
    package = parser.parse_args().package.resolve()
    with tempfile.TemporaryDirectory(prefix='aba-source-') as temporary:
        with tarfile.open(package / 'source.tar.gz') as archive:
            archive.extractall(temporary, filter='data')
        root = Path(temporary) / FOLDER
        commands = [line.split() for line in (root / 'SOURCE-README.txt').read_text().splitlines() if line.startswith('    python3 ')]
        assert commands, 'SOURCE-README.txt does not say how to build the program'
        for command in commands:
            print('$', shlex.join(command), flush=True)
            subprocess.run([sys.executable, *command[1:]], cwd=root, check=True, stdout=subprocess.DEVNULL)
        assert (root / PROGRAM).read_bytes() == (package / 'native' / PROGRAM).read_bytes(), 'the source makes another program'
    print(f'Source check passed: it makes the same native/{PROGRAM}')


if __name__ == '__main__':
    main()
