# Supra Live v0.8.7 installation reports and FAQ

[日本語](faq.md) · **English** · [Overview](../README.en.md) · [Installation guide](guide.en.md) · [Screen navigation](navigation.en.md)

[Vehicle tests](#vehicles) · [Before installing](#install) · [Removal and recovery](#recovery) · [Dealer updates](#dealer) · [Known issues](#issues) · [R7 test coverage](#r7)

<a id="vehicles"></a>

## Which cars have run Supra Live? What was tested?

Owners in **Japan, the United States, Australia, Italy, Saudi Arabia, the United Arab Emirates (Dubai) and Malaysia** have reported successful installations. These seven countries describe where reports came from. The model year, vehicle specification, app build and features used are not known for every car.

| Vehicle and version | What was observed |
| --- | --- |
| v0.8.7 R7 | PC simulations. In-car operation and recovery with R7 remain unverified. |
| Japanese-market GR Supra 3.0 development car (B58, six-speed manual) · v0.8.6 R10 with Windows installer v0.4.14 | Installation completed and Supra Live appeared in the factory Vehicle Information menu after iDrive restarted. |
| Another Japanese-market car, exact build unconfirmed | The menu entry appeared after the first installation without NBT App Manager installed. |
| In-car development tests of v0.8.5 | R5 and R6 displayed live readings including engine speed and fuel rail pressure. Turning the dial and pressing it to confirm worked in R12. The release build, R13, was also tested in the car. |
| Car outside Japan · v0.8.6 R10 with Windows installer v0.4.14 | On the same `NBTevo_T22181I` firmware, all four files transferred and passed verification, yet the menu entry was missing after restart. [Settings to check](guide.en.md#hmi-app-settings) |

The development car has NBT Evo (iDrive 6), `NBTevo_T22181I`, QNX 6.5 ARM and a 1280×480 display. The installer still treats this firmware as experimental. Available readings, accuracy and update rates can vary. Compatibility varies by vehicle. Recovery from a head unit failure remains unverified in a car.

### Which images or videos show a real car?

In-car recordings of startup and the gauges show an earlier development build. The app screenshots in the README and navigation guide were rendered on a PC. Some lubrication and rear differential readings reproduce previously recorded responses. The [intro clip](../images/startup.mp4) shows the animation alone. It cannot tell you how long the car takes to launch the app or how fast readings arrive. Installer screenshots show the Windows interface.

<a id="install"></a>

## Before installing

### Will it work outside Japan? Which languages can I use?

There are successful installations outside Japan. Check your head unit, firmware, display resolution, connection and recovery options against the [installation guide](guide.en.md). Region and language alone cannot establish compatibility. The 12 interface languages in v0.8.7 are Japanese, English, German, Italian, French, Spanish, Traditional and Simplified Chinese, Korean, Arabic, Polish and Thai. Voice prompts remain in English. Windows installer v0.4.14 offers **Japanese, English and German**. Change units in SETTINGS.

### Do I need NBT App Manager? Can I use a Mac?

Launch Supra Live directly from Vehicle Information. You do not need NBT App Manager. The standard first installation uses Windows x64 and requires SSH to be enabled on the head unit beforehand. The separate [Mac beta](https://github.com/jza80aaa/supra-live/releases/tag/mac-v0.1.0-beta.1) is unsigned and unnotarized. Installation from a physical Mac to a car remains untested.

### Why is the app missing from Vehicle Information after a successful install?

The installer verifies the files on the head unit. Check the factory menu after iDrive restarts to confirm that the entry actually appears. On one 2022 GCC-spec GR Supra 3.0, head unit settings caused the missing entry. If [all three 3000 HMI settings](guide.en.md#hmi-app-settings) already read `aktiv`, leave them alone. Back up the original coding before any changes. Avoid repeated installs or coding changes while the cause is unclear.

<a id="recovery"></a>

## Should I uninstall, roll back or seek help?

| Goal or symptom | Action | What to expect |
| --- | --- | --- |
| Remove Supra Live | Windows installer → Uninstall | Removal includes the selected app, settings in its folder and its on-device USB update directory. Separate coding and SSH changes remain. |
| Go back to the version before a USB update | SETTINGS → Restore previous version | Requires a working app and a valid on-device backup. Check this **before** uninstalling. |
| The factory interface will not start | Stop and seek qualified assistance | An app backup cannot restore the entire head unit. |

### How do I uninstall with Windows?

1. Park, ensure stable power and verify SSH access and your recovery plan. Close Supra Live and DID Check and return to the factory interface.
2. Follow the [Windows setup steps](guide.en.md) to open installer v0.4.14. Select **Choose app** and pick `Supra-Live-v0.8.7-QNX-r7.zip` without extracting it. Check the signature and verify **Supra Live #243**. DID Check is #244.
3. Select **Uninstall** and review the items listed for removal. Cancel if anything is unexpected. Maintain power until completion and retain the pre-change backup on the PC.

### Does the automatic backup guarantee recovery?

No. Windows installer v0.4.14 saves app-level backups under `%LOCALAPPDATA%\Supra Live\Backups` by default. It has no manual restore button. If Supra Live will not open but the factory interface and SSH still work, you can use the PC to check the target and remove the app. Stop if you cannot verify the target or recovery method. [Head unit risks and disclaimer](../LICENSES/DISCLAIMER.md)

<a id="dealer"></a>

## Should I uninstall before a dealer update or recall?

Ask the dealer what the work involves. We have not verified whether the app, SSH access or coding will survive a dealer update or whether reinstallation will work. Uninstalling alone cannot guarantee a complete return to stock or any particular warranty outcome.

- **Before service**, record the head unit software version and keep your original settings and backups. Tell the dealer about the unofficial app and any SSH or coding changes. Ask whether the head unit will be updated and what needs to be removed or restored first.
- **For recalls**, follow your local dealer’s instructions without delaying service to preserve the app. US owners can [check Toyota’s recall information](https://www.toyota.com/recall/).
- **After service**, check the factory interface and firmware version. Confirm compatibility before reapplying an older app or coding backup.

<a id="issues"></a>

## Known issues and tips

- **A tap makes a sound but nothing happens.** Some head units do not deliver taps to the app. Turn the dial and press to confirm. Tilt, BACK and OPTION can also trigger the factory interface. Use the app’s Back and EXIT controls.
- **Too many readings?** While parked, try DRIVE → PUSH → Change layout → C for two large gauges. Choose individual readings in A–C. RPM is engine speed, BOOST is boost pressure, FUEL RAIL is high-side fuel pressure and λ (lambda) is the actual air–fuel ratio divided by the stoichiometric ratio.
- **Readings are blank or stop updating.** Availability and timing vary by vehicle and connection. Treat missing data as unknown. Check the connection and whether reads have been stopped in SETTINGS → LIVE DATA. DID means data identifier. **Stop diagnostics** pauses diagnostic reads for the current session.
- **HUD / METER** is a center-screen preview in the standard edition. DRIVE alerts default to off. TRACK alerts default to on. Follow the vehicle’s own warnings and operate the app only while parked.

<a id="r7"></a>

## v0.8.7 R7 test coverage and limitations

R7 has been tested in PC simulations. In-car operation and recovery with R7 remain unverified.

The public v0.8.6 USB updater rejected an altered file and accepted the signed update. After two confirmations, all four installed files matched the R7 package in the simulation. Windows installer v0.4.14 also verified the R7 signature.

If AUTO does not switch to PIT, select fixed PIT in TRACK MENU while parked. Tire readings are the last values received. Manual gear detection and transmission temperature conversion still need in-car validation. Warning thresholds are illustrative.
