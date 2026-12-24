#!/usr/bin/env python3
"""Make the C# and the assets of the native collection from the originals.

The archives of the originals are downloaded, unless they are in .cache/. The C# goes to build/, where every build takes it from,
and the sounds, images, fonts, shaders and licenses to build/collection-assets/, where tools/build_collection.py takes them from.
"""
import argparse
from concurrent.futures import ThreadPoolExecutor
import os
from pathlib import Path
import re
import shutil
import subprocess
import wave
from compile_game import GAMES
from originals import fetch, make_data

ROOT = Path(__file__).resolve().parents[1]
ASSETS = ROOT / 'build/collection-assets'
IMAGE_GAMES = {'parsec47', 'gunroar', 'titanion', 'a7xpg', 'torus-trooper', 'rrootage', 'noiz2sa', 'wok', 'mu-cade'}


def text(path):
    # Original Japanese documentation is Shift-JIS; English notices are ASCII.
    data = path.read_bytes()
    try:
        return data.decode('utf-8')
    except UnicodeDecodeError:
        return data.decode('cp932')


def licenses(game, original, lub):
    notices = []
    for name in ['readme_e.txt', 'LICENSE.txt', 'license.txt']:
        path = original / name
        if path.is_file():
            notices.append((f'Original {game}: {name}', path))
    local = ROOT / 'games' / game / 'LICENSE.txt'
    if local.exists():
        notices.append((f'{game} adaptation', local))
    if game == 'a7xpg':
        notices.append(('Phobos', ROOT / 'games/a7xpg/PHOBOS-LICENSE.txt'))
    notices += [('Shared port sources', ROOT / 'LICENSE'), ('lub', lub / 'LICENSE'),
                ('lub third-party notices', lub / 'THIRD_PARTY_LICENSES.md')]
    return '\n\n'.join(f'{label}\n{"=" * len(label)}\n{text(path)}' for label, path in notices) + '\n'


def audio_jobs(game, original, output):
    directory = original / ('Content/Audio' if game in {'gear-toy-gear', 'mazer-mayhem'} else 'sounds')
    paths = sorted(p for p in directory.rglob('*') if p.suffix.lower() in {'.wav', '.ogg', '.mp3'})
    if game != 'masashikun-hi' and not paths:
        raise FileNotFoundError(f'{directory}: original audio is missing')
    volumes = {}
    if game == 'gear-toy-gear':
        volumes = dict(re.findall(r'Sound\s*\{\s*Name = (\w+);\s*Volume = ([-\d]+)', text(directory / 'Gtg.xap')))
    jobs, used = [], set()
    for path in paths:
        # The flat games decode Ogg Vorbis music themselves (lubx); wok and the frame game torus-trooper play WAV.
        keep = path.suffix.lower() == '.ogg' and game not in {'wok', 'torus-trooper'}
        name = path.name if keep else path.stem + '.wav'
        if name in used:
            raise ValueError(f'{game}: flattened audio filename collision: {name}')
        used.add(name)
        if keep:
            jobs.append(['cp', str(path), str(output / name)])
            continue
        filters = []
        # These are intentionally identical to build_gtg_frame/build_mm_frame.
        if game == 'gear-toy-gear':
            gain = .5 * 10 ** (int(volumes[path.stem]) / 2000)
            filters = ['-af', f'volume={gain}']
        elif game == 'mazer-mayhem':
            gain = '-7dB' if path.stem in ['Mm1', 'Mm2', 'Mm3'] else '-12dB'
            filters = ['-af', f'volume={gain}']
        command = ['ffmpeg', '-v', 'error', '-nostdin', '-y']
        if game == 'wok' and path.suffix.lower() == '.ogg':
            command += ['-c:a', 'libvorbis']
        command += ['-i', str(path), *filters, '-c:a', 'pcm_s16le', str(output / name)]
        jobs.append(command)
    return jobs


def validate_wave(path):
    with wave.open(str(path), 'rb') as wav:
        if wav.getcomptype() != 'NONE' or wav.getsampwidth() != 2 or wav.getnframes() == 0:
            raise ValueError(f'{path}: expected nonempty signed 16-bit PCM WAV')


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('--lub', type=Path, required=True, help='a lub checkout')
    parser.add_argument('--jobs', type=int, default=4, help='how many sounds to convert at once')
    args = parser.parse_args()
    lub = args.lub.resolve()
    if args.jobs < 1:
        parser.error('--jobs must be positive')
    if not shutil.which('ffmpeg'):
        parser.error('ffmpeg is required')
    os.chdir(ROOT)
    for game in GAMES:
        original = fetch(game)
        make_data(game, original)
        target = ASSETS / game
        shutil.rmtree(target, ignore_errors=True)
        audio = target / 'audio'
        audio.mkdir(parents=True)
        jobs = audio_jobs(game, original, audio)
        with ThreadPoolExecutor(max_workers=args.jobs) as workers:
            list(workers.map(lambda command: subprocess.run(command, check=True), jobs))
        for path in audio.glob('*.wav'):
            validate_wave(path)
        images = sorted((ROOT / 'build' / game / 'images').glob('*.png'))
        if game in IMAGE_GAMES and not images:
            raise FileNotFoundError(f'build/{game}/images')
        for path in images:
            (target / 'images').mkdir(exist_ok=True)
            shutil.copy2(path, target / 'images' / path.name)
        if game == 'masashikun-hi':
            # MasPanel.cs draws its menu with this font (SIL OFL).
            (target / 'fonts').mkdir()
            shutil.copy2(lub / 'samples/21_iroha/data/fonts/MPLUS1p-subset.ttf', target / 'fonts/panel.ttf')
            shutil.copy2(lub / 'samples/21_iroha/data/fonts/MPLUS1p-OFL.txt', target / 'fonts/OFL.txt')
        shaders = []
        if game in {'gear-toy-gear', 'mazer-mayhem'}:
            shaders = [ROOT / 'games' / game / name for name in ['game.vs.slang', 'game.fs.slang']]
            shaders += [ROOT / 'games/frame/scene.output.slang']
        elif game == 'torus-trooper':
            shaders = sorted((ROOT / 'games/torus-trooper/frame').glob('mesh.*.slang'))
        for path in shaders:
            shutil.copy2(path, target / path.name)
        (target / 'LICENSE.txt').write_text(licenses(game, original, lub), encoding='utf-8')
        print(f'{game}: {len(jobs)} sounds, {len(images)} images, {len(shaders)} shaders', flush=True)
    print(ASSETS)


if __name__ == '__main__':
    main()
