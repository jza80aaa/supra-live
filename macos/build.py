# SPDX-License-Identifier: MPL-2.0
import hashlib, platform, plistlib, subprocess, sys, shutil, zipfile, os
from pathlib import Path

def run(*args):
    print("Starting",str(args[0]),flush=True)
    subprocess.run([str(a) for a in args], check=True,timeout=420)

if sys.platform != 'darwin' or len(sys.argv) not in (3,4):
    sys.exit("macOS only. python3 build.py INSTALLER_ZIP LIVE_ZIP [DID_ZIP]")
cpu = {'arm64':'arm64','x86_64':'x64'}[platform.machine()]
root = Path(__file__).resolve().parent
base = root / 'out' / cpu
binary = base / 'native'
name = 'iDrive-Installer-v0.1.0-beta.1-macOS-' + cpu
app = base / (name + '.app')
binDir = app / 'Contents' / 'MacOS'
binDir.mkdir(parents=True, exist_ok=True)
resources = app / 'Contents' / 'Resources'
resources.mkdir(exist_ok=True)
(resources/'LICENSE').write_bytes((root/'LICENSE').read_bytes())
(app/'Contents'/'Info.plist').write_bytes(plistlib.dumps({
    'CFBundleExecutable':'Preview',
    'CFBundleIdentifier':'io.github.jza80aaa.idrive.preview',
    'CFBundleName':'iDrive Preview',
    'CFBundleVersion':'1',
    'CFBundleShortVersionString':'0.1.0',
    'CFBundlePackageType':'APPL',
    'LSMinimumSystemVersion':'15.0',
    'NSHighResolutionCapable':True,
    'NSLocalNetworkUsageDescription':'Connect to your selected head unit over SSH for compatibility checks and app management.',
}))
# Use exactly the signed-off fileops helper from the published Windows release.
# The Windows executable is only read as data. Never start it.
def verify(path, digest):
    if hashlib.sha256(Path(path).read_bytes()).hexdigest()!=digest:
        raise ValueError("Input hash mismatch: "+str(path))

verify(sys.argv[1],"c47d1840d50280022afba369c6a032abedc9aac5947a58c250d871dbE0e4e09c".lower())
verify(root/'input/profiles.json',"79dee3b86afc712c8bdd68f2deadacd523f7f43d125a7457241510c0881b7d12")
with zipfile.ZipFile(sys.argv[1]) as distribution:
    blob=distribution.read("SupraLive-Installer.exe")
(root/'out/fileops').write_bytes(blob[66404:66404+5352])
verify(root/'out/fileops',"d7babe23c49774e386ff98b8e9f79383c56407f575e04b23f3ba01c0279bee42")
run('dotnet','run','--project',root/'tests/Sim.csproj','-c','Release','--',*sys.argv[2:])
run('dotnet','publish',root/'core'/'Verifier.csproj','-c','Release','-r','osx-'+cpu,'-o',binary)
helper = binDir/'Verifier'
run('install','-m','755',binary/'Verifier',helper)
run('xcrun','swiftc','-O','-swift-version','5','-target',platform.machine()+'-apple-macosx15.0',root/'main.swift','-o',binDir/'Preview')
def prefix(name):
    return Path(subprocess.check_output(['brew','--prefix',name],text=True).strip())
frameworks=app/'Contents'/'Frameworks'
frameworks.mkdir(exist_ok=True)
for lib in ['libssh2.1.dylib','libcrypto.3.dylib']:
    src=prefix('libssh2' if 'ssh2' in lib else 'openssl@3')/'lib'/lib
    dst=frameworks/lib
    shutil.copyfile(src,dst)
    dst.chmod(0o755)
    run('install_name_tool','-id','@loader_path/'+lib,dst)
    deps=subprocess.check_output(['otool','-L',dst],text=True).splitlines()[2:]
    for line in deps:
        dep=line.strip().split(' (')[0]
        if dep.endswith('/libcrypto.3.dylib'):
            run('install_name_tool','-change',dep,'@loader_path/libcrypto.3.dylib',dst)
        elif not dep.startswith(('/usr/lib/','/System/Library/')):
            raise RuntimeError('Unexpected linkage '+dep)
    run('otool','-L',dst)
    run('codesign','--force','--sign','-',dst)
for path in (root/'licenses').glob('*'):
    shutil.copy(path,resources)
openssl_license=prefix('openssl@3')/'LICENSE.txt'
if not openssl_license.is_file():
    openssl_license=next(path for path in prefix('openssl@3').glob('LICENSE*') if path.is_file())
shutil.copy(openssl_license,resources/'OpenSSL-LICENSE.txt')
for name in ['libssh2','openssl@3']:
    run('brew','list','--versions',name)
pack=Path.home()/'.nuget/packages'/('microsoft.netcore.app.runtime.osx-'+cpu)
notices=list(pack.glob('10.*/*'))
for name in ['LICENSE.TXT','THIRD-PARTY-NOTICES.TXT']:
    matches=sorted(p for p in notices if p.name.upper()==name)
    if not matches:
        sdk=Path(subprocess.check_output(['dotnet','--list-sdks'],text=True).splitlines()[-1].split('[')[1].split(']')[0]).parent
        matches=[p for p in sdk.iterdir() if p.name.upper()==name]
    shutil.copy(matches[-1],resources/('dotnet-'+name))
for target in [helper, app]:
    run('codesign','--force','--sign','-',target)
run('codesign','--verify','--strict','--deep',app)
run(helper,'--lib')
run(sys.executable,root/'tests'/'check.py',helper,*sys.argv[2:])
run(sys.executable,root/'tests'/'ssh.py',frameworks/'libssh2.1.dylib')
run(binDir/'Preview','--smoke',sys.argv[2])
archive = base/(name+'.zip')
run('ditto','-c','-k','--keepParent',app,archive)
archive.with_suffix('.sha256').write_text(hashlib.sha256(archive.read_bytes()).hexdigest()+'  '+archive.name+'\n')
