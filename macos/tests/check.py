# SPDX-License-Identifier: MPL-2.0
from pathlib import Path
import sys, subprocess, zipfile, tempfile

exe = Path(sys.argv[1]).resolve()

def check(path, label, expected=None):
    r = subprocess.run([str(exe), str(path)], capture_output=True, timeout=30)
    if r.returncode != (0 if expected else 1) or (expected and r.stdout.decode().strip() != expected):
        raise RuntimeError(label, r.returncode, r.stdout, r.stderr)
    print('PASS', label)

for index, item in enumerate(sys.argv[2:]):
    with tempfile.TemporaryDirectory() as temp:
        path = Path(item)
        check(path, path.name, ['Supra Live v0.8.6 R10  (#243)', 'Supra DID Check v0.4.8 R1  (#244)'][index])
        with zipfile.ZipFile(path) as z:
            files = {n:z.read(n) for n in z.namelist() if n.startswith('ID6')}
        xml = next(n for n in files if n.endswith('.xml'))
        manifest = next(n for n in files if n.endswith('.manifest'))
        def reject(label, changes, omit=None):
            sample = Path(temp) / (label+'.zip')
            with zipfile.ZipFile(sample,'w') as out:
                for n, b in {**files, **changes}.items():
                    if n != omit:
                        out.writestr(n, b)
            check(sample, label)
        reject('modified XML', {xml:files[xml]+b'\n'})
        reject('missing file', {}, xml)
        reject('no signature', {manifest:files[manifest].split(b'\n<!--')[0]})
        reject('traversal', {'../extra':b'x'})
        reject('ambiguous', {xml.upper():files[xml]})
        reject('extra binary', {'unknown.exe':b'x'})
        bad = Path(temp) / 'broken.zip'
        bad.write_bytes(b'broken')
        check(bad, 'invalid ZIP')
if len(sys.argv) not in (3,4):
    raise ValueError("Expected verifier, Live ZIP, optional DID ZIP")
