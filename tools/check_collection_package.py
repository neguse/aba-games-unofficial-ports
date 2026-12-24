#!/usr/bin/env python3
"""Inspect a staged collection without launching games or changing save data."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import subprocess
import wave
from build_collection import LIBRARIES, PROGRAM, SOURCE

ROOT=Path(__file__).resolve().parent.parent
MACHINES={'linux-x64':62,'linux-arm64':183}

def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('directory',type=Path)
    parser.add_argument('--rid',required=True,choices=MACHINES)
    parser.add_argument('--report',type=Path)
    args=parser.parse_args();root=args.directory.resolve()
    catalog=json.loads((ROOT/'native/catalog.json').read_text())
    manifest=json.loads((root/'package.json').read_text())
    assert manifest['runtime']==args.rid
    assert re.fullmatch(re.escape(SOURCE)+'[0-9a-f]{40}',manifest['source']),manifest['source']
    assert manifest['games']==catalog and len(catalog)==13
    required=['run.sh','collection.slang','font.ttf','FONT-LICENSE.txt','README.md']
    required+=['native/'+x for x in [PROGRAM,*LIBRARIES,'ODE-LICENSE.TXT','ODE-LICENSE-BSD.TXT','LUB-LICENSE','LUB-THIRD_PARTY_LICENSES.md',
        'licenses/SDL/LICENSE.txt','licenses/openxr/LICENSE','licenses/slang/LICENSE']]
    if args.rid=='linux-arm64': required.append('native/THIRD_PARTY_NOTICES.txt')
    for name in required:
        p=root/name
        assert p.is_file() and p.stat().st_size>0, name
    for name in ['run.sh','native/'+PROGRAM]:
        assert (root/name).stat().st_mode&0o111,name
    audio_count=image_count=0
    for game in catalog:
        directory=root/'games'/game['id']
        assert (directory/'LICENSE.txt').is_file(),game['id']
        for path in (directory/'audio').glob('*.wav'):
            with wave.open(str(path),'rb') as stream:
                assert stream.getsampwidth()==2 and stream.getnframes()>0,path
            audio_count+=1
        for path in (directory/'images').glob('*.png'):
            assert path.read_bytes().startswith(b'\x89PNG\r\n\x1a\n'),path
            image_count+=1
    libraries=[]
    for path in sorted(root.rglob('*')):
        if not path.is_file(): continue
        assert not path.is_symlink(),path
        with path.open('rb') as stream:header=stream.read(20)
        if not header.startswith(b'\x7fELF'):continue
        assert int.from_bytes(header[18:20],'little')==MACHINES[args.rid],path
        dynamic=subprocess.check_output(['readelf','-d',path],text=True,stderr=subprocess.DEVNULL)
        # Everything is found from the package, wherever it is.
        for folders in re.findall(r'(?:runpath|rpath): \[([^]]*)\]',dynamic):
            assert all(folder.startswith('$ORIGIN') for folder in folders.split(':')),f'{path}: {folders}'
        versions=subprocess.check_output(['readelf','--version-info',path],text=True,stderr=subprocess.DEVNULL)
        libraries.append({'path':str(path.relative_to(root)),
            'sha256':hashlib.sha256(path.read_bytes()).hexdigest(),
            'needed':re.findall(r'Shared library: \[([^]]+)\]',dynamic),
            'glibc':sorted(set(re.findall(r'\bGLIBC_[0-9.]+',versions))),
            'glibcxx':sorted(set(re.findall(r'\bGLIBCXX_[0-9.]+',versions)))})
    report={'status':'passed','rid':args.rid,'games':len(catalog),'pcm_wav_files':audio_count,'png_files':image_count,'elf_files':libraries,
            'verification_scope':'File/architecture/asset/license/dependency metadata only; no rendered pixels or physical device validation'}
    if args.report:
        args.report.parent.mkdir(parents=True,exist_ok=True);args.report.write_text(json.dumps(report,indent=2)+'\n')
    needs=[max((version for library in libraries for version in library[name]),key=lambda version:[int(x) for x in version.split('_')[1].split('.')])
           for name in ['glibc','glibcxx']]
    print(f"Package check passed: {args.rid}, {len(catalog)} games, {len(libraries)} ELF files, {audio_count} WAVs, {image_count} PNGs, needs {' and '.join(needs)}")
if __name__=='__main__':main()
