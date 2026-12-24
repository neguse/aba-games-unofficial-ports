import argparse
import json
from pathlib import Path
import shutil
import subprocess
import sys
from compile_game import GAMES, OWN_SHADERS, SHADER_FILES
from link_web import link, mucade
from originals import fetch, make_data

# Builds dist/, the web version of the games, from the original archives.

parser = argparse.ArgumentParser()
parser.add_argument('--lub', type=Path, required=True)
parser.add_argument('--emsdk', type=Path, required=True)
parser.add_argument('--game', choices=GAMES, action='append', help='build this game only (can be repeated)')
parser.add_argument('--original', type=Path, help='the original data of TUMIKI Fighters, in place of its archive')
args = parser.parse_args()
dist = Path('dist')


def run(*command):
    subprocess.run([str(part) for part in command], check=True)


def tool(name, *arguments):
    run(sys.executable, f'tools/{name}', *arguments)


def copy_sounds(game, sounds, target):
    """The sounds of a game, all in one folder."""
    if game == 'wok':
        target.mkdir(exist_ok=True)
        for path in sounds.glob('*.wav'):
            shutil.copy2(path, target / path.name)
        for path in sounds.glob('*.ogg'):
            run('ffmpeg', '-v', 'error', '-y', '-c:a', 'libvorbis', '-i', path, '-c:a', 'pcm_s16le', target / (path.stem + '.wav'))
    elif game in ['gunroar', 'titanion', 'mu-cade']:
        target.mkdir(exist_ok=True)
        for path in sounds.rglob('*') if game == 'mu-cade' else [*(sounds / 'chunks').iterdir(), *(sounds / 'musics').iterdir()]:
            if path.is_file():
                shutil.copy2(path, target / path.name)
    else:
        shutil.copytree(sounds, target, dirs_exist_ok=True)


def license_text(game, original):
    """The license of the original, then the ones of this repository and of lub."""
    own = {'tumiki': [], 'rrootage': [original / 'LICENSE.txt'],
           'wok': [Path('games/wok/LICENSE.txt')], 'mu-cade': [Path('games/mu-cade/LICENSE.txt')],
           'a7xpg': [original / 'readme_e.txt', Path('games/a7xpg/PHOBOS-LICENSE.txt')]}.get(game, [original / 'readme_e.txt'])
    shared = Path('LICENSE').read_text() + '\n\nlub\n---\n' + (args.lub / 'LICENSE').read_text()
    shared += '\n\n' + (args.lub / 'THIRD_PARTY_LICENSES.md').read_text()
    return '\n\n'.join([*(path.read_text() for path in own), shared])


def build(game):
    if game == 'masashikun-hi':
        tool('build_masashikun.py', '--lub', args.lub, '--emsdk', args.emsdk)
        return
    original = args.original if game == 'tumiki' and args.original else fetch(game)
    target = dist if game == 'tumiki' else dist / game
    target.mkdir(exist_ok=True)
    make_data(game, original)
    if game == 'mu-cade':
        tool('build_mucade_runtime.py')
    if game in SHADER_FILES:
        tool('compile_frame_web.py', '--lub', args.lub, '--emsdk', args.emsdk, '--game', game, '--original', original, '--output', target)
        return
    source = Path('build/web-c') / game
    tool('compile_game.py', '--lub', args.lub, '--game', game, '--output', source)
    link(args.lub, args.emsdk, source, target / 'wasm', **(mucade if game == 'mu-cade' else {}))
    for path in sorted((Path('build') / game / 'images').glob('*.png')):
        (target / 'images').mkdir(exist_ok=True)
        shutil.copy2(path, target / 'images' / path.name)
    if game != 'tumiki':
        shutil.copy2(f'games/{game}/index.html', target / 'index.html')
    run('node', 'tools/compile_shaders.mjs', args.lub, target / 'shaders.json', f'games/{game}/game' if game in OWN_SHADERS else 'shaders/mesh')
    copy_sounds(game, original / 'sounds', target / 'audio')
    (target / 'LICENSE.txt').write_text(license_text(game, original))
    # The images and sounds the game reads through lub, which loads them before the game starts.
    files = [f'{directory}/{path.name}' for directory in ['images', 'audio']
             for path in sorted((target / directory).glob('*')) if path.is_file()]
    (target / 'assets.json').write_text(json.dumps(files), encoding='utf-8')


dist.mkdir(exist_ok=True)
for path in Path('web').iterdir():
    shutil.copy2(path, dist / path.name)
for game in args.game or GAMES:
    build(game)
    print(f'Built {game}')
print('Built dist/')
