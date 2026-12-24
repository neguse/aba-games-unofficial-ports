import argparse
import json
from pathlib import Path
import sys
from lub_tools import check, to_c

# The files of game/ that a game shares. TUMIKI Fighters lives in game/ itself and takes all of it.
APP = ['Scene.cs', 'Standalone.cs', 'AsciiText.cs']  # the boundary to the app that hosts the game, and the app for a single game
FLAT = ['GameInput.cs', 'GameAudio.cs', 'GameSave.cs']  # input, sound and saves of the flat games; the VR games have their own Host.cs
MESH = ['Mesh.cs', 'Transform.cs']
PATTERN = ['PatternNumber.cs', 'Pattern.cs']
SHARED = {
    'parsec47': APP + FLAT + MESH + PATTERN + ['Core.cs', 'Rand.cs'],
    'gunroar': APP + FLAT + MESH,
    'titanion': APP + FLAT + MESH,
    'a7xpg': APP + FLAT + MESH + ['Core.cs', 'PatternNumber.cs'],
    'torus-trooper': APP + MESH + PATTERN + ['SimulationTime.cs'],
    'rrootage': APP + FLAT + MESH + PATTERN,
    'noiz2sa': APP + FLAT + PATTERN,
    'wok': APP + FLAT,
    'mazer-mayhem': APP + ['PatternNumber.cs', 'SimulationTime.cs'],
    'gear-toy-gear': APP + ['PatternNumber.cs', 'SimulationTime.cs'],
    'mu-cade': APP + FLAT + MESH + PATTERN,
    'masashikun-hi': APP + FLAT,
}
GAMES = ['tumiki', *SHARED]
ENTRY = Path('game/Entry.cs')
# The games whose shaders are in their own folder, and those that read theirs through lub.
OWN_SHADERS = ['gunroar', 'noiz2sa', 'wok', 'masashikun-hi']
SHADER_FILES = ['gear-toy-gear', 'mazer-mayhem', 'torus-trooper']


def write_shaders(game):
    """Write the shaders of a flat game as the C# class GameShaders."""
    prefix = f'games/{game}/game' if game in OWN_SHADERS else 'shaders/mesh'
    lines = ['static class GameShaders', '{']
    for name, stage in [('vertex', 'vs'), ('fragment', 'fs')]:
        lines.append(f'    public const string {name} = {json.dumps(Path(f"{prefix}.{stage}.slang").read_text(), ensure_ascii=False)};')
    path = Path('build/shaders') / game / 'Shaders.cs'
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text('\n'.join(lines + ['}', '']))
    return path


def sources(game, entry=ENTRY, extra=()):
    """The C# of a game, from the root of the repository: its own, what it shares, what the build made of the original data, and `entry` with the class or the Main that starts."""
    if game == 'tumiki':
        files = [path for path in sorted(Path('game').glob('*.cs')) if path != ENTRY]
        files += [Path('build/GameData.cs'), Path('build/BarrageCode.cs')]
    else:
        files = sorted((Path('games') / game).glob('*.cs')) + sorted((Path('build') / game).glob('*.cs'))
        files += [Path('game') / name for name in SHARED[game]]
    if game == 'torus-trooper':
        files.append(Path('games/frame/FrameMath.cs'))
    if game not in SHADER_FILES:
        files.append(write_shaders(game))
    return [*files, Path(entry), *map(Path, extra)]


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--lub', type=Path, required=True)
    parser.add_argument('--game', choices=GAMES, default='tumiki')
    parser.add_argument('--entry', type=Path, default=ENTRY, help='the C# with the class : IGame or the Main that starts, in place of game/Entry.cs')
    parser.add_argument('--source', type=Path, action='append', default=[], help='one more C# file')
    parser.add_argument('--output', type=Path, help='write game.c here')
    parser.add_argument('--check', action='store_true', help='only say what is wrong in the C#')
    args = parser.parse_args()
    files = sources(args.game, args.entry, args.source)
    if args.check:
        sys.exit(0 if check(args.lub, files) else 1)
    if args.output is None:
        parser.error('--output or --check is required')
    to_c(args.lub, files, args.output)
