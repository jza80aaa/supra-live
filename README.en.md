# Supra Live v0.8.5

[日本語](README.md) · **English** · [First installation](docs/guide.en.md) · [Navigation map](docs/navigation.en.md) · [Release history](CHANGELOG.en.md)

> Supra Live is an unofficial fan app offered free of charge in Japan. It is not a Toyota Motor Corporation product and is not endorsed, approved or sponsored by Toyota Motor Corporation.

Supra Live displays engine speed, boost, oil temperature, and other vehicle data on the Toyota Supra’s center screen. In v0.8.5, turn the factory dial and press PUSH to navigate, confirm, go back and exit.

![SUPRA / LIVE · Startup](images/startup.png)

[Watch the startup sequence](images/startup.mp4) · 3.2 seconds, PC render, silent. The wordmark and “UNOFFICIAL FAN APP” use original lettering.

![Twin gauges](images/twin.png)

*All screens use simulated PC data. Connection status and readings do not represent a real vehicle. R13 in the upper left is the internal build number.*

## Using the dial

Open Supra Live under Vehicle Information. Turn to select an item and press the dial (PUSH) to confirm. Press on the DRIVE gauges to open DRIVE MENU. Turn left from the first item of a main list to reach the top bar. In a submenu, select 戻る (Back) and press PUSH. To quit, select EXIT and press PUSH.

Touch is unsupported. Tilt, BACK and OPTION can still activate the factory interface. If the installed version cannot reach USB update, use the Windows installer and the QNX ZIP.

## Installation

> **Before the first installation, enable SSH separately on the head unit.** iDrive Installer connects to an existing SSH service. Use a wired OBD-II to Ethernet (ENET) cable or a Wi-Fi ENET adapter that supports Windows PC access. Installation and recovery have not been verified in a vehicle.

**For a first installation, download both ZIPs from [v0.8.5](https://github.com/jza80aaa/supra-live/releases/tag/v0.8.5).** Extract only `SupraLive-Installer-v0.4.11-Windows-x64.zip`. Start the installer and select `Supra-Live-v0.8.5-QNX.zip` while it is still zipped.

See the [connection options, third-party SSH tools and installation steps](docs/guide.en.md). Existing installations with USB update support can update from SETTINGS in Supra Live. Do not use the factory updater.

> Check the target, power supply and backup. Operate only while parked and prioritize the vehicle’s own warnings.

## Four screens

| Screen | Main functions |
| --- | --- |
| DRIVE | Center gauge, synchronized graphs, twin gauges, reading selection, and warnings |
| SYSTEM | Nine system views, including engine, cooling, turbocharging, and chassis, with adjustable menu order |
| SETTINGS | English prompts, startup audio preview, 3D introductions, USB updates, and recovery |
| LIVE DATA | Start and stop diagnostics, connection settings, reception status, DID list, USB logs, and input checks |

![Center gauge](images/center.png)

MOST diagnostic requests read values for display. They do not change ECU settings or clear fault codes. HUD / METER previews layouts on the center screen in this edition.

## Warnings

Use **DRIVE → DRIVE MENU → 警告設定** to set yellow and red thresholds for boost, lambda, fuel rail pressure, oil temperature, coolant temperature, and intake air temperature. All six start disabled. Checks run during normal DRIVE display. Muting spoken alerts leaves the visual warning active.

![Critical boost alert example](images/critical.png)

[See warning setup, screen navigation, and cooling circuit examples](docs/navigation.en.md)

## Release files and source availability

Choose the appropriate attachment for v0.8.5 on [GitHub Releases](https://github.com/jza80aaa/supra-live/releases).

| Category | Contents |
| --- | --- |
| App | PC package `Supra-Live-v0.8.5-QNX.zip` and USB update `SupraLive-v0.8.5.update` |
| Windows x64 | `SupraLive-Installer-v0.4.11-Windows-x64.zip` · Installer source `SupraLive-Installer-v0.4.11-source.zip` |
| Public source | [MOST and QNX startup sources](src/README.md) and `SupraLive-v0.8.5-source.zip` with modified files and the MPL text |
| Documentation | [Notices](THIRD-PARTY-NOTICES.md), `THIRD-PARTY-NOTICES.txt`, `SHA256SUMS`, and bilingual instructions |
| Private | Original rendering and audio code outside disclosure requirements, internal development history, private keys, credentials, personal settings, and vehicle logs |

The application includes the custom displays and audio. The source package covers selected components and cannot build the entire application. [Features and test results](CHANGELOG.en.md)
