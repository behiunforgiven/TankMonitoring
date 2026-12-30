# Tank Monitor 2.0 — Architecture and Logic

Tank Monitor reads fuel-tank gauge consoles (Veeder-Root TLS and OPW iTouch) over RS-232 at a fuel station. It shows live tank levels, keeps a history in a local database, records fuel deliveries, and prints reports. It runs offline on one Windows PC. The UI is Persian (right-to-left) with Shamsi dates.

It replaces a 2010-era WinForms app; [legacy/FINDINGS.md](../legacy/FINDINGS.md) documents the old app.

---

## 1. Technology

| Concern | Choice | Why |
|---|---|---|
| UI | WPF on .NET 8 (`net8.0-windows`) | Native Windows desktop, RTL support, built-in printing |
| MVVM helpers | CommunityToolkit.Mvvm | Generates `INotifyPropertyChanged` and commands, so there's no boilerplate |
| Serial | System.IO.Ports | Standard .NET serial API |
| Database | SQLite (Microsoft.Data.Sqlite) | A single file with nothing to install, which suits an offline PC |
| Settings | JSON file (System.Text.Json) | Human-readable and easy to back up |
| Reports | WPF `FlowDocument` + `PrintDialog` | No report engine needed; PDF comes from Windows' "Microsoft Print to PDF" |
| Licensing | ECDSA P-256 signatures (System.Security.Cryptography) | Works offline and can't be forged without the vendor's private key |
| Tests | xUnit | |

Only three NuGet packages are used by the app.

---

## 2. Solution layout

```
TankMonitor.sln
├─ src/TankMonitor/               the application
│  ├─ App.xaml(.cs)               startup, global styles, error handler, single-instance guard
│  ├─ MainWindow.xaml(.cs)        header + tabs
│  ├─ Core/                       no UI code except Labels' brushes
│  │  ├─ TlsProtocol.cs           TLS command building, reply parsing, checksum
│  │  ├─ TankConsole.cs           ITankConsole + SerialConsole (real hardware)
│  │  ├─ SimulatorConsole.cs      fake console producing protocol-correct replies
│  │  ├─ Poller.cs                round-robin polling loop
│  │  ├─ AppSettings.cs           settings model, JSON load/save, AppPaths
│  │  ├─ Shamsi.cs                Persian calendar formatting
│  │  └─ Labels.cs                Persian names and colours for enums
│  ├─ Data/Db.cs                  SQLite schema and all queries; row models
│  ├─ Licensing/
│  │  ├─ LicenseFormat.cs         sign/verify license text (shared with LicenseGen)
│  │  └─ License.cs               machine id + check license.key with the embedded public key
│  ├─ ViewModels/                 Main, Tank, Deliveries, Reports, Settings
│  ├─ Views/                      Dashboard/Deliveries/Reports/Settings views, LicenseWindow, ReportPrinter
│  └─ Assets/                     B Zar fonts, app icon
├─ src/LicenseGen/                vendor console tool that issues license.key files (never shipped)
├─ tests/TankMonitor.Tests/       protocol, database, simulator and license tests
├─ legacy/                        original MSI, decompiled old source, reverse-engineering notes
└─ licensing-private-key.pem      vendor secret (git-ignored)
```

---

## 3. Layers

```mermaid
flowchart TB
    subgraph UI["UI (WPF)"]
        MW[MainWindow + Views]
        VM[ViewModels]
    end
    subgraph Core
        P[Poller]
        C{{ITankConsole}}
        SC[SerialConsole]
        SIM[SimulatorConsole]
        T[TlsProtocol]
        S[AppSettings]
    end
    subgraph Storage
        DB[(SQLite<br/>tankmonitor.db)]
        J[/settings.json/]
        L[/license.key/]
    end
    HW[[TLS / OPW console<br/>RS-232]]

    MW <-->|bindings| VM
    VM --> P
    VM --> C
    VM --> DB
    P --> C
    P --> T
    VM --> T
    C --- SC
    C --- SIM
    SC <--> HW
    S <--> J
    App[App startup] --> L
```

Rules the code follows:

- **Core** knows nothing about views. `Poller` reports results through events and a save callback, so it has no reference to the database.
- **`TlsProtocol`** is pure: strings in, records out, no I/O. That's why it can be unit-tested with literal reply strings.
- **`ITankConsole`** is the only abstraction in the app, and it exists because there are two real implementations: the serial port and the simulator.
- **ViewModels** coordinate everything: they pass readings to the database and push them to the screen.

---

## 4. Startup

```mermaid
sequenceDiagram
    participant App
    participant Mutex
    participant License
    participant LicenseWindow
    participant MainViewModel
    App->>App: hook DispatcherUnhandledException
    App->>Mutex: Global\TankMonitor.SingleInstance
    alt already running
        App-->>App: message + exit
    end
    App->>App: create C:\ProgramData\TankMonitor
    App->>License: Check(license.key)
    alt invalid or missing
        App->>LicenseWindow: show machine id, user picks file
        LicenseWindow-->>App: customer name, or exit
    end
    App->>MainViewModel: new(Db, AppSettings.Load, customer)
    MainViewModel->>MainViewModel: build tank cards from settings + last stored readings
    MainViewModel->>MainViewModel: start 1 s clock timer
    MainViewModel->>MainViewModel: Start() polling
```

- **One copy only:** a named mutex stops a second copy from starting. Two copies would compete for the COM port and the database.
- **License before anything else:** the main window isn't created until the license is valid.
- **Last values on screen right away:** tank cards show the last stored reading straight away and are marked stale until a fresh reading arrives.
- **Monitoring starts automatically.** The old app needed a manual "connect" click.

---

## 5. Polling and threading

### Poller loop ([Poller.cs](../src/TankMonitor/Core/Poller.cs))

```
while not cancelled:
    for each configured tank (in settings order):
        reply   = await console.QueryAsync("i201" + NN)
        reading = TlsProtocol.ParseInventory(reply, NN)
        if SaveMinutes have passed since the last save for this tank:
            save(reading)                     → Db.InsertReading
        raise Reading(reading)               → TankViewModel.Update
        on any error (except cancellation): raise Failed(tank, message)
    await Task.Delay(PollSeconds)
```

**Separate display and storage rates.** `PollSeconds` (default 10) controls how fresh the screen is. `SaveMinutes` (default 5) controls how often a reading goes into history. The old app stored every poll; with 6 tanks at 10 s that's about 52,000 rows a day. Now it's about 1,700.

**Errors never stop the loop.** Timeouts, bad replies, a missing port and database errors are all reported per tank, and polling carries on. Errors that happen while stopping (the console being closed under a request that's in flight) are ignored.

### Threading model

- `Poller.Start()` is called on the UI thread. Each `await` resumes on the UI thread, so the save callback, the events, the database calls and the UI updates all run there. No locks or `Dispatcher.Invoke` are needed. (The old app turned off WinForms' cross-thread check instead.)
- Only the serial I/O itself runs on a worker thread (`Task.Run` inside `SerialConsole`).
- `Db` keeps one open SQLite connection and is only used from the UI thread.

### Error display

`MainViewModel` turns poller events into UI state:

- **Reading:** the tank card updates and its error clears. If the tank had an error before, the log gets a "connection restored" line.
- **Failed:** the card shows the error under the last known values. The event log is written **only when the message changes**, so a dead port produces one line per tank instead of one per poll.
- **Stale data:** a 1-second timer marks a card stale (orange timestamp) when it hasn't been updated for `PollSeconds × 3 + 30` seconds.

---

## 6. Serial transport ([TankConsole.cs](../src/TankMonitor/Core/TankConsole.cs))

```csharp
interface ITankConsole : IDisposable
{
    Task<string> QueryAsync(string command, CancellationToken ct);  // SOH+command → reply body
    Task SendRawAsync(string text);                                 // unframed (OPW sync)
}
```

`SerialConsole`:

1. **One request at a time** (`SemaphoreSlim`). Delivery fetches, OPW sync and polling share the same connection safely.
2. **Opens the port lazily** on the first request.
3. **Clears stale input** (`DiscardInBuffer`) before each request, so a late reply to a request that timed out can't be read as the answer to the next one.
4. **Writes** `0x01` followed by the ASCII command.
5. **Reads byte by byte:**
   - It ignores everything until `0x01` (SOH), collects bytes until `0x03` (ETX), and returns what's in between.
   - It fails if the line is silent for longer than `TimeoutMs`.
   - It also fails if the whole reply takes longer than `2 × TimeoutMs`.
6. **Recovers from I/O errors:** the port is closed and reopened on the next request, which handles an unplugged USB adapter. Errors are turned into Persian messages:

| Exception | Message shown |
|---|---|
| `FileNotFoundException` | port COMx not found |
| `UnauthorizedAccessException` | port is in use by another program |
| `TimeoutException` | console didn't reply (timeout) |
| other I/O | port error + .NET message |

Encoding is Latin-1, so every byte maps to exactly one character.

`MainViewModel.Console` creates the console on demand from the saved settings: the simulator or the serial port. That means deliveries can be fetched while monitoring is stopped. **Stop** and **settings changes** dispose the console, which releases the COM port.

---

## 7. TLS protocol ([TlsProtocol.cs](../src/TankMonitor/Core/TlsProtocol.cs))

The Veeder-Root "computer format". OPW consoles speak it too.

### Framing

```
Request : <SOH> command
Reply   : <SOH> body [ "&&" CCCC ] <ETX>
```

- **Numbers:** integers are ASCII decimal. Measurements are IEEE-754 single-precision floats written as 8 hex characters (`447A0000` = 1000.0).
- **Checksum:** `CCCC` is 4 hex digits chosen so that the 16-bit sum of every character from SOH through `&&`, plus CCCC, equals 0. `StripChecksum` verifies it when it's present and throws `TlsException` on a mismatch. Replies without a checksum are accepted, because some consoles have it switched off.
- **Errors:** a console that doesn't recognise a command answers `9999FF1B`. The header check rejects it.

### `i201TT` — in-tank inventory (polled)

Reply body, after removing SOH:

| Offset | Len | Field |
|---|---|---|
| 0 | 4 | `i201` |
| 4 | 2 | tank requested (`TT`) |
| 6 | 10 | console date/time `YYMMDDHHmm` |
| 16 | 2 | tank number |
| 18 | 1 | product code |
| 19 | 4 | status bits (hex) |
| 23 | 2 | `NN` = number of float fields that follow |
| 25 | 8·NN | floats: **volume, TC volume, ullage, height, water height, temperature, water volume** |

The parser checks that:

- the header matches the tank that was asked for,
- the tank number in the reply matches too,
- `NN ≥ 6` (water volume is 0 when `NN = 6`),
- the reply is long enough for every field it claims to have.

The result is a `TankReading` record. The old app stored only volume, temperature and water volume, without any of these checks.

### `i202TT` — delivery report (on demand)

| Offset | Len | Field |
|---|---|---|
| 0 | 6 | `i202TT` |
| 6 | 10 | console date/time |
| 16 | 2 | tank number (checked) |
| 18 | 1 | product code |
| 19 | 2 | `dd` = number of deliveries |
| 21 | … | `dd` records |

Each record:

| Len | Field |
|---|---|
| 10 | start `YYMMDDHHmm` |
| 10 | end `YYMMDDHHmm` |
| 2 | `NN` (≥ 10) |
| 8·NN | floats: start volume, start TC volume, start water, start temp, end volume, end TC volume, end water, end temp, start height, end height |

`NN` is read for each record rather than assuming 102-character records as the old app did, so consoles that send extra fields still parse. Amount delivered = end volume − start volume.

### OPW iTouch sync

The old app sent `PETROLp533000200000` (no SOH) before using an OPW console. The Settings screen keeps this as a button that sends it through the saved connection with `SendRawAsync`.

### Not carried over

The old "Reset" menu item sent `s00100`. What it does on the console is unconfirmed, so the new app doesn't send it.

---

## 8. Simulator ([SimulatorConsole.cs](../src/TankMonitor/Core/SimulatorConsole.cs))

It implements `ITankConsole` and builds replies with the **same encoder and checksum code** the parser uses, so the full pipeline (parse → save → display) runs without hardware.

- Each tank starts 30–80 % full with a random temperature and a little water.
- Every `i201` lowers the volume a little (sales). Below 20 % full, or at random about once in 200 polls, it records a delivery that fills the tank to about 80 %.
- It starts with two past deliveries per tank so the Deliveries screen has data. It keeps the last 10, as real consoles keep only recent ones.
- Unknown commands or tanks get `9999FF1B`, like a real console.
- Height assumes a 250 cm tank.

Turn it on in Settings ("حالت شبیه‌ساز", simulator mode).

---

## 9. Data

Everything lives in `C:\ProgramData\TankMonitor\` (`AppPaths`):

| File | Content |
|---|---|
| `settings.json` | `AppSettings` |
| `tankmonitor.db` (+ `-wal`, `-shm`) | SQLite history |
| `license.key` | license for this PC |
| `errors.log` | unexpected exceptions (from the global handler) |

### settings.json

```json
{
  "Console": "VeederRootTls",          // or "OpwITouch"
  "UseSimulator": false,
  "PortName": "COM1",
  "BaudRate": 9600, "DataBits": 7, "Parity": "Odd", "StopBits": "One", "Handshake": "None",
  "TimeoutMs": 3000,                   // silence allowed between reply bytes
  "PollSeconds": 10,                   // live display refresh
  "SaveMinutes": 5,                    // history interval per tank
  "Tanks": [ { "Number": 1, "Name": "مخزن بنزین", "Fuel": "Gasoline", "Capacity": 30000 } ]
}
```

- **Enum format:** enums are stored as strings.
- **Safe saving:** the file is written to `.tmp` first and then moved over the real file, so a crash mid-save can't corrupt it.
- **Validation:** the Settings screen checks the values before saving: at least one tank, tank numbers 1–99 with no duplicates, capacity above 0, names filled in, and sensible timing values.
- **Tank numbers** must match the console's own tank numbers. The number of tanks isn't limited (the old app capped it at 6).

### SQLite schema ([Db.cs](../src/TankMonitor/Data/Db.cs))

```sql
Readings(Id INTEGER PK, Time TEXT, Tank INTEGER,
         Volume, TcVolume, Ullage, Height, Water, Temp, WaterVolume REAL)
  INDEX (Tank, Time)

Deliveries(Id INTEGER PK, Tank INTEGER, Start TEXT, End TEXT,
           StartVolume, EndVolume, StartTcVolume, EndTcVolume,
           StartWater, EndWater, StartTemp, EndTemp, StartHeight, EndHeight REAL,
           Driver, TruckNo, TruckVolume TEXT DEFAULT '',
           UNIQUE (Tank, Start, End))
```

- **Times** are stored as `yyyy-MM-dd HH:mm:ss` text in local time. That sorts correctly as text and keeps the full time; the old app kept only the date.
- **Reading times** use the PC clock when the reading arrives, so a console with the wrong clock can't corrupt history. Delivery times come from the console, because that's when the delivery actually happened.
- **Parameters only:** every query is parameterized. The old app built SQL from strings.
- **Write-ahead logging (WAL)** is turned on for durability.
- **The schema is created** on startup (`CREATE … IF NOT EXISTS`).

Queries:

| Method | Used by | Logic |
|---|---|---|
| `InsertReading` | Poller save callback | one row |
| `LatestPerTank` | startup | `MAX(Id)` per tank |
| `Readings(from, to, tank?)` | "all data" report | time range, optional tank filter |
| `DailyLast(from, to, tank?)` | daily summary report | `MAX(Id)` grouped by tank + `substr(Time,1,10)` (the date) |
| `AddDeliveries` | delivery fetch | `INSERT OR IGNORE` in one transaction; the unique key makes fetching again harmless and **keeps driver info already entered** |
| `Deliveries(from, tank?)` | Deliveries screen | newest first |
| `UpdateDeliveryInfo` | Save button | driver / truck number / truck volume |

---

## 10. UI

### MVVM structure

```
MainWindow (DataContext = MainViewModel)
├─ header        IsMonitoring, ConsoleLabel, Customer, Today, Clock, Start/Stop commands
├─ Dashboard     Tanks: ObservableCollection<TankViewModel>
├─ Deliveries    DataContext = DeliveriesViewModel
├─ Reports       DataContext = ReportsViewModel
├─ Events        Log: ObservableCollection<LogEntry> (newest first, capped at 1000)
└─ Settings      DataContext = SettingsViewModel
```

| ViewModel | Responsibility |
|---|---|
| `MainViewModel` | Owns `Db`, `AppSettings`, the console and the `Poller`. Start/Stop (`CanExecute` disables the inactive button), `ApplySettings` (stop → save → rebuild cards → restart if it was running), log, tank-name lookup |
| `TankViewModel` | One card: config (name, fuel, capacity) + latest values, `Fraction`/`Percent`, `Error`, `IsStale` |
| `DeliveriesViewModel` | Filter (tank, days), **Fetch** (`i202` per tank → `AddDeliveries`), editable driver fields, Save, Print |
| `ReportsViewModel` | Kind (daily summary or all data), tank, days → query → grid, Print |
| `SettingsViewModel` | Edits a **clone** of the settings (Revert throws it away), tank list editor, COM-port refresh, validation, OPW sync |

Views have almost no code-behind. The only exception is that Deliveries and Reports reload their data whenever their tab becomes visible.

### Presentation details

- **Right to left:** `FlowDirection="RightToLeft"` is set on the windows and the printed document.
- **Font:** B Zar is embedded as a resource (`pack://application:,,,/Assets/Fonts/#B Zar`), with Tahoma as the fallback. B Zar draws ASCII digits as Persian digits.
- **Dates:** `Shamsi` formats every date with `PersianCalendar` (`1405/10/09 16:50`) and gives Persian weekday names.
- **Fuel:** fuel type is an explicit per-tank setting with the old app's colours: gasoline red, diesel yellow, super green. The old app guessed it from the tank's Persian name.
- **Gauge:** a rectangle with `ScaleTransform.ScaleY = Fraction` drawn from the bottom. No custom control is needed (the old app used the third-party ProgBar).
- **Styles:** colours and styles (button, secondary button, card, data grid, tab) live in `App.xaml` resources.

---

## 11. Reports and printing ([ReportPrinter.cs](../src/TankMonitor/Views/ReportPrinter.cs))

`ReportPrinter.Print(title, subtitle, headers, rows)`:

1. Shows the Windows print dialog.
2. Builds a right-to-left `FlowDocument` sized to the chosen printer's page, containing:
   - the title,
   - the subtitle with the Shamsi print date,
   - a bordered table with a shaded header row,
   - a "no data" line if the table is empty.
3. Prints through `DocumentPaginator`, so long tables flow across pages.

To save a PDF, pick "Microsoft Print to PDF". Crystal Reports and the old `.rpt` files are gone.

The report columns come from the view models:

| Report | Columns |
|---|---|
| Deliveries | tank, start, end, start volume, end volume, delivered, temperature, driver, truck number, truck volume |
| Inventory | time, tank, volume, TC volume, ullage, fuel height, water height, water volume, temperature |

---

## 12. Licensing

```mermaid
sequenceDiagram
    participant Station as Station PC (Tank Monitor)
    participant Vendor as Vendor (LicenseGen + private key)
    Station->>Station: MachineId = SHA-256(MachineGuid)[0..16 hex] → XXXX-XXXX-XXXX-XXXX
    Station-->>Vendor: machine id (phone, message…)
    Vendor->>Vendor: LicenseGen issue key.pem <id> "<customer>" license.key
    Vendor-->>Station: license.key
    Station->>Station: verify signature with embedded public key, compare id
```

- **Machine id:** taken from `HKLM\SOFTWARE\Microsoft\Cryptography\MachineGuid`, read through the 64-bit registry view. It's hashed so the raw GUID isn't exposed. It changes if Windows is reinstalled.
- **File format:** `license.key` has three lines: machine id, customer name, and a base64 ECDSA-P256/SHA-256 signature over `TankMonitor|<ID>|<customer>`.
- **Verification:** `LicenseFormat.Verify` checks that the id matches this PC and that the signature is valid for the **public key compiled into the app**. Editing the customer name or the id breaks the signature, and copying a license to another PC fails the id check.
- **The private key** (`licensing-private-key.pem`) exists only on the vendor's machine. `LicenseGen keygen` won't overwrite an existing key. If you make a new key, you also have to put its public key into `License.cs`, and every license issued before stops working.
- **License window:** shows the id with a copy button. Picking a file copies it to `license.key.new`, and it replaces the real license only if it verifies.
- **Shared code:** `LicenseFormat.cs` is linked into LicenseGen, so signing and verifying can't drift apart.

This is a deterrent, not real copy protection. Anyone who can patch the .NET binary can bypass it, just as with any offline check.

---

## 13. Error handling summary

| Where | Strategy |
|---|---|
| Unhandled exception on the UI thread | Logged to `errors.log`, Persian message box shown, app keeps running |
| Poll failure (port, timeout, bad reply, database) | Shown on the tank card, logged once per change, polling continues |
| Delivery fetch failure | Logged per tank; the status line reports how many tanks failed |
| Invalid settings | Message box, nothing saved |
| Settings write | Write to temp file, then replace, so the file is never half-written |
| License file | Verified before it replaces the current one |
| Second copy started | Message, exit |

---

## 14. Tests ([tests/TankMonitor.Tests](../tests/TankMonitor.Tests))

```
dotnet test
```

| File | Covers |
|---|---|
| `TlsProtocolTests` | Commands match the old app. Parsing of i201/i202 replies **built separately in Python** (not with the code under test). Rejected: wrong tank, bad checksum, console error reply, truncated reply. A reply without a checksum is accepted. Checksum round trip |
| `DataTests` | Daily-last query; delivery dedupe keeps driver info; simulator replies parse; simulator error reply |
| `LicenseTests` | Valid license; rejected for another machine, an edited customer, a different key, or garbage; machine id is stable |

The serial port itself has no automated test. It needs real hardware or a null-modem loopback.

---

## 15. Differences from the legacy app

| Legacy (2010) | Tank Monitor 2.0 |
|---|---|
| WinForms, .NET 2.0, IrisSkin, ProgBar, Crystal Reports 10.5 | WPF .NET 8, 3 small packages |
| SQL Server Express user instance (`DB1.mdf`) | SQLite file, nothing to install |
| Tiny USB dongle + exe protector | Signed per-PC license file |
| Max 6 tanks, code copied 6 times | Any number of tanks, data-driven |
| Date only stored, every poll stored | Full timestamp, history interval |
| SQL built from strings | Parameterized queries |
| UI updated from the serial thread (check disabled) | Async/await on the UI thread |
| No checksum or tank check on replies | Checksum, tank, length and field-count checks |
| Delivery screen opened a 2nd connection on the same port | One shared connection |
| Fuel colour guessed from the tank name | Explicit fuel type |
| Settings change needed a restart | Applied immediately |
| English exception text in message boxes | Persian messages, event log |

---

## 16. Extending

- **New console command:**
  1. Add a builder and parser to `TlsProtocol` and test them with a literal reply.
  2. Teach `SimulatorConsole` to answer it.
  3. Call it through `MainViewModel.Console.QueryAsync`.
- **New stored field:** add it to `TankReading`, the `Readings` table and `ReadingRow`, and handle existing databases yourself. There's no migration system: the schema is only created when missing.
- **Alarms** (high water, low level): compare inside the `Reading` handler in `MainViewModel` against new per-tank thresholds in `TankConfig`.
- **Another console brand with a different protocol:** implement `ITankConsole` or add a parser, and choose it from `AppSettings.Console`.

## 17. Known limitations

- **Untested on real hardware:** nothing has been checked against a real TLS or OPW console yet. The protocol work is based on the Veeder-Root format, the old app's code and the simulator.
- **Units:** labels assume metric console settings (litres, mm, °C).
- **Schema changes:** there are no database migrations yet.
- **No installer:** copy the published folder to the PC. Data stays in `C:\ProgramData\TankMonitor`.
- **Data folder permissions:** if another Windows user created that folder, a user without admin rights may not be able to write to it.
