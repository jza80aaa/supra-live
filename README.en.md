# Supra Live

[日本語](README.md) · **English**

Supra Live is an independently developed app that displays vehicle data on the GR Supra’s center screen. You can give engine speed its own large gauge or compare boost pressure and engine speed on the same timeline. This is not an official vehicle manufacturer product.

**The first planned public release is v0.8.4.** The standard edition is in development for QNX ARM. The project overview and PC test results are available now. The app and installer are not yet available for public download.

## What v0.8.4 does

| Screen | Features |
| --- | --- |
| DRIVE | Switch between a center gauge, synchronized graphs for three readings, and two large gauges. Save the readings for each layout. |
| SYSTEM | Explore nine groups of vehicle data, including the engine, cooling, intake and boost, and chassis. Set caution and warning thresholds for individual readings. |
| LIVE DATA | Check incoming data and save a diagnostic report to a USB drive. |
| SETTINGS | Configure spoken English menu prompts and 3D introductions for detail screens. Apply signed USB updates or restore the previous version if a backup is available. |

MOST diagnostics read the values needed for the display from vehicle control units. These requests do not change ECU settings or clear fault codes.

## What is public?

| Status | Contents |
| --- | --- |
| Available now | Project overview, development history, and PC test results in Japanese and English |
| Planned for the first release | The `SupraLive-v0.8.4.update` USB package, source files required by the applicable licenses, copyright and license notices, instructions for obtaining the files, and SHA-256 checksums |
| Kept private | Original implementation details outside source disclosure requirements, internal development history, private signing keys, credentials, personal settings, and vehicle logs |

**A feature can be included in the app without all of its source code being published.** For example, the app will include the gauges. We plan to keep our original rendering code private except where a license requires disclosure. The source file list will be finalized before distribution.

## Testing status

PC tests covered rendering, controls, simulated vehicle data, USB updates, and restoration. **v0.8.4 has not yet been tested in a vehicle.** The standard edition previews HUD and instrument cluster layouts on the center screen. It does not send custom graphics to the factory HUD or instrument cluster.

[First release features, distribution plans, and test results](CHANGELOG.en.md)
