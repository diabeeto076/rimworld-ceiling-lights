# Ceiling Lights (RimWorld 1.7)

Light your rooms from above, without giving up floor space.

## Spotlights (warm light)
- Single spot (1x1)
- Track spots (1x2), three in a row
- Cross spots (2x2), one pointing each way

## Fluorescent lights (clean white light)
- 1x1, two tubes
- 1x2, two long tubes
- 2x2, two tubes in the middle, lighting a larger area

One build menu button per family, under Furniture: right-click it to choose the type.
All lights rotate, need power and a roof, and let colonists and furniture sit underneath. Research advanced lights to change their colour. The strength of each light can be set from 50% to 200% in Mod options.

## Install
Put this folder in `RimWorld/Mods` and enable it in the mod list.

## Build
Needs the .NET 10 SDK:

    dotnet build Source/CeilingLights -c Release

The DLL is written to `1.7/Assemblies`.

## Scripts
    powershell -ExecutionPolicy Bypass -File scripts/build.ps1
    powershell -ExecutionPolicy Bypass -File scripts/publish.ps1 -DryRun

`publish.ps1` updates the Steam Workshop item with [SteamCMD](https://developer.valvesoftware.com/wiki/SteamCMD). A mod must be uploaded from the game once before it can be updated this way.
