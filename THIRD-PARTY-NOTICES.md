# Supra Live v0.8.7 · 権利表示 / Notices

Supra Live は日本国内向けに無償で提供する非公式のファンアプリです。トヨタ自動車株式会社の公式製品ではなく、同社の公認・承認・協賛を受けていません。

Supra Live is an unofficial fan app offered free of charge in Japan. It is not a Toyota Motor Corporation product and is not endorsed, approved or sponsored by Toyota Motor Corporation.

QNX ARM 標準版の権利表示です。部品ごとに適用条件が異なります。ライセンス文書には以前の版の記録も含まれます。旧版の配布先や部品一覧は現行版の案内には使用しません。

Notices for the standard QNX ARM edition. Each component has its own terms. Historical notices include references to earlier components and packages. See the current version's release notes for source availability.

- [MPL-2.0](LICENSES/MPL-2.0.txt) · [MOST and QNX startup sources](src/README.md) · [NBTFoundry Manager](https://github.com/NBTFoundry/manager/tree/8118af4329821fc48aa1ebc32581ff1c56edb650)
- [ID6 Apps / MIT](LICENSES/ID6-Apps-MIT.txt)
- [libretro-common and OpenH264 tables](LICENSES/Video.txt)
- [Monocypher](LICENSES/Monocypher.md) · [Individual copyright notices](LICENSES/Monocypher-headers.txt)
- LLVM runtime · [libc++](LICENSES/libcxx-LICENSE.txt) · [compiler-rt](LICENSES/compiler-rt-LICENSE.txt)
- [SUPRA / LIVE 専用書体の実装 / Custom lettering code · MIT](LICENSES/LiveType-MIT.txt)
- [DejaVu](LICENSES/DejaVu.txt) · [Noto Sans CJK](LICENSES/NotoSansCJK.txt)
- [Historical notices](LICENSES/Historical-notices.txt) · [Disclaimer](LICENSES/DISCLAIMER.md)

画面素材、音声、商標は個別に扱います。ソースのライセンスはこれらの再利用を一括して許諾するものではありません。

Artwork, audio, and trademarks are separate from the code licenses. No blanket permission for reuse of these assets is implied.

## ダイヤル入力 / Dial input

MOSTのコントローラー通知の解釈に NBTFoundry/manager の controller_feed.cpp と ccs.cpp を参考にした実装を含みます。[対応するソース](src/README.md) と [変更・由来の記録](src/idrive/vendor/most/NOTICE.txt) を収録しています。App Manager のインストールは不要です。

The controller status mapping adapts [NBTFoundry/manager](https://github.com/NBTFoundry/manager/tree/7dfa4c8e9fca2f3275bf7f27f15bab9d4e3cbc34) under MPL-2.0. See [source and changes](src/README.md). App Manager is not required.

v0.8.7 の診断アダプターはステアリング入力の試験用ヘッダーも使用します。 [Wheel input](src/idrive/src/wheel_hold.hpp) is included with the updated MOST adapter.

追加の英語音声「Chrono」は OpenAI Sound で制作し、長さと音量を調整しました。 The “Chrono” voice cue was generated with OpenAI Sound, trimmed and level adjusted.

## Windows版 iDrive Installer v0.4.14 / Windows installer

[GitHub Releases](https://github.com/jza80aaa/supra-live/releases/tag/v0.8.7) の `SupraLive-Installer-v0.4.14-source.zip` に C# 20件、ファイル操作用のCソース、QNX起動コード、ビルド手順、MPL-2.0本文を収録しています。Windows実行用ZIPにはID6 AppsのMIT通知、libssh2・zlibの条件と免責事項が含まれます。

The installer source archive `SupraLive-Installer-v0.4.14-source.zip` includes the 20 C# files, C helper, QNX startup source, build instructions, and MPL-2.0 text. The Windows package includes the ID6 Apps, libssh2 and zlib license notices.

## v0.8.7 表示用フォント / Display fonts

[NotoSans](LICENSES/NotoSans-OFL.txt) · [NotoSansArabic](LICENSES/NotoSansArabic-OFL.txt) · [NotoSansJP](LICENSES/NotoSansJP-OFL.txt) · [NotoSansKR](LICENSES/NotoSansKR-OFL.txt) · [NotoSansSC](LICENSES/NotoSansSC-OFL.txt) · [NotoSansTC](LICENSES/NotoSansTC-OFL.txt) · [NotoSansThai](LICENSES/NotoSansThai-OFL.txt) · SIL Open Font License 1.1
