# 画面遷移とワーニング機能

**日本語** · [English](navigation.en.md) · [概要](../README.md) · [初期導入・USB更新](guide.md)

このページの画面例はPCで描画した模擬表示です。[実車での確認範囲](faq.md#vehicles) · [操作上の注意と略語](faq.md#issues)

[画面遷移図を拡大](navigation.svg)

![起動と終了、表示変更、警告、部位、設定、データ取得の6経路](navigation.svg)



## 01　起動と終了

最初に表示言語を選びます。上部タブを回して選択し、PUSH で決定します。操作を終えるときは上部の EXIT を使います。

画面・項目 | 操作 | 結果
--- | --- | ---
純正の車両情報 | Supra Live | 初回の言語選択
初回の画面描画後 | 診断を自動開始 | 保存した経路で取得
上部タブ | EXIT → PUSH | 純正画面へ

![起動と終了 · language](../images/language.png)

## 02　DRIVE　表示と編集

A はセンター、B は同期グラフ、C は大型2連、D は CHRONO です。決定すると表示へ直接戻ります。取消時は一つ前のメニューに戻ります。A〜C はお気に入りや項目の変更に対応します。

画面・項目 | 操作 | 結果
--- | --- | ---
メーター表示 | PUSH | DRIVE MENU
レイアウト変更 | A / B / C / D を決定 | 選択したメーターへ
メーター項目変更 | 枠を選択 → 項目決定 | 枠選択に戻る
ピーク値リセット | PUSH | 最大・最小と履歴を消去

![DRIVE　表示と編集 · drive-menu](../images/drive-menu.png)

![DRIVE　表示と編集 · layouts](../images/layouts.png)

![DRIVE　表示と編集 · center](../images/center.png)

![DRIVE　表示と編集 · graph](../images/graph.png)

![DRIVE　表示と編集 · twin](../images/twin.png)

![DRIVE　表示と編集 · chrono](../images/chrono.png)

## 03　WARNINGS　警告設定

初期設定は6項目ともOFFです。警告をONにし、方向としきい値を決めて保存します。「以上」は赤を黄より高く、「以下」は赤を黄より低くします。例の黄1.15、赤1.65 bar(g) は模擬値です。設定の推奨値ではありません。同じレベルは2.5秒ごとに交代します。音声をOFFにしても表示は続きます。

画面・項目 | 操作 | 結果
--- | --- | ---
DRIVE MENU | 警告設定 | 6項目と警告音声
監視する項目 | 有効・方向・黄・赤 | 保存 → 一覧へ
戻る | DRIVE MENU → 閉じる | メーターへ

![WARNINGS　警告設定 · warnings](../images/warnings.png)

![WARNINGS　警告設定 · edit-warning](../images/edit-warning.png)

![WARNINGS　警告設定 · caution](../images/caution.png)

![WARNINGS　警告設定 · critical](../images/critical.png)

## 04　SYSTEM　構造と一覧

SETTINGS の「各部の 3D オープニング」で部位ごとの演出を設定できます。構造図では車両データに応じてピストンの動きや冷却水の流れを模式的に表示します。ピストンの位置や流れは実測の位相や流量を示しません。取得できない値は横線になります。

画面・項目 | 操作 | 結果
--- | --- | ---
9部位から選択 | PUSH | 構造図
構造図 | PUSH | 項目一覧
項目一覧 | PUSH | 構造図
メニューを並べ替える | 2部位を選択 | 順序を交換

![SYSTEM　構造と一覧 · system](../images/system.png)

![SYSTEM　構造と一覧 · engine](../images/engine.png)

![SYSTEM　構造と一覧 · cooling](../images/cooling.png)

## 05　SETTINGS　設定と更新

レイアウト、表示項目、警告、音声、単位などを保存します。単位変更は表示に反映され、警告の内部判定は変わりません。

画面・項目 | 操作 | 結果
--- | --- | ---
表示 / Language | 日本語・英語・ドイツ語 | 画面の言語を変更
表示単位 | 一括または個別 | 表示に反映
USB から更新 | ファイル選択 → 検証 | 確認 → 更新
前のバージョンに戻す | バックアップ確認 | 確認 → 復元

![SETTINGS　設定と更新 · settings](../images/settings.png)

![SETTINGS　設定と更新 · units](../images/units.png)

## 06　LIVE DATA　通信と記録

保存した経路で自動開始し、手動停止後は同じ起動中に勝手に再開しません。別経路への自動切替は AUTO のみです。独立した DID 一覧と CDS 一覧はありません。入力確認のステアリングローラー機能は初期OFFの停車中試験用です。純正機能との競合は未確認です。

画面・項目 | 操作 | 結果
--- | --- | ---
DID 開始／停止 | PUSH | 読み取り切替
接続設定 | 経路・再接続 | 戻る → 接続設定の行
基本／追加データ | PUSH | 表示項目を切替
USB ログ | 保存 | 結果表示
HUD / METER・入力確認 | PUSH | 各画面 → 戻る

![LIVE DATA　通信と記録 · live](../images/live.png)
