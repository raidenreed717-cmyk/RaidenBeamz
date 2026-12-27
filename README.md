# Rayz Gamez

Rayz Gamez is a Windows desktop game launcher and gaming control center.

## Current features (0.1.0)
- Add a game by browsing to its `.exe` file.
- Save the game library between launches.
- Launch the selected executable.
- Remove a game from the library without uninstalling it.

Graphics profiles, performance monitoring, and mod management are planned features and are not implemented yet.

## Requirements
- Windows 10/11 64-bit
- .NET 10 SDK to build locally
- Visual Studio with the .NET desktop development workload (optional)

## Build locally
```powershell
dotnet restore
dotnet run
```

## Publish a Windows build
```powershell
dotnet publish RayzGamez.csproj -c Release -r win-x64 --self-contained true -o publish
```

## Build the installer
Install Inno Setup 6, publish the app to the `publish` folder, then compile `Installer/RayzGamez.iss` with Inno Setup Compiler.

## GitHub releases
Push this repository to GitHub. The workflow in `.github/workflows/release.yml` builds a Windows installer when you push a version tag.

Example:
```bash
git tag v0.1.0
git push origin v0.1.0
```

The workflow attaches `RayzGamez-Setup.exe` to the GitHub Release.

## Data and safety
The game library is stored in `%AppData%\\RayzGamez\\games.json`. Rayz Gamez stores executable paths; it does not copy, modify, or uninstall games. Only add executables you own or are authorized to run.
