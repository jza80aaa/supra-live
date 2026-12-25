[NBTFoundry/toolchains v1.3.0](https://github.com/NBTFoundry/toolchains/blob/74420fbfa0a3af862e98771b24b61ce2d6f080b5/qnx/crt/crt1.S) · MPL-2.0

- 上流の qnx/crt/crt1.S を無改変で収録しました。QNX の起動処理を行い、アプリの main を呼び出します。
- Unmodified QNX program startup code from NBTFoundry/toolchains. It initializes the runtime before main.
- Commit 74420fbfa0a3af862e98771b24b61ce2d6f080b5
- Git blob 5efbaf9e01db0bb204ae7c94a2a64ac7fad3c0b3

## 再現手順 / Reproduction

NBT toolchain 1.3.0 の bin をPATHに追加し、この文書のあるフォルダで実行します。Use the packaged Clang from NBT toolchain 1.3.0 in this directory.

~~~sh
clang --target=armv7a-none-eabi -marm -march=armv7-a -mfpu=vfpv3-d16 -mfloat-abi=softfp -fno-short-enums -c qnx/crt/crt1.S -o crt1.o
sha256sum crt1.o
~~~

SHA-256  24bdc4322f073d10fe63c3fd220eefd05ebfcd71731609da875b987fba88899e
