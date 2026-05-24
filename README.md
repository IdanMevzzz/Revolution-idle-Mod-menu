# Revolution Idle Mod Menu

A MelonLoader mod menu for Revolution Idle (Steam) with various QoL cheats.

## Features

| Button | Description |
|---|---|
| Add 500M Souls | Adds 500 million souls using the game's debug function |
| Reset Souls Flag | Allows you to add souls again after the first time |
| Reach Infinity | Instantly triggers an infinity reset |
| Reach Eternity | Instantly triggers an eternity reset |
| Reach Unity | Instantly triggers a unity reset |
| Unlock All Achievements | Unlocks every achievement |
| Buy All Animals | Buys all animals |
| Speed x10 | Sets game speed to 10x (stacks with Time Flux for up to 600x) |

## Keybind

**F1** — Toggle the mod menu open/close

## Requirements

- Revolution Idle (Steam)
- MelonLoader v0.7.2 or later
- .NET 6.0 SDK

## Installation

### Option 1 — Build from source

```powershell
mkdir "$HOME\RevolutionIdleMod"
Copy-Item "RevolutionIdleMod.cs" "$HOME\RevolutionIdleMod\"
Copy-Item "RevolutionIdleMod.csproj" "$HOME\RevolutionIdleMod\"
cd "$HOME\RevolutionIdleMod"
dotnet build -c Release
Copy-Item "bin\Release\net6.0\RevolutionIdleMod.dll" "C:\Program Files (x86)\Steam\steamapps\common\Revolution Idle\Mods\" -Force
```

### Option 2 — Pre-built DLL

1. Download `RevolutionIdleMod.dll` from the [Releases](../../releases) page
2. Place it in `C:\Program Files (x86)\Steam\steamapps\common\Revolution Idle\Mods\`

## Notes

- The GUI will refresh rapidly for a few seconds when adding souls — this is normal
- Souls are saved to the server automatically after the loop completes
- Speed x10 resets when you close the game
- Delete `%USERPROFILE%\RevolutionIdleMod\done.txt` or press Reset Souls Flag to add souls again

## Credits

Made by WzoUK
