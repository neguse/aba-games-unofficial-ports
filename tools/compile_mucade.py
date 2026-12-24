import argparse
import ast
from pathlib import Path
import re
from compile_title import bitmap, image
from compile_barrage import Compiler

parser = argparse.ArgumentParser()
parser.add_argument('original', type=Path)
args = parser.parse_args()
output = Path('build/mu-cade')
output.mkdir(parents=True, exist_ok=True)
source = (args.original / 'src/abagames/mcd/letter.d').read_text()
source = re.sub(r'//[^\n]*', '', source.split('spData =', 1)[1].rsplit(';', 1)[0])
def number(node):
    if isinstance(node, ast.List):
        return [number(item) for item in node.elts]
    if isinstance(node, ast.Constant) and isinstance(node.value, (int, float)):
        return node.value
    if isinstance(node, ast.UnaryOp) and isinstance(node.op, ast.USub):
        return -number(node.operand)
    if isinstance(node, ast.BinOp) and isinstance(node.op, ast.Sub):
        return number(node.left) - number(node.right)
    raise ValueError('Unsupported glyph expression')
letters = number(ast.parse(re.sub(r'(?<=\d)f\b', '', source.strip()), mode='eval').body)
def emit(value):
    return '[' + ', '.join(map(emit, value)) + ']' if isinstance(value, list) else str(value) + 'f'
pixels = bitmap(args.original / 'images/title.bmp', (320, 64, 24))
images, masks = [], []
for letter in range(5):
    panel = [pixels[y * 320 + letter * 64 + x] for y in range(64) for x in range(64)]
    mask = [(255, 255, 255, 0) if p[:3] == (0, 0, 0) else (0, 0, 0, 0) for p in panel]
    images.append(image(output, f'mu-cade-{letter}', panel, 64, 64, True))
    masks.append(image(output, f'mu-cade-mask-{letter}', mask, 64, 64, True))
(output / 'Data.cs').write_text(f'''static class McdData
{{
    // 文字ごとの線の [x, y, 幅, 長さ, 角度]。角度が 99999 の行で終わる。
    public static readonly List<List<List<float>>> letters = [
        {f',{chr(10)}        '.join(map(emit, letters))}
    ];
    public static readonly List<DrawImage> images = [
        {f',{chr(10)}        '.join(images)}
    ];
    public static readonly List<DrawImage> masks = [
        {f',{chr(10)}        '.join(masks)}
    ];
}}
''')
compiler = Compiler()
compiler.load(args.original / 'barrage')
if len(compiler.patterns) != 13:
    raise ValueError('Expected 13 Mu-cade patterns')
(output / 'BarrageCode.cs').write_text(compiler.emit())
print(f'Compiled {len(letters)} glyphs, five title images and {len(compiler.patterns)} Mu-cade patterns')
