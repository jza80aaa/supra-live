# Screen navigation and warnings

[日本語](navigation.md) · **English** · [Overview](../README.en.md) · [Installation and USB updates](guide.en.md)

[Open full-size diagram](navigation.en.svg)

![Six routes for startup, display layouts, alerts, systems, settings, and live data](navigation.en.svg)

## 01　Start and exit

The app opens in DRIVE. With the top bar focused, turn the dial and press PUSH to select a tab. You can also tap the tab directly. Close any open editor or dialog first. Select EXIT in the top bar to leave the app.

**Mapped physical buttons.** When direct input is available, OPTION toggles DRIVE MENU. BACK normally steps back, but exits the app when the top bar of a main screen is focused and no extra view is open. The on-screen Back control behaves differently. Left and right move between DRIVE and LIVE DATA. Physical input reception is unverified in a vehicle.

## 02　DRIVE and layout changes

![DRIVE MENU](../images/drive-menu.png)

- In normal DRIVE view, tap DRIVE again or select DRIVE and press PUSH to open DRIVE MENU. Choose 閉じる to return to the gauges.
- レイアウト変更 offers A (center gauge), B (synchronized graphs), and C (twin gauges). Selecting a layout returns to the menu. Reset affects all three layouts.
- メーター項目変更 lets you select a slot and a reading, then returns to slot selection. 1つ戻す undoes the last change. If you tap a gauge directly from the main screen, choosing or canceling takes you back to normal DRIVE instead.

## 03　Warnings

Open **DRIVE → DRIVE MENU → 警告設定**. Enable boost, lambda, high-pressure fuel rail, oil temperature, coolant temperature, and intake air temperature individually. All six start disabled. The final row toggles spoken alerts.

![Six readings and spoken alerts](../images/warnings.png)

1. Select a reading and set 警告 to ON. Choose 以上 for values at or above the threshold or 以下 for values at or below it.
2. Select the yellow and red thresholds. Press PUSH, turn to adjust, then press PUSH again. You can also tap + or −. Red must be higher than yellow for rising values and lower for falling values.
3. 設定を保存 saves the settings and returns to the same row. Invalid threshold order keeps the editor open. Back ends an active adjustment. Back from the editor discards unsaved changes. Settings last until the app exits.
4. Choose 戻る, then 閉じる. Checks run only in normal DRIVE, pause in menus and editors, and resume on fresh readings. Missing values are ignored.

![Editing the yellow threshold](../images/edit-warning.png)

### Yellow warning and red critical alert

The simulated boost example uses 1.15 bar(g) for yellow and 1.65 bar(g) for red, with the comparison set to 以上. **The values illustrate the feature and are not recommendations for a vehicle.**

![Yellow warning](../images/caution.png)

At 1.30 bar(g) a yellow warning appears. At 1.77 bar(g) it changes to red. The highest active severity takes priority. Muting voice alerts leaves the visual warning active. Repetition of the same spoken alert is suppressed.

![Red critical alert](../images/critical.png)

## 04　SYSTEM

Choose one of nine systems and switch between Diagram, List, Additional, and Pending. Back from another detail tab returns to Diagram. Back again returns to the system list. Select two systems to swap their positions. You can undo the last swap or restore the original order.

![SYSTEM overview](../images/system.png)

![Cooling system illustration](../images/cooling.png)

The low-temperature coolant temperature and flow marked **DEMO** appear only in this illustration. The v0.8.4 in-car screen displays dashes for these two fields. All other readings are also simulated on a PC.

## 05　SETTINGS

Five actions cover English menu prompts, startup audio preview, 3D introductions, USB updates, and restoring the previous version. Select an update from the file list or confirm the previous backup from SETTINGS. [Read the instructions](guide.en.md)

## 06　LIVE DATA

- The lower row provides DID start/stop, connection settings, More data/MAIN, the DID list, and USB log export. Leaving connection settings or the DID list returns focus to its original row.
- CDS 82 in the top row shows additional reception status. Press PUSH to return. HUD / METER is a preview in the standard edition. INPUT provides input testing and assignment. Choose the on-screen Back action to return from either screen.
- Turn left from the first lower control to return to the top bar. Inspect USB reports for connection details before sharing.
