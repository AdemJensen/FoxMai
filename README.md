# FoxMai

This is a partial fork for AquaMai.

Some features I wanted will never be added to the official AquaMai, 
so I made this partial fork to just fork some of the core features,
and implement my own functions so that I can use the official AquaMai
in the future.

## Installation

1. Build the project or find an existing build somewhere™
2. Download [MelonLoader.x64.zip](https://github.com/LavaGang/MelonLoader/releases/download/v0.7.0/MelonLoader.x64.zip)
3. Extract MelonLoader zip to where your Sinmai.exe is
4. Make a Mods folder and put FoxMai.dll inside it
5. Pet your cat
6. Launch!

## Features

**Custom Hardware Alert**

This feature halts the startup process if a hardware error is detected.

Users can configure which hardware components should be monitored, 
ensuring the system does not proceed until the specified devices are available and functioning correctly.

Additionally, the ErrorFrame implementation adopts the built-in startup error window style of the system, 
closely replicating the way arcade machines display errors during the boot process.

## Development

1. Copy `Assembly-CSharp.dll` and `AMDaemon.NET.dll` to `Libs` folder.
1. Install [.NET Framework 4.7.2 Developer Pack](https://dotnet.microsoft.com/en-us/download/dotnet-framework/thank-you/net472-developer-pack-offline-installer)
1. Run `build.ps1`.
1. Copy `Output/FoxMai.dll` to `Mods` folder.
1. Configure and copy `FoxMai.toml` to the same folder as your game executable: `Sinmai.exe`

## Relevant Links

* [MelonLoader Wiki](https://melonwiki.xyz/#/modders/quickstart)
* [Harmony Docs](https://harmony.pardeike.net/articles/patching-prefix.html)
* [AquaMai](https://github.com/MewoLab/AquaMai)
