"""Build the Meta Quest APK of a VR game (GearToyGear, Torus Trooper, Mazer Mayhem).

The game is the same C# as the web and Steam Frame builds, turned to C and linked into an app
by lub's scripts/build-android.sh.
The Android player has no Slang, so this compiles the game's shaders into lub's shader cache
with `lub export android`, run by a Linux build of the same lub checkout.
"""
import argparse
from pathlib import Path
import shutil
import subprocess
import sys
from compile_game import sources
from frame_assets import gear_audio, license_text, mazer_audio, torus_audio
from lub_tools import to_c

root = Path(__file__).resolve().parent.parent

# files: data path in the APK -> source in this repository.
# shaders: the (vertex file, fragment file) of each Gfx.UseShader call of the game.
# Each pair is one shader cache entry, keyed by the exact text the game passes.
games = {
    'gear-toy-gear': dict(
        name='GearToyGear', package='dev.neguse.aba.geartoygear', data='tools/compile_gear.py',
        files={'game.vs.slang': 'games/gear-toy-gear/game.vs.slang',
               'game.fs.slang': 'games/gear-toy-gear/game.fs.slang',
               'scene.output.slang': 'games/frame/scene.output.slang'},
        shaders=[('game.vs.slang', 'game.fs.slang'),
                 ('scene.output.slang', 'scene.output.slang')],
        audio=gear_audio),
    'torus-trooper': dict(
        name='TorusTrooper', package='dev.neguse.aba.torustrooper', data='tools/compile_torus.py',
        files={'mesh.vs.slang': 'games/torus-trooper/frame/mesh.vs.slang',
               'mesh.fs.slang': 'games/torus-trooper/frame/mesh.fs.slang',
               'mesh.output.slang': 'games/torus-trooper/frame/mesh.output.slang'},
        shaders=[('mesh.vs.slang', 'mesh.fs.slang'),
                 ('mesh.output.slang', 'mesh.output.slang')],
        audio=torus_audio),
    'mazer-mayhem': dict(
        name='MazerMayhem', package='dev.neguse.aba.mazermayhem', data='tools/compile_mazer.py',
        files={'game.vs.slang': 'games/mazer-mayhem/game.vs.slang',
               'game.fs.slang': 'games/mazer-mayhem/game.fs.slang',
               'scene.output.slang': 'games/frame/scene.output.slang'},
        shaders=[('game.vs.slang', 'game.fs.slang'),
                 ('scene.output.slang', 'scene.output.slang')],
        audio=mazer_audio),
}


def export_source(shaders):
    """The game that `lub export android` runs for one frame to compile `shaders` into the cache."""
    calls = ''.join(f'        Use("{vertex}", "{fragment}");\n' for vertex, fragment in shaders)
    return ('using Lub;\n\n'
            '// lub export android で、ゲームが Gfx.UseShader に渡す (vertex, fragment) の組を shader cache に入れる。\n'
            'class ShaderExport : IGame\n{\n'
            '    public void Init() { }\n\n'
            '    public void Frame(float dt)\n    {\n' + calls + '    }\n\n'
            '    static void Use(string vertexPath, string fragmentPath)\n    {\n'
            '        if (Io.LoadText(vertexPath).Text is { } vertex && Io.LoadText(fragmentPath).Text is { } fragment)\n'
            '            _ = Gfx.UseShader(vertexPath, vertex, fragment);\n'
            '        else\n'
            '            App.Quit(1);\n'
            '    }\n}\n')


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--lub', type=Path, required=True)
    parser.add_argument('--game', choices=sorted(games), required=True)
    parser.add_argument('--original', type=Path, required=True)
    parser.add_argument('--lub-native', type=Path,
                        help='Linux lub of the same checkout, for lub export (default: <lub>/build-release-linux/lub)')
    parser.add_argument('--version-code', default='1')
    parser.add_argument('--version-name', default='0.1.0')
    parser.add_argument('--keystore', type=Path)
    parser.add_argument('--output', type=Path)
    args = parser.parse_args()
    game = games[args.game]
    lub, original = args.lub.resolve(), args.original.resolve()
    native = (args.lub_native or lub / 'build-release-linux/lub').resolve()
    work = root / 'build/quest' / args.game
    output = (args.output or root / 'build/quest' / f'{game["name"]}-quest.apk').resolve()

    subprocess.run([sys.executable, game['data'], str(original)], cwd=root, check=True)
    to_c(lub, sources(args.game), work / 'c')

    assets = work / 'assets'
    shutil.rmtree(assets, ignore_errors=True)
    (assets / 'audio').mkdir(parents=True)
    for name, source in game['files'].items():
        shutil.copy2(root / source, assets / name)
    game['audio'](original, assets / 'audio')
    (assets / 'LICENSE.txt').write_text(license_text(args.game, original, lub), encoding='utf-8')

    export = work / 'export'
    shutil.rmtree(export, ignore_errors=True)
    export.mkdir(parents=True)
    (export / 'ShaderExport.cs').write_text(export_source(game['shaders']), encoding='utf-8')
    (export / 'ShaderExport.csproj').write_text('<Project />\n', encoding='utf-8')
    # The entry reads the shaders by the same paths as the game, which are those of its project.
    for name, source in game['files'].items():
        shutil.copy2(root / source, export / name)
    subprocess.run([str(native), 'export', 'android', str(export / 'ShaderExport.csproj'), '-o', str(export / 'out')], check=True)
    cache = sorted((export / 'out/cache/shader').glob('*.lubshader'))
    if len(cache) != len(set(game['shaders'])):
        sys.exit(f'lub export wrote {len(cache)} shaders, expected {len(set(game["shaders"]))}')
    (assets / 'cache/shader').mkdir(parents=True)
    for path in cache:
        shutil.copy2(path, assets / 'cache/shader' / path.name)

    command = ['bash', str(lub / 'scripts/build-android.sh'), '--game', str(work / 'c/game.c'), '--assets', str(assets),
               '--package', game['package'], '--label', game['name'],
               '--version-code', args.version_code, '--version-name', args.version_name,
               '--build-dir', str(root / 'build/quest/android'), '-o', str(output)]
    if args.keystore:
        command += ['--keystore', str(args.keystore.resolve())]
    subprocess.run(command, check=True)
    print(output)


if __name__ == '__main__':
    main()
