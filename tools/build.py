import argparse
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import sys
import tarfile
import urllib.request
import zipfile
from compile_game import OWN_SHADERS, SHADER_FILES
from link_web import link, mucade

# Builds dist/, the web version of the games, from the original archives.

# The archive of each original, its SHA-256, and the folder in it that holds the data.
ARCHIVES = {
    'tumiki': ('https://abagames.sakura.ne.jp/windows/tf0_21.zip',
               '774cbeab652c128e57cab6d4c03e262c28ab128241984ae755daa31c989b5e36', 'tf'),
    'parsec47': ('https://abagames.sakura.ne.jp/windows/p47_0_21.zip',
                 '408926dfb368fe87f655a123798fcaf5c9c1956aeb63f3d59d0aede2c52635cb', 'p47'),
    'gunroar': ('https://abagames.sakura.ne.jp/windows/gr0_15.zip',
                '6ec5cf6f0a28cba738f51020629b2e1c4b6a7298712caa1764f0189c2dec508f', 'gr'),
    'titanion': ('https://abagames.sakura.ne.jp/windows/ttn0_3.zip',
                 '7d1d1cb9f8ba754f3df303fc28697fbf16df409ccc98cc65619dd03462da8df3', 'ttn'),
    'a7xpg': ('https://abagames.sakura.ne.jp/windows/a7xpg0_11.zip',
              '128c0485794732262e1685e2afaf7521f2dd9468ac8587f0afb166b4e5cf4b12', 'a7xpg'),
    'torus-trooper': ('https://abagames.sakura.ne.jp/windows/tt0_22.zip',
                      '6fcbb3de9ac5cfce38253f71257143631a978c625b041c8527d18ddb5c8813fa', 'tt'),
    'rrootage': ('https://abagames.sakura.ne.jp/windows/rr0_24.zip',
                 'd8bb5124d996fab4c56fa2784e660c4a2d642301658a4d55bcad0684deaf8ef8', 'rr'),
    'noiz2sa': ('https://abagames.sakura.ne.jp/windows/noiz2sa0_52.zip',
                '959759140a80b3cc718946a118b6825fd5218f3186138a51a7819c5fb938dffc', 'noiz2sa'),
    'wok': ('https://www.asahi-net.or.jp/~cs8k-cyu/linux/wok_src1_0.tar.gz',
            'c8a7571c9d3e28dae691f8dc896fc6fed7c220b0d631ac766c46808a896aa60f', 'wok'),
    'mazer-mayhem': ('https://abagames.sakura.ne.jp/xna/mm/Mm0_14.zip',
                     '286e6081a0d887c1f75069298174ab9bb43d43daa8d0f5288a744d9f9d58d533', 'Mm/Mm'),
    'gear-toy-gear': ('https://abagames.sakura.ne.jp/xna/gtg/GearToyGear0_1.zip',
                      'b068c6b1dd5a7bfcc65830ba6fe946dbc6182ac720c58d6b3518546b5f22f04a', 'GearToyGear/GearToyGear'),
    'mu-cade': ('https://abagames.sakura.ne.jp/windows/mcd0_11.zip',
                'e5acd67e06d765c63ea7dc7df6488ca3edd3410a05bd995b3842fe8e3b78451e', 'mcd'),
}
# The tools/compile_*.py that makes the C# of a game out of its original data.
DATA = {'parsec47': 'parsec47', 'gunroar': 'gunroar', 'titanion': 'titanion', 'a7xpg': 'a7xpg', 'torus-trooper': 'torus',
        'rrootage': 'rrootage', 'noiz2sa': 'noiz2sa', 'wok': 'wok', 'mazer-mayhem': 'mazer', 'gear-toy-gear': 'gear',
        'mu-cade': 'mucade'}
GAMES = [*ARCHIVES, 'masashikun-hi']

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


def fetch(game):
    """The folder with the original data of a game."""
    url, digest, folder = ARCHIVES[game]
    cache = Path('.cache')
    cache.mkdir(exist_ok=True)
    archive = cache / url.rsplit('/', 1)[1]
    if not archive.exists():
        urllib.request.urlretrieve(url, archive)
    if hashlib.sha256(archive.read_bytes()).hexdigest() != digest:
        raise ValueError(f'{archive.name} checksum mismatch')
    if archive.suffix == '.zip':
        with zipfile.ZipFile(archive) as source:
            source.extractall(cache / 'original')
    else:
        with tarfile.open(archive) as source:
            source.extractall(cache / 'original', filter='data')
    return cache / 'original' / folder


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
    if game == 'tumiki':
        tool('compile_barrage.py', original / 'barrage', 'build/BarrageCode.cs')
        tool('compile_data.py', original, 'build/GameData.cs')
    else:
        if game == 'mu-cade':
            tool('build_mucade_runtime.py')
        tool(f'compile_{DATA[game]}.py', original)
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
