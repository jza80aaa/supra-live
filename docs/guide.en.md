# Supra Live v0.8.5 | First installation and USB updates

[日本語](guide.md) · **English** · [Overview](../README.en.md)

> Supra Live is an unofficial fan app offered free of charge in Japan. It is not a Toyota Motor Corporation product and is not endorsed, approved or sponsored by Toyota Motor Corporation.

**Use a Windows PC for the first installation.** The `.update` file requires an existing installation with USB update support. Do not use the factory system updater.

> This build targets a QNX ARM development environment at 1280×480. The installer treats NBTevo_T22181I as experimental. The factory interface may fail to start. Compatibility, installation, and recovery have not been verified in a vehicle. Work only while parked. Stop unless stable power and a known PC recovery method are available. [Disclaimer](../LICENSES/DISCLAIMER.md)

## Upgrading from v0.8.4

If you can open SETTINGS → USB から更新, use the USB instructions below. If the old menu does not respond, use the Windows installer with the v0.8.5 QNX ZIP. Follow the connection and verification steps below. Expect an update for the existing Supra Live entry #243 and check the installed and target versions before confirming. Stop on an unexpected target or operation. Keep the PC backup. Uninstalling first is unnecessary.

## Preparing the connection

**Enable SSH on the vehicle’s head unit separately before using iDrive Installer.** Its SSH 接続 button connects to an existing SSH service. It cannot enable SSH or change the head unit’s SSH settings. Use only a vehicle you own or have permission to manage. You need authorized credentials and write access to the destination folder.

### Choose one connection between the PC and the vehicle

| Connection | Equipment | What to check |
| --- | --- | --- |
| Wired (recommended) | An **ENET cable** from the vehicle’s OBD-II port to the PC’s RJ45 Ethernet port | If the PC has no Ethernet port, use a Windows-compatible USB-to-Ethernet adapter. |
| Wireless | A **Wi-Fi ENET adapter** for the OBD-II port and a Wi-Fi capable PC | A “Wi-Fi OBD” label alone does not establish compatibility. Ask the vendor whether the adapter supports ENET and allows a Windows PC to reach the head unit. |

One example is the [MHD Universal WiFi Adapter](https://mhdtuning.com/pages/mhd-wireless-adapter). MHD lists ENET support for the Supra MK5. We have not tested this adapter with Supra Live on a Windows PC.

### If SSH is disabled on the head unit

The following third-party tools are options to evaluate. If SSH is already enabled, no extra tool is needed. Check the provider’s supported head units, firmware, connection methods and terms of use.

- [Bavarian SSH Client](https://ssh.bavarian-aa.uk/) — The provider describes a wired ENET connection and temporary SSH access that ends when the head unit reboots.
- [NBT Manager Installer](https://github.com/NBTFoundry/installer) — This separate product for NBT Evo supports wired and Wi-Fi ENET. Its documentation describes an SSH activation option that requires user consent. Supra Live runs independently of NBT Manager.

Neither tool is bundled. Their use with Supra Live has not been verified in a vehicle. Stop if you cannot confirm authorized SSH access or a recovery method.

**For USB updates from an existing installation**, the connection hardware and SSH setup above are unnecessary.

## 1. Choose the files

**For a first installation, download both ZIPs from [v0.8.5](https://github.com/jza80aaa/supra-live/releases/tag/v0.8.5).** Extract only `SupraLive-Installer-v0.4.11-Windows-x64.zip`. Start the installer and select `Supra-Live-v0.8.5-QNX.zip` while it is still zipped.

| Purpose | Files |
| --- | --- |
| First installation | `SupraLive-Installer-v0.4.11-Windows-x64.zip` and `Supra-Live-v0.8.5-QNX.zip` |
| USB update | `SupraLive-v0.8.5.update` |
| Verification | `SHA256SUMS` from the same release covers the installer and app files. |

Verify the origin and SHA-256 of each file you use. Run the applicable command in the download directory and stop if the result differs.

~~~powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\SupraLive-Installer-v0.4.11-Windows-x64.zip
Get-FileHash -Algorithm SHA256 -LiteralPath .\Supra-Live-v0.8.5-QNX.zip
Get-FileHash -Algorithm SHA256 -LiteralPath .\SupraLive-v0.8.5.update
~~~

This installer supports Supra Live (#243) and DID Check (#244). Select only the Supra Live QNX ZIP for this update. The DID Check app is distributed separately.

## 2. First installation

Windows x64 and .NET Framework 4.8 are required. The EXE is not signed with Windows Authenticode. The signature check in the installer applies to the QNX app. Stop if the download origin or checksum cannot be confirmed.

![Installer v0.4.11 with no app selected](../images/installer.png)

1. **Check prerequisites.** While parked, return to the factory home screen and confirm stable power and connectivity. If the head unit has restarted, check that SSH is still available.
2. **Extract only the standalone installer.** Use Extract All, then run `SupraLive-Installer.exe`. Keep the DLLs and licenses folder alongside the EXE. Leave the QNX application ZIP intact.
3. **Select the app.** Choose アプリを選ぶ or drag the QNX ZIP into the installer. Check for “Supra Live v0.8.5-r13 署名確認済”, `ID6FullSupraLive`, and registration number `#243`. PC だけで動作確認 lets you check locally before connecting.
4. **Verify the connection.** Enter your own connection details and choose 接続して導入・更新. Compare the host key against a trusted record. Stop if you cannot verify it or any signature, target, permission, compatibility, or storage check fails.
5. **Review changes.** For a first installation, expect 新規インストール and four additions. Stop if an upgrade or an unexpected change appears. Read the experimental installation warning and proceed only if recovery is possible. The installer creates and reads back an app-level backup on the PC before writing. It is not a full head unit image.
6. **Verify completion.** Look for 車載ファイルの最終照合完了 and 新規インストール 完了. Keep the backup. The installer does not reboot automatically. Follow the approved procedure for your unit to return to the factory interface and check for Supra Live under vehicle information. If it is absent, retain the log and avoid repeated installations.

## 3. USB update for an existing installation

1. Put only the intended `.update` at the root of the USB drive. Open SETTINGS → USB から更新 in Supra Live.
2. Select the file and press PUSH. After verification, check the current and target versions. The internal build of v0.8.5 is R13. Normal updates reject older and identical builds.
3. Press PUSH again within 30 seconds to confirm, or turn the dial to cancel while awaiting confirmation. Keep power connected and leave the drive inserted while writing.
4. While parked, check the version, reception, audio, and return to the factory interface. If the app is accessible and a valid previous backup exists, use SETTINGS → 前のバージョンに戻す. Returning to the state before the first PC installation requires the PC backup.

## 4. First launch

Open Supra Live under Vehicle Information. Turn to select, press to confirm. Press on DRIVE to open the menu. Select EXIT to quit. Touch is unsupported. BACK, OPTION and tilt may activate the factory interface.

Select a layout in DRIVE and check reception in LIVE DATA. A missing value is not zero. USB reports can include connection details. Inspect them before sharing. Readings and alerts are informational. Follow the vehicle’s own warnings.
