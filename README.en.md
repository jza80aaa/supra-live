# Supra Live v0.8.6

[日本語](README.md) · **English** · [First installation](docs/guide.en.md) · [Navigation map](docs/navigation.en.md) · [Release history](CHANGELOG.en.md)

> Supra Live is an unofficial fan app offered free of charge in Japan. It is not a Toyota Motor Corporation product and is not endorsed, approved or sponsored by Toyota Motor Corporation.

Supra Live displays live vehicle data on the Toyota Supra center screen. This release adds a fourth layout, CHRONO, and keeps your preferred readings, warning settings, language and units between sessions.

![DRIVE D · CHRONO](images/chrono.png)

## Smooth gauges at standard diagnostic rates

The needles move smoothly between readings without requiring high-speed diagnostics. The graph connects consecutive valid samples and leaves gaps where data is missing. Interpolation affects only the animation. Numeric readouts, alerts, peaks and USB logs use the underlying readings.

The renderer reuses dial markings and backgrounds, copies changed areas in DRIVE, and reduces the work needed to draw CHRONO gears and pistons.

## Expanded 3D views in SYSTEM

After the 3D introduction for each system, animated diagrams illustrate how the inline-six pistons move and how coolant circulates. Vehicle signals drive these illustrations. They do not show measured piston positions or flow rates.

## Getting started

- **Existing v0.8.5 installation** — Put `SupraLive-v0.8.6.update` at the root of a USB drive. Select SETTINGS → USB update in Supra Live. Use the PC method if the app menu is inaccessible.
- **First installation** — From [v0.8.6](https://github.com/jza80aaa/supra-live/releases/tag/v0.8.6), extract `SupraLive-Installer-v0.4.14-Windows-x64.zip` and select `Supra-Live-v0.8.6-QNX.zip` unopened. The Windows installer also supports DID Check, distributed separately. Windows EXE signing is not provided. Head unit SSH must already be enabled. Read the [installation guide](docs/guide.en.md) before connecting.
- **Supra Live missing from Vehicle Information?** If installation succeeded but the app is still missing after iDrive restarts, [check the three settings under 3000 HMI](docs/guide.en.md#hmi-app-settings).
- **First launch** — Open Vehicle Information → Supra Live. Select Japanese, English or German before the intro. Voice prompts remain in English. Diagnostic reads start automatically. Stop them from LIVE DATA if needed.

![Language selection](images/language.png)

## Using the dial

Turn to select and press to confirm. Press on DRIVE to open its menu. Select a layout to return directly to the gauges. Use Back within submenus, then EXIT on the top bar to quit. Touch targets are available in the app, but the head unit may not deliver taps. Tilt, BACK and OPTION may also trigger the factory interface.

![Four DRIVE layouts](images/layouts.png)

| Screen | Functions |
| --- | --- |
| DRIVE | Center, graphs, twin gauges and CHRONO. Change readings on A–C. Set alerts and reset peaks. |
| SYSTEM | Explore nine systems, animations and lists of readings. |
| SETTINGS | Voice, intro, language, units, USB update and previous version. |
| LIVE DATA | Start or stop diagnostics, select a connection, switch data sets, export logs, preview HUD / METER and check input. |

![Inline-six diagram](images/engine.png)

## Visual and spoken warnings

Open DRIVE MENU → Warning settings. Set yellow and red thresholds for boost, lambda, fuel rail pressure and oil, coolant and intake temperatures. All six are off by default. Muting spoken alerts leaves the visual warnings active. [Screen map and examples](docs/navigation.en.md)

![Simulated warning](images/critical.png)

[Watch the silent PC-rendered intro](images/startup.mp4). All illustrations use synthetic data. R10 is the internal build number. The standard edition previews HUD graphics on the center screen only.

> QNX ARM, 1280×480. In-car operation and recovery remain unverified for this release. Operate only while parked and follow the vehicle’s own warnings.

## Release files and source availability

Choose the appropriate attachment for v0.8.6 on [GitHub Releases](https://github.com/jza80aaa/supra-live/releases).

| Category | Contents |
| --- | --- |
| App | PC package `Supra-Live-v0.8.6-QNX.zip` and USB update `SupraLive-v0.8.6.update` |
| Windows x64 | `SupraLive-Installer-v0.4.14-Windows-x64.zip` · Installer source `SupraLive-Installer-v0.4.14-source.zip` |
| Public source | [MOST and QNX startup sources](src/README.md) and `SupraLive-v0.8.6-source.zip` with modified files and the MPL text |
| Documentation | [Notices](THIRD-PARTY-NOTICES.md), `THIRD-PARTY-NOTICES.txt`, `SHA256SUMS`, and bilingual instructions |
| Private | Original rendering and audio code outside disclosure requirements, internal development history, private keys, credentials, personal settings, and vehicle logs |

The application includes the custom displays and audio. The source package covers selected components and cannot build the entire application. [Features and test results](CHANGELOG.en.md)
