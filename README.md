# Supra Live v0.8.5

**日本語** · [English](README.en.md) · [初期インストール](docs/guide.md) · [画面遷移図](docs/navigation.md) · [リリース履歴](CHANGELOG.md)

> Supra Live は日本国内向けに無償で提供する非公式のファンアプリです。トヨタ自動車株式会社の公式製品ではなく、同社の公認・承認・協賛を受けていません。

スープラのセンターディスプレイに、エンジン回転数、ブースト圧、油温などの車両データを表示するアプリです。v0.8.5 では、純正ダイヤルの回転とPUSHで画面の選択・決定・戻る・終了を操作できます。

![SUPRA / LIVE の起動画面](images/startup.png)

[起動アニメーションを見る](images/startup.mp4)（3.2秒・PC描画・音声なし）。「SUPRA / LIVE」と「UNOFFICIAL FAN APP」には専用にデザインした書体を使っています。

![大型2連メーター](images/twin.png)

*画面はPC上の模擬表示です。通信状態と数値は実車での計測結果ではありません。画面左上の R13 は内部ビルド番号です。*

## ダイヤルでの操作

純正の「車両情報」から Supra Live を起動します。回して項目を選び、ダイヤルを押して（PUSH）決定します。DRIVE のメーター表示中に PUSH すると DRIVE MENU が開きます。メインの一覧の先頭で左へ回すと上部タブに戻ります。下層では「戻る」を選んで PUSH、終了するときは上部の EXIT を選んで PUSH します。

タッチ操作はサポート対象外です。倒し込みや BACK・OPTION は純正画面にも作用することがあります。旧版でUSB更新画面を開けない場合は、PCから車載用ZIPで更新してください。

## 導入方法

> **初回導入の前に、車載機側のSSHを別途有効にしてください。** iDrive Installer にSSHの有効化機能はありません。PCとの接続には、OBD-II端子用の有線ENETケーブルまたはWindows PCから通信できるWi-Fi ENET対応OBDアダプターを使います。実車での導入・復旧は未検証です。

**初回導入には [v0.8.5 のリリースページ](https://github.com/jza80aaa/supra-live/releases/tag/v0.8.5) から2つのZIPをダウンロードします。** `SupraLive-Installer-v0.4.11-Windows-x64.zip` だけを展開し、起動したインストーラーで `Supra-Live-v0.8.5-QNX.zip` を展開せずに選択します。

[接続機器の選び方、SSH用の外部ソフト候補、導入手順](docs/guide.md) をご確認ください。既存のSupra LiveにUSB更新機能がある場合は、アプリの SETTINGS から更新できます。純正システムの更新機能は使いません。

> 対象車載機、電源、バックアップを確認してください。操作は停車中に限り、車両本来の警告を優先してください。

## 4つの画面

| 画面 | 主な機能 |
| --- | --- |
| DRIVE | センターメーター、同期グラフ、大型2連メーターの切替、項目変更、警告設定 |
| SYSTEM | エンジン、冷却、吸気・過給、足回りなど9部位の詳細表示と並べ替え |
| SETTINGS | 英語メニュー音声、起動音声の試聴、3D演出、USB更新、復元 |
| LIVE DATA | 診断の開始・停止、接続設定、受信状況、DID一覧、USBログ保存、入力確認 |

![センターメーター](images/center.png)

MOST経由の診断は表示に必要な値を読み取ります。ECUの設定変更や故障コードの消去は行いません。標準版の HUD / METER はセンターディスプレイ上のプレビューです。

## ワーニング機能

**DRIVE → DRIVE MENU → 警告設定** でブースト、ラムダ、高圧燃圧、油温、水温、吸気温を選び、黄の注意と赤の警告を設定します。初期状態では6項目ともOFFです。通常のDRIVE表示中に判定し、警告音声をOFFにしても表示は続きます。

![ブーストの警告表示例](images/critical.png)

[警告の設定例、画面遷移図、冷却回路の画面例を見る](docs/navigation.md)

## 配布ファイルと公開範囲

[GitHub Releases](https://github.com/jza80aaa/supra-live/releases) の v0.8.5 で、用途に合う添付ファイルを選択してください。

| 区分 | 内容 |
| --- | --- |
| アプリ | PC用 `Supra-Live-v0.8.5-QNX.zip` とUSB用 `SupraLive-v0.8.5.update` |
| Windows x64 | `SupraLive-Installer-v0.4.11-Windows-x64.zip` と対応ソース `SupraLive-Installer-v0.4.11-source.zip` |
| 公開ソース | [MOST関連の実装とQNX起動コード](src/README.md) と `SupraLive-v0.8.5-source.zip`。対象ファイルの変更を含むソースとMPL本文 |
| 配布資料 | [権利表示](THIRD-PARTY-NOTICES.md)、`THIRD-PARTY-NOTICES.txt`、照合用 `SHA256SUMS`、日英の操作説明 |
| 非公開 | 提供対象外の独自描画・音声処理などの実装、内部の開発履歴、秘密鍵、認証情報、個人設定、実車ログ |

アプリ本体には独自の画面や音声も含まれます。公開ソースはアプリ全体を再ビルドするための一式ではありません。[構成と検証結果](CHANGELOG.md)
