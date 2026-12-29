# Screen navigation and warnings

[日本語](navigation.md) · **English** · [Overview](../README.en.md) · [Installation and USB updates](guide.en.md)

The app screenshots on this page are PC simulations. [In-car results](faq.en.md#vehicles) · [Control issues and abbreviations](faq.en.md#issues)

[Open full-size diagram](navigation.en.svg)

![Seven routes including TRACK and PIT](navigation.en.svg)

TRACK, lubrication and rear differential examples show R7. Other examples include older builds. The current tabs are DRIVE → TRACK → SYSTEM → SETTINGS → EXIT.

## 01　Start and exit

Choose the language on first launch. Turn to select a tab and press to confirm. Select EXIT to quit.

Action | Selection | Result
--- | --- | ---
Vehicle information | Supra Live | First launch language
Startup | Diagnostics start | AUTO
Top bar | EXIT → PUSH | Factory interface


## 02　DRIVE · Layout and readings

A is the center gauge, B shows synchronized graphs, C has twin gauges and D is CHRONO. Confirm to go directly to the selected layout. Cancel to return to the menu. A–C support favorites and editing.

Action | Selection | Result
--- | --- | ---
Gauges | PUSH | DRIVE MENU
Change layout | Confirm A / B / C / D | Selected gauges
Change reading | Slot → reading | Back to slots
Reset peaks | PUSH | Clear peaks and history

![DRIVE · Layout and readings · drive-menu](../images/drive-menu.png)

![DRIVE · Layout and readings · layouts](../images/layouts.png)

![DRIVE · Layout and readings · center](../images/center.png)

![DRIVE · Layout and readings · graph](../images/graph.png)

![DRIVE · Layout and readings · twin](../images/twin.png)

![DRIVE · Layout and readings · chrono](../images/chrono.png)

## 03　WARNINGS · Thresholds

The six DRIVE alerts default to off. TRACK alerts default to on. Enable a reading, select the direction and thresholds and save. For rising values set red above yellow. For falling values set red below yellow. The example uses 1.15 and 1.65 bar(g) only for illustration. Equal levels alternate every 2.5 seconds. Muting voice alerts keeps visual warnings active.

Action | Selection | Result
--- | --- | ---
DRIVE MENU | Warning settings | 6 readings and voice
Choose reading | Enable, direction, limits | Save → list
Back | DRIVE MENU → Close | Gauges

![WARNINGS · Thresholds · warnings](../images/warnings.png)

![WARNINGS · Thresholds · edit-warning](../images/edit-warning.png)

![WARNINGS · Thresholds · caution](../images/caution.png)

![WARNINGS · Thresholds · critical](../images/critical.png)

## 04　TRACK and PIT

Press the dial in TRACK for TRACK MENU. Choose AUTO, fixed RACE or fixed PIT. AUTO requires valid zero-speed readings throughout the PIT delay (1–60 seconds, default 15). Missing speed data does not count as stationary.

![TRACK 1 · RACE](../images/track1-race.png)

![TRACK 2 · PIT](../images/track2-pit.png)

Peaks are shared across both TRACK layouts. Resetting TRACK peaks leaves DRIVE peaks intact. Tire values are the last readings received. All seven TRACK alerts default to on. Oil pressure (absolute) and fuel use lower limits. Temperatures use upper limits. Thresholds are illustrative. Missing or expired readings are excluded from alerts and peak measurements.

![TRACK · Details](../images/track1-detail.png)

## 05　SYSTEM · Diagrams and lists

Configure the 3D introductions in SETTINGS. Vehicle signals animate the pistons and coolant flow in the diagrams. Piston positions and flow are schematic. Dashes indicate unavailable values.

Action | Selection | Result
--- | --- | ---
Select a system | PUSH | Diagram
Diagram | PUSH | List
List | PUSH | Diagram
Reorder | Choose two systems | Swap positions


![SYSTEM · Diagrams and lists · engine](../images/engine.png)

![SYSTEM · Diagrams and lists · cooling](../images/cooling.png)

Raw and unsmoothed oil level readings are shown separately. Rear differential supply voltages for terminals 30 and 30B are displayed independently.

![SYSTEM 05](../images/lubrication.png)

![SYSTEM 09](../images/diff.png)

## 06　SETTINGS · Preferences and updates

Layout, readings, warnings, voice and unit preferences are saved. Changing display units leaves internal warning comparisons unchanged.

Action | Selection | Result
--- | --- | ---
Display / Language | 12 languages | Change language
Units | Preset or individual | Update display
Update via USB | Select → verify | Confirm → install
Restore previous version | Check backup | Confirm → restore


![SETTINGS · Preferences and updates · units](../images/units.png)

## 07　SETTINGS → LIVE DATA · Connection and logs

Each session starts in AUTO. A manual stop is respected for the session. Only AUTO can switch routes. There are no separate DID or CDS list pages. The experimental steering wheel roller control defaults to off for stationary testing. Conflicts with factory functions remain unverified.

Action | Selection | Result
--- | --- | ---
Start / stop diagnostics | PUSH | Toggle acquisition
Connection settings | Route and retry | Back to connection row
Main / more data | PUSH | Switch data set
USB log | Save | View result
HUD / METER or input | PUSH | View → Back
