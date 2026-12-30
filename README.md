# Tank Monitor 2.0

WPF/.NET 8 rewrite of the old "Tank Monitoring" app. Architecture and logic: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md).
Reads Veeder-Root TLS / OPW consoles over RS-232, shows live tank levels, stores history in SQLite, prints reports.

## Layout
| Path | |
|---|---|
| `src/TankMonitor` | The app. `Core/` protocol, serial, simulator, poller · `Data/` SQLite · `Licensing/` · `ViewModels/` · `Views/` |
| `src/LicenseGen` | Vendor tool that issues `license.key` files. **Never ship it.** |
| `tests/TankMonitor.Tests` | Protocol, database, license tests |
| `legacy/` | Original MSI, its decompiled source, and [reverse-engineering notes](legacy/FINDINGS.md) |
| `licensing-private-key.pem` | Signs licenses. Keep secret and backed up: lose it and you can't issue licenses for this build. |

## Build & run
```
dotnet test
dotnet run --project src/TankMonitor
```
Release build for a station PC (self-contained, no .NET install needed):
```
dotnet publish src/TankMonitor -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o publish
```

## Data (per PC): `C:\ProgramData\TankMonitor\`
`settings.json`, `tankmonitor.db` (SQLite), `license.key`, `errors.log`. Back up the `.db` file to keep history.

## Licensing a PC
1. Start the app on the station PC; it shows a hardware machine id like `03CA-09A5-E88A-D57D`.
2. Run the vendor GUI tool: `dotnet run --project src/LicenseGen`
3. Paste the machine id, fill in customer details and optional end date (or perpetual), and save `license.key`.
4. In Tank Monitor, click "انتخاب فایل مجوز..." and pick that `license.key`.

## First-time setup on a station
Settings tab → choose console type, COM port and serial parameters (Veeder-Root default 9600 / 7 / Odd / 1),
add tanks with the **same numbers as in the console**, fuel type and capacity → Save.
Tick "حالت شبیه‌ساز" to try the app without hardware.

PDF: click Print and choose the "Microsoft Print to PDF" printer.
