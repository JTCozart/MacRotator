# MAC Rotator

A Windows app that sets a random MAC address on your Wi-Fi adapter, shows each step, verifies the change, and lets you
pick your connection again. It also switches Wi-Fi and the mobile hotspot on and off.

## Build

```powershell
dotnet test tests/MacRotator.Tests
./build-installer.ps1 -Version 1.0.0   # needs Inno Setup 6, writes dist\MacRotator-Setup.exe
```

The app asks for administrator rights because changing an adapter's address and restarting it need them.

## Release

Pushing a tag builds the installer and publishes a GitHub release. The site's download buttons always point at the newest one.

```powershell
git tag -a v26.1208.1530 -m v26.1208.1530   # vYY.MMDD.HHMM, add -rc for a prerelease
git push origin v26.1208.1530
```

`docs/` is the GitHub Pages site (Settings, Pages, Source: GitHub Actions).

## Limits

Some Wi-Fi drivers ignore a custom address; the app detects that and restores the original. `netsh` output is read in
English only. Networks not yet saved in Windows cannot be joined from the picker.
