"""Rebuild only the temporary ARM file helper with NBT toolchain 1.3.0."""
from pathlib import Path
import os, subprocess as sp, hashlib
os.chdir(Path(__file__).resolve().parent)
tc=Path(os.environ["NBT_TOOLCHAIN"]).resolve()
q=tc/"armv7a-nbt/qnx"
lib=q/"lib"
os.environ["PATH"]=str(tc/"bin")+os.pathsep+os.environ["PATH"]
def run(*args):
    sp.run(list(map(str,args)),check=True)
flags="--target=armv7a-none-eabi -marm -march=armv7-a -mfpu=vfpv3-d16 -mfloat-abi=softfp -fno-short-enums -fPIC -D__QNXNTO__ -D__QNX__ -D__unix__ -D__unix -D__ELF__ -D__ARM__ -D__LITTLEENDIAN__ -D_QNX_SOURCE -nostdlibinc -mno-unaligned-access -std=c11 -Os -Wall -Wextra -Werror".split()
run("clang",*flags,"-isystem",q/"include","-c","fileops.c","-o","../out/helper.o")
run("ld.lld.exe" if os.name=="nt" else "ld.lld","--no-rosegment","--hash-style=both","-z","norelro","-z","max-page-size=4096","--target2=got-rel","--gc-sections","--image-base=0x100000","-e","_start","-L"+str(lib),lib/"crt1.o","-o","fileops","../out/helper.o","-lc",lib/"libclang_rt.builtins.a")
run("llvm-strip","fileops")
for s in ["fileops","fileops.c"]:
    print(s,hashlib.sha256(Path(s).read_bytes()).hexdigest())
