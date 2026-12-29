# Supra Live v0.8.7

**日本語** · [English](README.en.md) · [導入実績・FAQ](docs/faq.md) · [初期インストール](docs/guide.md) · [画面遷移図](docs/navigation.md) · [リリース履歴](CHANGELOG.md)

> Supra Live は日本国内向けに無償で提供する非公式のファンアプリです。トヨタ自動車株式会社の公式製品ではなく、同社の公認・承認・協賛を受けていません。

スープラのセンターディスプレイに車両データを表示する非公式アプリです。 **TRACK 1・2とPIT表示を追加し、表示言語を12言語に拡大しました。** 純正「車両情報」から起動します。NBT App Manager は不要です。

[日英リリースノート・ダウンロード](https://github.com/jza80aaa/supra-live/releases/tag/v0.8.7) · R7はPCで模擬試験を実施しました。R7の実車動作・復旧は未確認です。

**画面例**　TRACK 1のRACE表示とTRACK 2のPIT表示です。画面例はPCでの模擬表示です。

![TRACK 1 · RACE](images/track1-race.png)

![TRACK 2 · PIT](images/track2-pit.png)

## v0.8.7 R7の主な変更点

- **TRACK**　TRACK 1は油温・水温・デフ油温・油圧を大きく、TRACK 2は回転数バーを中心に表示します。TRACK → PUSH でレイアウト、表示モード、警告、計測詳細を選べます。
- **PIT**　AUTOでは車速ゼロの有効な通知が続くとPIT表示に切り替わります。初期値は15秒、設定範囲は1〜60秒です。経過時間、最高値、取得できたタイヤ空気圧・温度を確認できます。発進するとRACE表示に戻ります。
- **警告**　初期状態はDRIVEが全OFF、TRACKが全ONです。保存済みの設定は引き継ぎます。TRACKのしきい値は表示確認用の仮設定です。油圧は絶対圧で表示します。車両本来の警告を優先してください。
- **通信**　LIVE DATAは **SETTINGS → LIVE DATA** に移動しました。起動時は毎回AUTOで、MOSTでの初回取得とHSFZの接続準備を並行します。手動の経路とIPはその回のみ有効です。DoIPは廃止しました。左上のHzは直近1秒間の正常な診断応答数です。
- **DRIVE・SYSTEM**　CHRONOのギア表示、ミッション温の取得、画面ごとの読み取り周期を見直しました。潤滑では油面センサーの生値、リアデフでは電源電圧2系統を確認できます。
- **12言語**　日本語、英語、ドイツ語、イタリア語、フランス語、スペイン語、中国語（繁体字・簡体字）、韓国語、アラビア語、ポーランド語、タイ語に対応します。音声は英語です。


## 実車での導入実績

**日本・米国・オーストラリア・イタリア・サウジアラビア・アラブ首長国連邦（ドバイ）・マレーシア**の7か国から導入成功の報告をいただいています。報告には異なる仕様の車両が含まれ、全車の導入版や動作範囲は未確認です。

日本仕様の開発車（GRスープラ 3.0・6MT、NBT Evo `NBTevo_T22181I`）では **v0.8.6 R10** をWindows版 v0.4.14 で導入し、再起動後に純正「車両情報」への表示を確認しました。v0.8.5の実車試験では車両データ表示とダイヤル操作を確認しています。

- [車両・バージョン別の確認範囲と海外での導入条件](docs/faq.md#vehicles)
- [アンインストール・前の版への復元](docs/faq.md#recovery) · [ディーラー更新・リコール前の確認](docs/faq.md#dealer)
- [既知の問題と略語](docs/faq.md#issues) · [R7の確認範囲](docs/faq.md#r7)

## 導入と更新

- **v0.8.6 をお使いの方**　USBメモリの直下に `SupraLive-v0.8.7-r7.update` を置き、Supra Live の SETTINGS → USB から更新 を開きます。メニューが操作できない場合はPCを使います。
- **初回導入**　[v0.8.7 のリリースページ](https://github.com/jza80aaa/supra-live/releases/tag/v0.8.7) で `SupraLive-Installer-v0.4.14-Windows-x64.zip` と `Supra-Live-v0.8.7-QNX-r7.zip` を取得します。Windows版だけを展開し、車載用ZIPはそのまま選択します。DID Checkと共通のインストーラーです。Windows用EXEは未署名です。車載機のSSHは事前に有効にしてください。[接続機器と導入手順](docs/guide.md)
- **「車両情報」に表示されない場合**　インストールが成功しても iDrive の再起動後に Supra Live が表示されないときは、[3000 HMI の3項目](docs/guide.md#hmi-app-settings)を確認してください。
- **初回起動**　純正「車両情報」→ Supra Live から起動し、表示言語を選びます。診断はAUTOで始まります。停止は SETTINGS → LIVE DATA → 診断停止 です。

以下のDRIVE画面には旧版の例も含みます。上部タブはR7のTRACK画像を参照してください。

## 操作方法

ダイヤルを回して選び、押して決定します。DRIVE のメーター表示中に PUSH するとメニューが開きます。レイアウトを決定すると、そのままメーターへ戻ります。下層では「戻る」を選び、終了時は上部の EXIT を選択します。タップにも対応していますが、車載機から入力が届かない場合があります。倒し込み・BACK・OPTION は純正画面にも作用することがあります。

![4種類のレイアウト](images/layouts.png)

| 画面 | 主な機能 |
| --- | --- |
| DRIVE | センター、同期グラフ、大型2連、CHRONO。A〜Cの項目変更、警告設定、ピーク値リセット |
| TRACK | TRACK 1・2、RACE / PIT、計測詳細、最高値と警告 |
| SYSTEM | 9部位の構造図と動き、計測項目一覧、部位の並べ替え |
| SETTINGS | 音声、起動演出、言語、単位、USB更新、前のバージョンへの復元 |
| SETTINGS → LIVE DATA | 診断の開始・停止、接続設定、基本・追加データ、USBログ、HUD / METER、入力確認 |

![直列6気筒の模式表示](images/engine.png)

## ワーニング機能

DRIVE MENU → 警告設定 でブースト、ラムダ、高圧燃圧、油温、水温、吸気温に黄の注意と赤の警告を設定します。DRIVEの6項目は初期OFFです。TRACKの7項目は別設定で初期ONです。警告音声を切っても画面の警告は表示します。[画面遷移と設定例](docs/navigation.md)

![赤の警告の模擬表示](images/critical.png)

[起動アニメーション](images/startup.mp4)はPCで描画した演出のみの映像です（3.2秒・音声なし）。開発車で撮影した旧版の起動・メーター動画とは別のものです。標準版の HUD / METER はセンターディスプレイ上のプレビューです。

> QNX ARM・1280×480向けです。互換性は車両によって異なり、障害時の実車復旧は未確認です。操作は停車中に行い、車両本来の警告を優先してください。

## 配布ファイルと公開範囲

[GitHub Releases](https://github.com/jza80aaa/supra-live/releases) の v0.8.7 で、用途に合う添付ファイルを選択してください。

| 区分 | 内容 |
| --- | --- |
| アプリ | PC用 `Supra-Live-v0.8.7-QNX-r7.zip` とUSB用 `SupraLive-v0.8.7-r7.update` |
| Windows x64 | `SupraLive-Installer-v0.4.14-Windows-x64.zip` と対応ソース `SupraLive-Installer-v0.4.14-source.zip` |
| 公開ソース | [MOST関連の実装とQNX起動コード](src/README.md) と `SupraLive-v0.8.7-r7-source.zip`。対象ファイルの変更を含むソースとMPL本文 |
| 配布資料 | [権利表示](THIRD-PARTY-NOTICES.md)、`THIRD-PARTY-NOTICES.txt`、照合用 `SHA256SUMS`、日英の操作説明 |
| 非公開 | 提供対象外の独自描画・音声処理などの実装、内部の開発履歴、秘密鍵、認証情報、個人設定、実車ログ |

`v0.8.7-r7` の R7 は内部ビルド番号です。車載用ZIPには実行ファイルが含まれます。`plugin.cpp`、独自描画・音声処理などは非公開のため、公開ソースだけでアプリ全体は再ビルドできません。Windows版のソースは別のZIPです。[構成と検証結果](CHANGELOG.md)
