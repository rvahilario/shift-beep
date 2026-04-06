# ShiftBeep

A lightweight Windows tray app that beeps when it's time to shift gears in iRacing.

Connects to iRacing via the SDK, reads live RPM and gear telemetry, and plays a distinct audio cue when you should upshift or downshift — no screen glance required.

## How it works

1. Reads the current car name from the iRacing session.
2. Looks up the car in `vehicles.ini` to get the upshift RPM and number of gears.
3. Derives the downshift threshold automatically (roughly 52–55% of the upshift RPM, depending on rev range).
4. Fires `Console.Beep` when RPM crosses either threshold, with hysteresis to prevent double-triggering.

| Event     | Frequency | Duration |
|-----------|-----------|----------|
| Upshift   | 2000 Hz   | 80 ms    |
| Downshift | 800 Hz    | 100 ms   |

Upshift is suppressed in the highest gear; downshift is suppressed in 1st gear.

## Requirements

- Windows 10/11
- [.NET 8 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) (Windows Desktop)
- iRacing running (the app waits silently when disconnected)

## Getting started

```bash
git clone https://github.com/your-username/shiftbeep.git
cd shiftbeep
dotnet run --project src/ShiftBeep
```

The app window is minimal and always-on-top. Close it to stop monitoring.

## vehicles.ini

Car specs (upshift RPM, gear count) come from `vehicles.ini`, originally maintained by the
[nspace.hu-soundshift](https://github.com/samkatakouzinosracing/nspace.hu-soundshift) project.
That file is MIT-licensed and community-maintained — pull the latest version from there if a
new car is missing from your local copy.

To add or override an entry, follow the existing format:

```
; CarPath, Alias, Gears, UpshiftRPM
dallaraf3, Dallara F3, 6, 7500
```

## Building and testing

```bash
dotnet build
dotnet test
```

42 unit tests cover the threshold calculator, vehicle parser, and the full engine logic (upshift, downshift, hysteresis, gear boundary guards, car switching).

## Dependencies

| Package | License |
|---------|---------|
| [IRSDKSharper](https://github.com/mherbold/IRSDKSharper) | MIT |
| xUnit (test only) | Apache 2.0 |

## License

MIT — see [LICENSE](LICENSE).
