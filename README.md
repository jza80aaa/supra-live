# Supra Live v0.8.6

**日本語** · [English](README.en.md) · [初期インストール](docs/guide.md) · [画面遷移図](docs/navigation.md) · [リリース履歴](CHANGELOG.md)

> Supra Live は日本国内向けに無償で提供する非公式のファンアプリです。トヨタ自動車株式会社の公式製品ではなく、同社の公認・承認・協賛を受けていません。

スープラのセンターディスプレイに車両データを表示するアプリです。4つ目のレイアウト「CHRONO」を追加しました。表示項目や警告設定、言語、単位は次回起動時にも引き継ぎます。

![DRIVE D の CHRONO](images/chrono.png)

## 高速診断なしでも滑らかなメーター表示

通常の診断周期でも、針とグラフが滑らかに動くようにしました。次のデータを受け取るまでの針の動きを補間し、グラフは連続して取得できた区間だけをつなぎます。数値表示、警告判定、ピーク値、USBログには、この補間を使いません。

描画処理も見直しました。メーターの目盛りや背景を再利用し、DRIVE では変化した部分を優先して転送します。CHRONO の歯車やピストンの描画負荷も抑えました。

## SYSTEM の3D表示を拡充

部位ごとの3Dオープニングに続く構造図で、直列6気筒のピストンの動きや冷却水の流れを車両データに合わせて表示します。動きは仕組みを説明するための模式表現です。

## 導入と更新

- **v0.8.5 をお使いの方**　USBメモリの直下に `SupraLive-v0.8.6.update` を置き、Supra Live の SETTINGS → USB から更新 を開きます。メニューが操作できない場合はPCを使います。
- **初回導入**　[v0.8.6 のリリースページ](https://github.com/jza80aaa/supra-live/releases/tag/v0.8.6) で `SupraLive-Installer-v0.4.14-Windows-x64.zip` と `Supra-Live-v0.8.6-QNX.zip` を取得します。Windows版だけを展開し、車載用ZIPはそのまま選択します。DID Checkと共通のインストーラーです。Windows用EXEは未署名です。車載機のSSHは事前に有効にしてください。[接続機器と導入手順](docs/guide.md)
- **「車両情報」に表示されない場合**　インストールが成功しても iDrive の再起動後に Supra Live が表示されないときは、[3000 HMI の3項目](docs/guide.md#hmi-app-settings)を確認してください。
- **初回起動**　純正「車両情報」→ Supra Live で起動します。起動演出の前に日本語・英語・ドイツ語から選びます。音声は英語です。診断データの読み取りは自動で始まり、LIVE DATA で停止できます。

![初回の言語選択](images/language.png)

## 操作方法

ダイヤルを回して選び、押して決定します。DRIVE のメーター表示中に PUSH するとメニューが開きます。レイアウトを決定すると、そのままメーターへ戻ります。下層では「戻る」を選び、終了時は上部の EXIT を選択します。タップにも対応していますが、車載機から入力が届かない場合があります。倒し込み・BACK・OPTION は純正画面にも作用することがあります。

![4種類のレイアウト](images/layouts.png)

| 画面 | 主な機能 |
| --- | --- |
| DRIVE | センター、同期グラフ、大型2連、CHRONO。A〜Cの項目変更、警告設定、ピーク値リセット |
| SYSTEM | 9部位の構造図と動き、計測項目一覧、部位の並べ替え |
| SETTINGS | 音声、起動演出、言語、単位、USB更新、前のバージョンへの復元 |
| LIVE DATA | 診断の開始・停止、接続設定、基本・追加データ、USBログ、HUD / METER、入力確認 |

![直列6気筒の模式表示](images/engine.png)

## ワーニング機能

DRIVE MENU → 警告設定 でブースト、ラムダ、高圧燃圧、油温、水温、吸気温に黄の注意と赤の警告を設定します。初期状態は全6項目OFFです。警告音声を切っても画面の警告は表示します。[画面遷移と設定例](docs/navigation.md)

![赤の警告の模擬表示](images/critical.png)

[起動アニメーションを見る](images/startup.mp4)（3.2秒・音声なし）。画像と動画はPCで描画した模擬データです。R10 は内部ビルド番号です。標準版の HUD / METER はセンターディスプレイ上のプレビューです。

> QNX ARM・1280×480向けです。この版の実車動作と復旧は未確認です。操作は停車中に行い、車両本来の警告を優先してください。

## 配布ファイルと公開範囲

[GitHub Releases](https://github.com/jza80aaa/supra-live/releases) の v0.8.6 で、用途に合う添付ファイルを選択してください。

| 区分 | 内容 |
| --- | --- |
| アプリ | PC用 `Supra-Live-v0.8.6-QNX.zip` とUSB用 `SupraLive-v0.8.6.update` |
| Windows x64 | `SupraLive-Installer-v0.4.14-Windows-x64.zip` と対応ソース `SupraLive-Installer-v0.4.14-source.zip` |
| 公開ソース | [MOST関連の実装とQNX起動コード](src/README.md) と `SupraLive-v0.8.6-source.zip`。対象ファイルの変更を含むソースとMPL本文 |
| 配布資料 | [権利表示](THIRD-PARTY-NOTICES.md)、`THIRD-PARTY-NOTICES.txt`、照合用 `SHA256SUMS`、日英の操作説明 |
| 非公開 | 提供対象外の独自描画・音声処理などの実装、内部の開発履歴、秘密鍵、認証情報、個人設定、実車ログ |

アプリ本体には独自の画面や音声も含まれます。公開ソースはアプリ全体を再ビルドするための一式ではありません。[構成と検証結果](CHANGELOG.md)
