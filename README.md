# Blue Archive Spine Animation

Blue Archive Spine Animation is a **RimWorld 1.7** mod that gives human pawns wearing Shiroko’s regular Abydos uniform a Spine 4.2 sprite on the map. It includes idle, walk, drafted ranged carry, aim, firing recoil, and one-handed and two-handed melee guards and swings.

## Requirements

- RimWorld 1.7
- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)
- [SpriteEvo for RimWorld 1.7](https://steamcommunity.com/sharedfiles/filedetails/?id=3852456615)
- [[Cosplay equipment] Blue archive](https://steamcommunity.com/sharedfiles/filedetails/?id=2674876907)

## Install and play

1. Clone or extract this repository into `RimWorld/Mods/Bluearchive-Spine-Animation/`. The mod folder should contain `About/About.xml`, `LoadFolders.xml`, and `1.7/`. The checkout includes the compiled DLL and Spine assets for direct installation.
2. In RimWorld’s Mods menu, enable the three dependencies and **Blue Archive Spine Animation**. Load this mod after its dependencies, then restart the game.
3. Equip a human pawn with the **Shiroko uniform** (`Shiroko_uniform`) from the cosplay mod. The sprite idles when standing still and plays the walk animation while moving. Headgear is optional.
4. Equip a ranged weapon and draft the pawn. Shiroko carries the weapon in both hands while walking and switches to the drafted idle with a brief ear flick when she stops. **White Fang 465** has a calibrated fit. Other ranged weapons use an automatic fit.
5. When Shiroko aims, the equipped weapon and both arms track RimWorld’s target angle. Each successful shot plays recoil before she settles back into aim. The north-facing sprite draws over the weapon, so part of a long barrel can show above her head.

The uniform uses one Spine render node for the supported poses. Unsupported draws can leave the pawn sprite blank while the uniform is worn. Removing the uniform restores the pawn’s usual appearance. The mod also supports NL Facial Animation when it is enabled.

Draft a uniform wearer and stop to see the melee guard. Longswords, spears, breach axes, warhammers, psyfocus staves, monoswords, plasmaswords, and zeushammers use the two-handed shoulder guard. Other melee weapons use one hand unless they have a supported two-handed tag. Shiroko strikes with the equipped weapon and returns to guard. West mirrors east. North and south reuse the last east or west facing.

## Build from source

On Windows, use PowerShell 7.6 (`pwsh`) with RimWorld 1.7 and the Steam Workshop copies of Harmony and SpriteEvo installed. From the repository root, run this command when the checkout is under `RimWorld/Mods/`.

```powershell
pwsh -NoProfile -File .\Source\Build.ps1
```

For a checkout outside `RimWorld/Mods/`, pass the game directory and the Workshop directory that contains the numbered RimWorld mod folders. Replace the paths below with your Steam library paths.

```powershell
pwsh -NoProfile -File .\Source\Build.ps1 `
  -RimWorldRoot "D:\SteamLibrary\steamapps\common\RimWorld" `
  -WorkshopRoot "D:\SteamLibrary\steamapps\workshop\content\294100"
```

The script compiles the C# adapter to `1.7/Assemblies/BlueArchive.SpineAnimation.dll` and copies the approved Spine files from `design/Shiroko/build/` to `1.7/Assets/Spine/Shiroko/`. To install a build made elsewhere, copy `About/`, `LoadFolders.xml`, and `1.7/` into one folder under `RimWorld/Mods/`.

[Character design and animation workflow](design/WORKFLOW.md) · [Project notes](PLAN.md)
