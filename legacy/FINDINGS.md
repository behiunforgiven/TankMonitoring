# Tank Monitoring — reverse-engineering findings

Source recovered from `Tank Monitoring_064751.msi` (built ~2010–2013, .NET Framework 2.0/3.5, WinForms, Persian UI).

## Files
| Path | What |
|---|---|
| `Tank Monitoring_064751.msi` | Original installer |
| `decompiled/` | C# source decompiled from `TankMonitoring.exe` with ILSpy (code only) |

To decompile again: extract the MSI with `7z`, extract the inner cabinet, rename the 5.4 MB .NET exe to `TankMonitoring.exe`,
put it **alone** in a folder (ILSpy crashes on the obfuscated `IrisSkin2.dll` if it sits next to it), then `ilspycmd -p -o out TankMonitoring.exe`.

## What the app does
Polls a **fuel tank gauge console** (ATG) over RS-232, shows up to 6 tanks (volume / temp / water) as bars, stores readings in SQL Server Express, and prints Crystal Reports (daily, N-day, deliveries).

Supported consoles (settings dropdown): **Veeder-Root TLS-2** and **OPW iTouch** (OPW speaks the Veeder-Root protocol).

## Serial protocol (Veeder-Root TLS "computer format")
All commands are `0x01` (SOH) + ASCII. Replies end with `0x03` (ETX). Numbers are IEEE-754 floats sent as 8 hex chars.

| Command | Meaning | Where |
|---|---|---|
| `SOH i201 0T` | In-tank inventory for tank T (1–6) | `MainFrm.timer1_Tick`, every `sSamplespeed` s, round-robin over tanks |
| `SOH i202 0T` | Delivery report for tank T | `DeliveryFrm_Load` |
| `SOH s00100` | "Reset" (menu item) | `ResetFunToolStripMenuItem_Click` |
| `PETROLp533000200000` (no SOH) | OPW iTouch "Sync" | `SettingFrm.btnSync_Click` |

**i201 reply** (after stripping SOH): `i201TT YYMMDDHHmm TT p ssss NN` then 8-char floats from offset 25:
offset 25 volume, 33 TC volume, 41 ullage, 49 height, 57 water height, **65 temp**, **73 water volume**.
The app only stores volume (25), temp (65), water (73); tank no. = chars 4–5.

**i202 reply**: count of deliveries at offset 19 (2 chars), then 102-char records from offset 21:
start `YYMMDDHHmm`, end `YYMMDDHHmm`, then 10 floats from record offset 22: start vol, start TC vol, start water, start temp, end vol, end TC vol, end water, end temp, start height, end height. Total delivery = end vol − start vol.

Port settings (baud, data bits, parity, stop bits, handshake, port name) come from DB table `TSeting`.

## Database (`DB1.mdf`, SQL Express user-instance)
- **TSeting** (1 row): console name, connection type, tank count, serial params, tank names `sTank1..6` (fuel type, e.g. "مخزن بنزین"), capacities `sTank1Capacity..6`, sample interval.
- **TEvens**: `ID, DateAndTime, Volum, TankNumber, Temp, Water` — one row per reading.
- **TDelivery**: start/end vol, TC vol, water, temp, height, times (Persian + Gregorian), driver, truck no/volume, total.

## Screens
MainFrm (tank bars + log + tabs per tank), SettingFrm, DeliveryFrm, PrintReport (daily/N-day), ReportNowFrm (today's latest per tank), OnlinereportFrm (stub: only pings google.com), CrystalFrm (report viewer), SplashFrm.

## Problems worth fixing in a rewrite
1. **Copy protection**: Tiny USB dongle (`tiny.ocx`, ActiveX) checked at startup and randomly on clicks; app exits without it. Exe also wrapped by "Tiny exe protector".
2. **SQL injection / string-built SQL**, date stored as `ToShortDateString()` only — time of reading is lost (date only!).
3. **Serial parsing**: `CheckForIllegalCrossThreadCalls = false` (UI touched from serial thread), fixed offsets with no checksum/length validation, buffer reset on any error.
4. No `i201` validation that the reply matches the requested tank; reply for one tank can be lost if the next poll fires first.
5. Massive copy-paste per tank (6× duplicated code in MainFrm, SettingFrm).
6. Fuel-type colour is decided by matching the Persian tank *name* string.
7. DeliveryFrm opens its own second `SerialPort` on the same COM port while MainFrm's may be open → "access denied". Closing it spawns a **new** MainFrm.
8. Hard dependencies on dead tech: SQL Express user instances (removed), Crystal Reports 10.5, IrisSkin, .NET 2.0.
9. Max 6 tanks hard-coded.
