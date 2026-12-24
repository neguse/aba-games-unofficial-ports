#!/usr/bin/env python3
"""Play a built collection without a window, on a device that draws with the CPU: open the games, go back to the list, and read what they saved.

The package must be for this machine. Its saves go to a temporary directory.
OpenXR, the sound that comes out and the devices are outside of this check.
"""
import argparse
import json
from pathlib import Path
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parent.parent
# The frames that a game runs before a picture of it is taken: the title of Masashikun Hi! begins to draw after 64.
PLAYED = 90


class Launcher:
    """A launcher that runs only the frames it is told to (--virtual)."""

    def __init__(self, package, state, *words, rate=60):
        command = [package / 'native/aba-games', '--virtual', '--fixed-dt', 1 / rate, '--backend', 'vulkan:lavapipe', '--state-dir', state, '--', *words]
        self.process = subprocess.Popen([*map(str, command)], cwd=package, text=True,
                                        stdin=subprocess.PIPE, stdout=subprocess.PIPE, stderr=subprocess.STDOUT)
        self.lines = []

    def send(self, **command):
        """The answer to a command, or None when the launcher has ended."""
        try:
            self.process.stdin.write(json.dumps(command) + '\n')
            self.process.stdin.flush()
        except BrokenPipeError:
            pass
        for line in self.process.stdout:
            if line.startswith('{'):
                event = json.loads(line)
                if event.get('error', '').startswith('lub ended'):
                    return None
                if 'ok' in event:
                    assert event['ok'], event
                    return event
                assert event['event'] != 'error', event
                line = event.get('text', '')
            self.lines.append(line.rstrip())
        return None

    def run(self, frames, picture=None):
        return self.send(cmd='run', frames=frames, **({'capture': str(picture)} if picture else {}))

    def key(self, name, down):
        self.send(cmd='key', key=name, down=down)

    def tap(self, name):
        self.key(name, True)
        self.run(1)
        self.key(name, False)

    def games(self, word):
        return [line.split()[1] for line in self.lines if line.startswith(word + ' ')]

    def end(self):
        """End as the window does when it is closed, and give the exit code."""
        self.send(cmd='quit')
        return self.wait()

    def wait(self):
        self.process.stdin.close()
        for line in self.process.stdout:
            self.lines.append(line.rstrip())
        return self.process.wait(60)


def saved(state, game):
    files = list((state / 'save' / game).glob('*'))
    return bool(files) and all(path.stat().st_size > 0 for path in files)


def check_rules(package, games, folder):
    """Selection, the way back to the list and what is saved, with the first two games of the package."""
    state = folder / 'rules'
    first, second = games[0]['id'], games[1]['id']
    launcher = Launcher(package, folder / 'title', '--game', first)
    launcher.run(PLAYED, folder / 'title.png')
    launcher.run(10, folder / 'later.png')
    assert launcher.end() == 0
    title = (folder / 'title.png').read_bytes()
    assert title != (folder / 'later.png').read_bytes(), 'the picture of the game does not say how long it has run'
    launcher = Launcher(package, state)
    launcher.run(5, folder / 'list.png')
    for name in ['first', 'again']:
        launcher.key('enter', True)
        launcher.run(10)
        assert launcher.games('ABA_GAME_STARTED')[-1] == first
        launcher.key('enter', False)
        launcher.run(PLAYED, folder / f'{name}.png')
        assert (folder / f'{name}.png').read_bytes() == title, 'the game does not begin when the button that selected it is released'
        launcher.key('f12', True)
        launcher.run(1)
        assert launcher.games('ABA_GAME_STOPPED')[-1] == first
        launcher.run(1)
        assert saved(state, first), 'the record is not written when the game is closed'
        opened = len(launcher.games('ABA_GAME_STARTED'))
        launcher.key('enter', True)
        launcher.run(10)
        launcher.key('f12', False)
        launcher.key('enter', False)
        launcher.run(2)
        assert len(launcher.games('ABA_GAME_STARTED')) == opened, 'the list takes a button that was held when it appeared'
    launcher.send(cmd='mouse', x=36 + 448 + 200, y=122 + 30)
    launcher.send(cmd='mouse', button=1, down=True)
    launcher.run(2)
    launcher.send(cmd='mouse', button=1, down=False)
    assert launcher.games('ABA_GAME_STARTED')[-1] == second, 'a click on a game does not open it'
    launcher.run(PLAYED)
    launcher.tap('f12')
    launcher.run(2)
    launcher.key('escape', True)
    launcher.run(2)
    assert launcher.wait() == 0, 'Escape does not end the list'
    launcher = Launcher(package, state, '--no-such-option')
    launcher.run(3)
    assert launcher.wait() == 2, 'an unknown option is not refused'


def check_ends(package, folder):
    """A game that ends by itself leaves the same list as one that the player leaves: without an error on it."""
    for name, key in [('left', 'f12'), ('ended', 'escape')]:
        launcher = Launcher(package, folder / name, '--game', 'wok')
        launcher.run(PLAYED)
        launcher.tap(key)
        launcher.run(5, folder / f'{name}.png')
        assert launcher.games('ABA_GAME_STOPPED') == ['wok'], launcher.lines[-20:]
        assert launcher.end() == 0
    assert (folder / 'left.png').read_bytes() == (folder / 'ended.png').read_bytes(), 'a game that ends by itself leaves an error on the list'


def check_games(package, games, frames, folder):
    """Every game after the other in one run, on a fast display, and each alone until the launcher ends while it is open."""
    names = [game['id'] for game in games]
    state = folder / 'all'
    # A frame that is shorter than the step of a game comes before anything has moved.
    launcher = Launcher(package, state, '--smoke-all', str(frames), rate=240)
    while 'ABA_SMOKE_ALL_PASSED' not in launcher.lines:
        assert launcher.run(60) and not any(line.startswith('ABA_SMOKE_FAILED') for line in launcher.lines), launcher.lines[-20:]
    assert launcher.wait() == 0
    assert launcher.games('ABA_GAME_STARTED') == launcher.games('ABA_GAME_STOPPED') == names
    for name in names:
        assert saved(state, name), f'{name}: nothing is saved'
        state_alone = folder / name
        launcher = Launcher(package, state_alone, '--game', name)
        launcher.run(PLAYED, folder / f'{name}.png')
        assert launcher.games('ABA_GAME_STARTED') == [name] and not launcher.games('ABA_GAME_STOPPED'), launcher.lines[-20:]
        assert launcher.end() == 0
        assert saved(state_alone, name), f'{name}: nothing is saved when the launcher ends'
        print(f'PASS {name}', flush=True)


def main():
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument('--package', type=Path, default=ROOT / 'build/collection/publish')
    parser.add_argument('--frames', type=int, default=120, help='how long each game runs when they run after another')
    parser.add_argument('--pictures', type=Path, help='keep the pictures and the saves in this new directory')
    args = parser.parse_args()
    package = args.package.resolve()
    games = json.loads((package / 'package.json').read_text())['games']
    with tempfile.TemporaryDirectory(prefix='aba-collection-') as temporary:
        folder = Path(temporary)
        if args.pictures:
            folder = args.pictures.resolve()
            folder.mkdir(parents=True)
        check_rules(package, games, folder)
        check_ends(package, folder)
        print('PASS selection, the way back to the list, records and the end', flush=True)
        check_games(package, games, args.frames, folder)
    print(f'Collection check passed: {len(games)} games')


if __name__ == '__main__':
    main()
