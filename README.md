# AmbientLight

.NET 8 Windows console app for reading and monitoring the Windows ambient light sensor.

## Requirements

- Windows with an ambient light sensor.
- .NET 8 SDK for building.
- .NET 8 Runtime for running.

This sample targets `net8.0-windows`, matching G-Helper's current target framework.

## Project

- `src/AmbientLightConsole`: console app that prints initial readings and then prints detected changes.

The project keeps the code split into two files:

- `Program.cs`: console input/output and process lifetime.
- `AmbientLightSensorReader.cs`: sensor discovery, initial reads, and change events.

`AmbientLightSensorReader.HasAmbientLightSensor()` checks whether Windows reported at least one ambient light sensor before the app attempts to read or subscribe.

## Packages

The console app uses:

- `WindowsAPICodePackCore` `7.0.3`
- `WindowsAPICodePackSensors` `7.0.3`

`7.0.3` is currently pinned because it is the latest version tested here that can actually enumerate and read the ambient light sensor. Versions `7.0.4` and newer build cleanly, but fail at runtime during sensor enumeration with a `NullReferenceException` inside `Microsoft.WindowsAPICodePack.Sensors.Sensor.SetEventInterest`.

There is an upstream PR that should fix the regression and allow moving back to a newer package once released:

https://github.com/PWagner1/Windows-API-CodePack-NET/pull/47

## Build

```powershell
dotnet restore AmbientLight.sln
dotnet build AmbientLight.sln
```

## Run

```powershell
.\src\AmbientLightConsole\bin\Debug\net8.0-windows\AmbientLightConsole.exe
```

Example output:

```text
Initial ambient light readings:
[2026-04-26T00:44:13.3230000+02:00] initial: 2.251 lux; sensor="Ambient Color"; state=Ready; id=00410000-0001-0000-0000-000000000000
Listening for ambient light changes. Press Enter or Ctrl+C to exit.
```
