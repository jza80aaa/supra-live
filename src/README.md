# Supra Live v0.8.4 · MOST / QNX

車両データの読み取りと起動に使用するソースです。DSIクライアントと関連ヘッダー8件、読み取り要求と応答処理2件、[QNX起動コード](nbt-toolchain/README.md)1件を収録しています。画面や音声などを含むアプリ全体のビルドには使えません。

This subset contains eight DSI client files, two read-only diagnostic files and one [QNX startup source](nbt-toolchain/README.md). It does not build the complete app.

- [Mozilla Public License 2.0](../LICENSES/MPL-2.0.txt) applies to the source in this directory.
- [Origin and changes / 参照元と変更内容](idrive/vendor/most/NOTICE.txt)
- [DSI client](idrive/vendor/most/src/most/dsi_client.cpp) · [Read requests and responses](idrive/src/most_diagnostic.cpp) · [Frames](idrive/src/most_frames.hpp)

## 構文検査 / Syntax check

Linuxでこのディレクトリから実行します。車両への接続は不要です。Run from this directory on Linux. No vehicle connection is required.

~~~sh
g++ -std=c++14 -pthread -fsyntax-only -Iidrive/vendor/most/include idrive/vendor/most/src/most/dsi_client.cpp idrive/src/most_diagnostic.cpp
~~~
