# Supra Live v0.8.7 | First installation and USB updates

[日本語](guide.md) · **English** · [Overview](../README.en.md) · [Installation reports and FAQ](faq.en.md)

> Supra Live is an unofficial fan app offered free of charge in Japan. It is not a Toyota Motor Corporation product and is not endorsed, approved or sponsored by Toyota Motor Corporation.

**Use a Windows PC for the first installation.** The `.update` file requires an existing installation with USB update support. Do not use the factory system updater.

> This build targets a QNX ARM development environment at 1280×480. The installer treats NBTevo_T22181I as experimental. The factory interface may fail to start. See the [in-car installation results](faq.en.md#vehicles). Compatibility with other vehicles and recovery from a failure are not guaranteed. Work only while parked. Stop unless stable power and a known PC recovery method are available. [Disclaimer](../LICENSES/DISCLAIMER.md)

Before installing, check [removal and recovery limits](faq.en.md#recovery) and [what to ask your dealer before service](faq.en.md#dealer).

## Preparing the connection

**Enable SSH on the vehicle’s head unit separately before using iDrive Installer.** Install connects to an existing SSH service. It cannot enable SSH or change the head unit’s SSH settings. Use only a vehicle you own or have permission to manage. You need authorized credentials and write access to the destination folder.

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

R7 has been tested in PC simulations. In-car operation and recovery with R7 remain unverified. Installer screenshots show an earlier package. Verify v0.8.7-r7 before proceeding.

## 1. Choose the update method

Download the files from [v0.8.7](https://github.com/jza80aaa/supra-live/releases/tag/v0.8.7). Use **one** method.

| Situation | Files |
| --- | --- |
| First installation or inaccessible menu | `SupraLive-Installer-v0.4.14-Windows-x64.zip` and `Supra-Live-v0.8.7-QNX-r7.zip` |
| Updating from v0.8.6 in Supra Live | `SupraLive-v0.8.7-r7.update` |

Compare each download with SHA256SUMS using PowerShell. Stop on a mismatch. Source archives are for developers.

~~~powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\Supra-Live-v0.8.7-QNX-r7.zip
~~~

## 2. Windows installation

Windows x64 and .NET Framework 4.8 are required. The EXE is unsigned. The signature shown in the installer applies to the QNX package.

![Installer with connection details omitted](../images/installer-en.png)

1. Park, return to the factory interface and close both apps. Ensure you have stable power, authorized SSH and a recovery plan. Extract only the Windows ZIP. Keep both DLLs and the licenses directory with SupraLive-Installer.exe.
2. Choose the language at the top right. Choose the unopened vehicle ZIP. Confirm **Supra Live v0.8.7-r7**, signature verification and **#243**. This installer also recognizes DID Check (#244), distributed separately.
3. Check the preset address and username for your unit and enter the password. Saving connection details is optional and tied to the Windows user. The screenshot omits connection fields. Check the host key against a trusted record.
4. Select **Install** for both a first installation and an update. Review the proposed action and target. Cancel if they differ from what you expect. Wait for verification to finish and keep the automatic app backup. The uninstall button removes the selected app.
5. Version 0.4.14 has **no manual restore button**. An app backup is not a full system image. Check Vehicle Information for Supra Live. If it is missing after iDrive restarts, check the three settings below before reinstalling.

<a id="hmi-app-settings"></a>

### If Supra Live is missing from Vehicle Information

On a stock 2022 GR Supra 3.0 (GCC specification), the installation completed successfully, but the app did not appear in iDrive. The cause was traced to the head unit’s app settings.

Check **HU_NBT2 (NBT Evo) → 3000 HMI** in BimmerCode (Expert Mode) or E-Sys. The following three settings should all be `aktiv`.

| Setting | Required value |
| --- | --- |
| `REMOTE_HMI` | `aktiv` |
| `A4A` | `aktiv` |
| `A4A_REMOTE_APPS` | `aktiv` |

If all three are already `aktiv`, leave them unchanged. Before making any changes, back up the original coding. After any changes, restart iDrive and check **Vehicle Information → Supra Live** again.

## 3. USB update from v0.8.6

1. Put only the intended .update file at the USB root. In Supra Live, open SETTINGS and select Update via USB.
2. Choose v0.8.7 and press PUSH. After verification confirm R7, then press again within 30 seconds. Turn the dial to cancel before writing. Leave power and USB connected until completion.
3. The same build and earlier app versions are rejected by the normal updater. If a valid backup exists and the app is accessible, select SETTINGS → Restore previous version in v0.8.7.

## 4. First launch

Open Vehicle Information → Supra Live. Choose the interface language and check LIVE DATA. Diagnostic reads start in AUTO on every launch. Select SETTINGS → LIVE DATA → Stop diagnostics to stop them for this session. Only AUTO can change routes. Check the values, audio and EXIT while parked. USB logs may contain connection information.
