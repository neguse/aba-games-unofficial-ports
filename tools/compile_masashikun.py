import math
from pathlib import Path
import struct
import sys

source = Path(sys.argv[1])
target = Path('build/masashikun-hi')
target.mkdir(parents=True, exist_ok=True)
lines = ['static class MasData', '{']


def numbers(name, values):
    lines.append(f'    public static readonly List<int> {name} = [' + ', '.join(map(str, values)) + '];')


for filename, field, count, slots in [('dlch.ldt', 'obd', 32, 14), ('man.ldt', 'md', 64, 32), ('hira.ldt', 'hd', 32, 61)]:
    data = list(struct.iter_unpack('<ii', (source / filename).read_bytes()))
    lines.append(f'    public static readonly List<MasShape> {field} = [')
    for i in range(slots):
        points = data[i*count:(i+1)*count] or [(-32768, 0)]
        end = next(j for j, point in enumerate(points) if point[0] == -32768)
        points = points[:end+1]
        lines.append('        new MasShape([' + ', '.join(f'new MasPoint({x}, {y})' for x, y in points) + ']),')
    lines.append('    ];')
for name, function in [('dsin', math.sin), ('dcos', math.cos)]:
    values = [round(function(r * 0.006136) * 256) for r in range(1024)]
    for r in [0, 256, 512, 768]:
        values[r] = round(function(r * math.pi / 512) * 256)
    numbers(name, values)
d = 0
values = []
for r in range(256):
    while round(math.sin(d * 0.006136) / math.cos(d * 0.006136) * 256) < r:
        d += 1
    values.append(d)
numbers('tantab', values)
lines.append('}')
(target / 'MasData.cs').write_text('\n'.join(lines) + '\n')
