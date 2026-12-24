"""The originals that the games are ported from: their archives, and the C# and the images that the builds make of them.

As a program, it makes the C# and the images of every game from the originals that are unpacked in .cache/original.
"""
import hashlib
from pathlib import Path
import subprocess
import sys
import tarfile
import urllib.request
import zipfile

CACHE = Path('.cache')
UNPACKED = CACHE / 'original'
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
    'masashikun-hi': ('https://www.asahi-net.or.jp/~cs8k-cyu/free/mas1_11e.zip',
                      'e2ab82d97560a81b94516009869de0ea46bb60aae18b1e1176ed0b5082f39258', 'mas'),
}
# The tools/compile_*.py that makes the C# and the images of a game out of its original data. TUMIKI Fighters has two.
DATA = {'parsec47': 'parsec47', 'gunroar': 'gunroar', 'titanion': 'titanion', 'a7xpg': 'a7xpg', 'torus-trooper': 'torus',
        'rrootage': 'rrootage', 'noiz2sa': 'noiz2sa', 'wok': 'wok', 'mazer-mayhem': 'mazer', 'gear-toy-gear': 'gear',
        'mu-cade': 'mucade', 'masashikun-hi': 'masashikun'}


def fetch(game):
    """The folder with the original data of a game."""
    url, digest, folder = ARCHIVES[game]
    CACHE.mkdir(exist_ok=True)
    archive = CACHE / url.rsplit('/', 1)[1]
    if not archive.exists():
        urllib.request.urlretrieve(url, archive)
    if hashlib.sha256(archive.read_bytes()).hexdigest() != digest:
        raise ValueError(f'{archive.name} checksum mismatch')
    if archive.suffix == '.zip':
        with zipfile.ZipFile(archive) as source:
            source.extractall(UNPACKED)
    else:
        with tarfile.open(archive) as source:
            source.extractall(UNPACKED, filter='data')
    return UNPACKED / folder


def make_data(game, original):
    """Make the C# and the images of a game, from its original data, in build/."""
    def tool(name, *arguments):
        subprocess.run([sys.executable, f'tools/compile_{name}.py', *map(str, arguments)], check=True)
    if game == 'tumiki':
        tool('barrage', original / 'barrage', 'build/BarrageCode.cs')
        tool('data', original, 'build/GameData.cs')
    else:
        tool(DATA[game], original)


if __name__ == '__main__':
    for name, (_, _, directory) in ARCHIVES.items():
        make_data(name, UNPACKED / directory)
