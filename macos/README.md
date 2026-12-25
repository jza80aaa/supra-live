# iDrive Installer for Mac v0.1.0 beta 1

**テスト版です。Mac実機での手動操作と実車での動作は未テストです。** トヨタ自動車株式会社の非公式・非公認アプリです。[リスクと免責事項](licenses/DISCLAIMER.md)をご確認ください。既存のWindows版は引き続き利用できます。

## テストの進め方

1. macOS 15 以降を想定しています。Apple Silicon 用は `arm64`、Intel 用は `x64` です。配布 ZIP を展開してアプリを開きます。Developer ID 署名と Apple の公証はありません。macOS が起動を止めた場合はそこで中止してください。セキュリティ設定の変更は不要です。
2. **車に接続せずに** [Supra Live v0.8.6](https://github.com/jza80aaa/supra-live/releases/tag/v0.8.6) の `Supra-Live-v0.8.6-QNX.zip` を展開せずに選びます。「Supra Live v0.8.6 R10 (#243)」が正解です。正規の Supra DID Check v0.4.8 R1 をお持ちなら、そちらは「Supra DID Check v0.4.8 R1 (#244)」です。車載ファイル4点を検証します。署名のない旧版、.update、Windows用ZIPは対象外です。
3. **実車確認は任意です。** 管理権限、停車状態、安定電源、復旧手段を確保できない場合はここで終了してください。誤った書き込みや中断で純正機能が使えなくなるおそれがあります。対象は NBT Evo の QNX 6.5.0 ARM です。NBTevo_T22181I（1280×480）は試験扱いです。互換性の判定は実車での動作を保証しません。
4. SSH が有効なご自身の車載機と Mac を ENET で接続します。SSH 有効化機能は含みません。接続先とユーザー名を確認し、パスワードを入力して「接続・互換性確認」を選びます。Macがローカルネットワークの許可を求めた場合は用途を確認してください。許可後も初回接続が時間切れになった場合は「接続・互換性確認」を再実行します。ホスト鍵を信頼できる記録と照合できない場合は中止します。確認だけなら車載機への書き込みはありません。
5. 変更する場合のみ対象アプリを終了し、パスワードを再入力します。インストール・更新またはアンインストールを選び、対象、変更内容、警告を確認します。意図と異なる場合は中止してください。変更前に Mac へバックアップを保存し、読み戻して確認します。同一内容は再導入しません。処理中にケーブルや電源を切らないでください。自動再起動はありません。
6. バックアップ保存先は `~/Library/Application Support/Supra Live/Mac Preview/Backups/` です。認証用のローカル鍵と一緒に非公開で保管してください。バックアップは暗号化されません。復元用ボタンはありません。SSHパスワードは保存しません。

報告は macOS の版、CPU 種別、起動可否、選択したアプリと版、どこまで進んだかだけで十分です。パスワード、IP、鍵、個人名、VIN、ログ全文、バックアップは公開しないでください。

## Build and test

**Experimental. No manual tests on a physical Mac or in a vehicle.** Start with offline ZIP verification. Do not change security settings if launch is blocked. No Apple Developer ID or notarization. Only connect to an authorized, SSH-enabled head unit with the vehicle parked, stable power and a recovery plan. Confirm the SSH host key independently. Use the compatibility check before considering changes. Read the [disclaimer](licenses/DISCLAIMER.md). Backups are local, unencrypted and authenticated separately from Windows. No automatic reboot or SSH activation.

The [workflow](../.github/workflows/mac-preview.yml) builds separate macOS 15+ binaries using Swift/AppKit and .NET 10 Native AOT. Run from this directory on macOS with Xcode tools, Python 3, Paramiko for tests, Homebrew libssh2 and its OpenSSL dependency. Use the two unmodified ZIPs from [v0.8.6](https://github.com/jza80aaa/supra-live/releases/tag/v0.8.6). The third argument is optional and enables the additional two-app checks.

~~~sh
python3 build.py SupraLive-Installer-v0.4.14-Windows-x64.zip Supra-Live-v0.8.6-QNX.zip [Supra-DID-Check-v0.4.8-QNX-r1.zip]
~~~

The script verifies the published Windows ZIP and reads the QNX fileops resource as data without running Windows code. Its source and rebuild script are under input, with [QNX startup source](nbt-toolchain/README.md). To rebuild fileops separately, set NBT_TOOLCHAIN to NBTFoundry toolchains 1.3.0, create out and run python3 input/build-helper.py. The resulting binary must match the hash in build.py.

### Source and notices

Derived from Supra Live iDrive Installer v0.4.14 under [MPL-2.0](LICENSE). The macOS port adapts the package verifier, backup integrity, SSH transport, display and QNX deployment code. The installer uses iDriveDeck v0.7.19 profiles and lock conventions ([MIT notice](licenses/ID6-Apps.txt)). Editable NBT Evo defaults follow [NBTFoundry/installer](https://github.com/NBTFoundry/installer). Runtime notices for libssh2, OpenSSL and .NET accompany the application in Contents/Resources. No vehicle application, credentials or signing secrets are bundled.
