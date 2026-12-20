# Development history

[日本語](CHANGELOG.md) · **English** · [Project overview](README.en.md)

## v0.8.4 (first public release in preparation)

This version will serve as the baseline for future releases. The features and test results below cover the standard edition for QNX ARM.

### Features in the first version

#### Reading vehicle data

- The app displays data received from the head unit and diagnostic values requested from vehicle control units over MOST. The MOST connection uses a DSI client derived from NBTFoundry Manager.
- Diagnostic requests are read-only. The app requests up to five values at a time from one control unit and reassembles responses that arrive in multiple parts. If a response exceeds the size limit, the app discards it to avoid displaying incomplete data.
- LIVE DATA shows reception status. The app writes a diagnostic report to a USB drive only when you choose to save it. Check the report before sharing it because it can contain connection details.

#### Displays, controls, and audio

- DRIVE offers a center gauge for one prominent reading, synchronized graphs for comparing three trends, and two large gauges for tracking two needles.
- SYSTEM covers nine areas — engine, valves and cams, cooling, intake and boost, lubrication and oil, fuel and combustion, electrical and vehicle data, chassis and tires, and rear differential.
- Use the touchscreen or the vehicle controller. You can set caution and warning thresholds, choose whether high or low readings trigger an alert, and turn spoken alerts on or off. Missing readings are excluded from alert checks.
- The app can announce screen names in English, preview the startup audio, and play a 3D introduction when you open a system detail screen.

#### USB updates and recovery

- The updater checks the signature, contents, and version before installation. Normal updates reject corrupted files, the currently installed build, and older versions.
- If the previous version’s backup is available, you can restore it from SETTINGS.

### Public and private materials

**The project overview, development history, and test results are currently public in Japanese and English.** We plan to provide the following files with the first release under the `v0.8.4` tag.

| Planned file | Contents |
| --- | --- |
| `SupraLive-v0.8.4.update` | Signed app update for systems that already support USB updates |
| `SupraLive-v0.8.4-source.zip` | Source required by the MPL-2.0 and other applicable licenses, including complete modified files covered by those licenses as used in the release |
| `THIRD-PARTY-NOTICES.txt` and release notes | Third-party copyright and license notices and instructions for obtaining the corresponding source |
| `SHA256SUMS` | Checksums for verifying downloaded files |

The file-by-file review includes the DSI client used for MOST connections and the code that sends diagnostic requests and receives responses. The final source list is still under review.

We plan to keep original rendering, display settings, and audio code private except where licenses require disclosure. Release packages will exclude the private development repository’s history, private signing keys, credentials, personal settings, and vehicle logs.

### PC test results

| Test | Result |
| --- | --- |
| Diagnostic data | Processed 266 simulated responses, tested a batch of five readings, and resumed reading after a disconnect and re-registration. |
| Communication changes | Of 16 simulated requests, 15 produced the same results as before. The remaining case correctly discarded an oversized response. |
| Display and controls | All 34 screens matched the previous implementation after normalizing version labels. Tests covered 50,000 simulated input and focus transitions. |
| Asset decoding | Two decoding methods produced matching panels, text, 34 screens, and two auxiliary previews. The standard edition retains the existing method. |
| USB updates | Updated between development builds, restored the previous build, and updated again. Corrupted files and the currently installed build were rejected. |

The count of 266 refers to simulated responses. The number of readings available in a vehicle, their update intervals and accuracy, return to the factory interface, behavior after restart, and on-device update and recovery remain unverified.
