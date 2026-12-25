# Supra Live v0.8.6 · MOST / QNX

MOSTのデータ読取・ダイヤル入力とQNXの起動に使うソースを収録しています。DSIクライアントと関連ヘッダー8件、診断と入力関連5件、[QNX起動コード](nbt-toolchain/README.md)1件です。独自の描画や音声などを含むアプリ全体のビルドには使えません。

This subset includes eight DSI client files, five diagnostic and controller files and one [QNX startup file](nbt-toolchain/README.md). It cannot build the complete app.

- [ステアリングローラーの試験処理 / Experimental wheel input](idrive/src/wheel_hold.hpp)
- [入力状態の解釈 / Status mapping](idrive/src/rotary.hpp) · [キー定義 / Key definitions](idrive/src/physical.hpp)
- [入力の参照元 / Controller mapping origin](https://github.com/NBTFoundry/manager/tree/7dfa4c8e9fca2f3275bf7f27f15bab9d4e3cbc34) · MPL-2.0
- [診断と受信 / Diagnostics and input](idrive/src/most_diagnostic.cpp) now handles controller notifications on the existing connection.

- [Mozilla Public License 2.0](../LICENSES/MPL-2.0.txt) applies to the source in this directory.
- [Origin and changes / 参照元と変更内容](idrive/vendor/most/NOTICE.txt)
- [DSI client](idrive/vendor/most/src/most/dsi_client.cpp) · [Read requests and responses](idrive/src/most_diagnostic.cpp) · [Frames](idrive/src/most_frames.hpp)

## 構文検査 / Syntax check

Linuxでこのディレクトリから実行します。車両への接続は不要です。Run from this directory on Linux. No vehicle connection is required.

~~~sh
g++ -std=c++14 -pthread -fsyntax-only -Iidrive/vendor/most/include idrive/vendor/most/src/most/dsi_client.cpp idrive/src/most_diagnostic.cpp
~~~
