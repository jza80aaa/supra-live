# Development history

[日本語](CHANGELOG.md) · **English** · [Project overview](README.en.md) · [In-car results](docs/faq.en.md#vehicles) · [R7 test coverage](docs/faq.en.md#r7)

## v0.8.7 R7 · TRACK / PIT

- **TRACK** — TRACK 1 emphasizes oil, coolant and differential temperatures plus oil pressure. TRACK 2 features an RPM bar. Press the dial in TRACK to select layouts, modes, warnings and measurement details.
- **PIT** — In AUTO, continuous valid zero-speed readings switch the display to PIT after 15 seconds by default, adjustable from 1 to 60 seconds. See elapsed time, peaks and available tire pressures and temperatures. The display returns to RACE when the car moves.
- **Warnings** — DRIVE alerts default to off and TRACK alerts default to on. Saved settings carry over. TRACK thresholds are illustrative. Oil pressure is absolute. Always follow the vehicle’s own warnings.
- **Connections** — LIVE DATA has moved to **SETTINGS → LIVE DATA**. Each session starts in AUTO. Initial MOST reads and HSFZ connection setup run in parallel. Manual route and IP choices last for one session. DoIP has been removed. Hz counts valid diagnostic responses in the last second.
- **DRIVE and SYSTEM** — Revised CHRONO gear display, transmission temperature readings and polling by screen. Lubrication shows the raw oil level sensor reading. The rear differential view adds two supply voltages.
- **Languages** — Japanese, English, German, Italian, French, Spanish, Traditional and Simplified Chinese, Korean, Arabic, Polish and Thai. Voice prompts remain in English.


R7 has been tested in PC simulations. In-car operation and recovery with R7 remain unverified. [GitHub Releases](https://github.com/jza80aaa/supra-live/releases/tag/v0.8.7)

## v0.8.6 · Smoother rendering, expanded 3D views, CHRONO and languages

- Smooth needle motion using elapsed time at standard diagnostic rates. Connect consecutive 100 ms graph samples and preserve gaps in missing data.
- Reuse DRIVE backgrounds and dial markings, reduce buffer copies and streamline the rendering of CHRONO gears and pistons.
- Expand SYSTEM’s 3D views with signal-driven illustrations of inline-six piston motion and coolant flow.
- Choose Japanese, English or German on first launch. Save settings, units, favorite readings and warning thresholds.
- Add DRIVE D (CHRONO) and peak reset. Confirm a layout to return directly to the gauges.
- Start diagnosis automatically on the saved route. Only AUTO can fall back to MOST. LIVE DATA now has six controls. The separate DID and CDS lists have been removed.
- Extend touch targets. Physical touch delivery is unverified. The experimental steering wheel roller switch defaults to off and requires a stationary test.
- The common Windows installer v0.4.14 supports three languages, optional encrypted connection settings and automatic backups. It has no manual restore button.
- [Installation](docs/guide.en.md) · [Navigation](docs/navigation.en.md) · [Source scope](src/README.md)

## v0.8.5 · Dial navigation

- Select and confirm with the factory dial through MOST. Open DRIVE MENU with PUSH and reach USB update or EXIT without needing BACK or OPTION.
- The app retains the factory Vehicle Information entry. No separate launcher is required. The test builds' bottom shortcut strip and input counters are absent.
- Touch is unsupported. Tilt, BACK and OPTION can still trigger the factory interface.
- The [corresponding source](src/README.md) includes the controller mapping and key definitions. Original display and audio code remains private.
- PC simulations covered navigation and USB lists with 0–32 files. In-car testing uses build R13. Compatibility with other setups and in-car recovery remain unverified.

## v0.8.4 (initial release)

Supra Live is an unofficial fan app offered free of charge in Japan. It is not a Toyota Motor Corporation product and is not endorsed, approved or sponsored by Toyota Motor Corporation.

The custom SUPRA / LIVE wordmark appears in the header and at startup. The startup screen identifies the project as an “UNOFFICIAL FAN APP”.

This version serves as the baseline for future releases. The features and test results below cover the standard edition for QNX ARM.

### Features in the first version

#### Reading vehicle data

- The app displays data received from the head unit and diagnostic values requested from vehicle control units over MOST. The MOST connection uses a DSI client derived from NBTFoundry Manager.
- Diagnostic requests are read-only. The app requests up to five values at a time from one control unit and reassembles responses that arrive in multiple parts. If a response exceeds the size limit, the app discards it to avoid displaying incomplete data.
- LIVE DATA shows reception status. The app writes a diagnostic report to a USB drive only when you choose to save it. Check the report before sharing it because it can contain connection details.

#### Displays, controls, and audio

- DRIVE offers a center gauge for one prominent reading, synchronized graphs for comparing three trends, and two large gauges for tracking two needles.
- SYSTEM covers nine areas — engine, valves and cams, cooling, intake and boost, lubrication and oil, fuel and combustion, electrical and vehicle data, chassis and tires, and rear differential.
- Use the touchscreen or vehicle controller. Enable any of six readings from DRIVE MENU → 警告設定. You can set caution and warning thresholds, choose whether high or low readings trigger an alert, and turn spoken alerts on or off. Missing readings are excluded from alert checks.
- The app can announce screen names in English, preview the startup audio, and play a 3D introduction when you open a system detail screen.

#### USB updates and recovery

- The updater checks the signature, contents, and version before installation. Normal updates reject corrupted files, the currently installed build, and older versions.
- If the previous version’s backup is available, you can restore it from SETTINGS.

### Installation and included files

**iDrive Installer v0.4.8 (Windows x64)** is a separate download in this release. It starts with no package selected. Use the signed QNX ZIP for v0.8.4. The PC mock verified installation, upgrade from the previous build and restoration.

[First installation and USB updates](docs/guide.en.md) · [Screen navigation and warning setup](docs/navigation.en.md)

For the first installation, select `Supra-Live-v0.8.4-QNX.zip` in the separate Windows installer. Use `SupraLive-v0.8.4.update` for systems that already support USB updates. The internal build is R11.

The installer source is in `SupraLive-Installer-v0.4.8-source.zip`. The [MOST and QNX startup sources](src/README.md) are included in `SupraLive-v0.8.4-source.zip`. See `THIRD-PARTY-NOTICES.txt` for notices and `SHA256SUMS` for checksums. The [overview](README.en.md) describes what remains private.

### PC test results

| Test | Result |
| --- | --- |
| Diagnostic data | Processed 266 simulated responses, tested a batch of five readings, and resumed reading after a disconnect and re-registration. |
| Communication changes | Of 16 simulated requests, 15 produced the same results as before. The remaining case correctly discarded an oversized response. |
| Display and controls | Compared 34 screens. All pixels outside the version and logo areas matched the previous build. Tests covered 50,000 simulated input and focus transitions. |
| Asset decoding | Two decoding methods produced matching panels, text, 34 screens, and two auxiliary previews. The standard edition retains the existing method. |
| USB updates | Updated between development builds, restored the previous build, and updated again. Corrupted files and the currently installed build were rejected. |

The count of 266 refers to simulated responses. The number of readings available in a vehicle, their update intervals and accuracy, return to the factory interface, behavior after restart, and on-device update and recovery remain unverified.
