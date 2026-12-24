import argparse
import json
import math
from pathlib import Path
import struct
import xml.etree.ElementTree as ET

parser=argparse.ArgumentParser()
parser.add_argument('original',type=Path)
args=parser.parse_args()
out=Path('build/mazer-mayhem');out.mkdir(parents=True,exist_ok=True)
def f(value):return struct.unpack('<f',struct.pack('<f',value))[0]
letters=[]
for item in ET.parse(args.original/'Content/Xmls/Letters.xml').getroot().find('Asset'):
    points=[]
    for bar in item:
        x,y,w,h,d=map(lambda n:f(float(n)),bar.text.split(','))
        w=f(w*f(1.05));h=f(h*0.5);d=f(f(-d*f(math.pi))/180)
        ox1=f(math.cos(d)*w-math.sin(d)*h);oy1=f(math.sin(d)*w+math.cos(d)*h)
        ox2=f(math.cos(d)*-w-math.sin(d)*h);oy2=f(math.sin(d)*-w+math.cos(d)*h)
        points.extend(map(f,[x-ox1,y-oy1,x-ox2,y-oy2,x+ox1,y+oy1,x+ox2,y+oy2]))
    letters.append('        new LetterData { Points = ['+', '.join(str(n)+'f' for n in points)+'] },\n')
stages=['        [\n'+''.join(f'            {json.dumps(row.text)},\n' for row in item)+'        ],\n' for item in ET.parse(args.original/'Content/Xmls/Stages.xml').getroot().find('Asset')]
(out/'Data.cs').write_text('static class MmData\n{\n    public static List<LetterData> Letters() => [\n'+''.join(letters)+'    ];\n\n    public static List<List<string>> Stages() => [\n'+''.join(stages)+'    ];\n}\n')
print(f'Compiled {len(letters)} Mazer Mayhem glyphs and {len(stages)} maze layouts')
