# Blue Archive Spine Animation Plan

## Goal

Build a RimWorld add-on that gives a human pawn a Blue Archive-style Spine animation on the map while the pawn wears a supported outfit from [Cosplay equipment] Blue archive. Use the existing apparel items as the trigger so the feature works with costumes already in a save.

## Art direction requirements

- Use the on-map chibi operator style of [MIS] - Arknights Spine Animation as the visual target. Use compact proportions, clear silhouettes, simple shadows, and large enough costume accents to read at normal RimWorld zoom.
- Use Shiroko's regular Abydos uniform as the pilot design. Keep the blue scarf, wolf ears, light hair, and halo readable from the front and back. Use the existing cosplay textures to check how the outfit appears in RimWorld.
- Start with a calm idle stance, a subtle breathing loop, and small follow-through in the scarf and hair. Plan the concept sheet around a three-quarter front view, a back view, and separately riggable hair, scarf, limbs, and halo.
- Keep art research, working files, and approvals in the mod root's [`design/`](design/WORKFLOW.md) library. Exclude `design/` and the earlier `references/` folder from the Workshop release. The packaged Spine rig and artwork must be cleared for use in the mod.

## Dependencies and references

| Role | Mod | Package ID | Workshop ID |
| --- | --- | --- | --- |
| Required | [Cosplay equipment] Blue archive | `mlmlmlm.cosplayequipmentbluearchive` | [2674876907](https://steamcommunity.com/sharedfiles/filedetails/?id=2674876907) |
| Required | SpriteEvo for RimWorld 1.7 | `Paluto22.SpriteEvo` | [3852456615](https://steamcommunity.com/sharedfiles/filedetails/?id=3852456615) |
| Required | Harmony | `brrainz.harmony` | [2009463077](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077) |
| Reference | [MIS] - Arknights Spine Animation | `MIS.Arknights.SpinePack` | [3852481416](https://steamcommunity.com/sharedfiles/filedetails/?id=3852481416) |

- The add-on targets RimWorld **1.7**. The installed game reports `1.7.5041`, and SpriteEvo `1.0.0-rc.2` targets 1.7. The add-on loads after the cosplay mod, SpriteEvo and Harmony. The apparel adapter uses Harmony.
- The Arknights reference uses `SpineAssetDef` and `SpineSkeletonDef` to describe assets, animation variants and facing. Its operator behavior comes from the MIS integration. Use its asset organization as a reference and use SpriteEvo's own pawn integration for this add-on.
- The installed SpriteEvo `Examples/PawnExample.xml` documents runtime attachment through `pawn.TrySetSkeleton(...)`. Its `1.7/Patches/HumanPatch.xml` already adds empty `body` and `head` channels to vanilla Human. The [SpriteEvo source link](https://github.com/Paluto42/SpriteEvo/tree/main) could not be opened during planning, so these findings come from the installed Workshop release.

## Local mod layout

This project root is the installed mod folder. [`About/About.xml`](About/About.xml) registers **Blue Archive Spine Animation** with package ID `BlueArchive.SpineAnimation`. [`LoadFolders.xml`](LoadFolders.xml) selects `1.7/` for game content.

| Folder | Purpose |
| --- | --- |
| `1.7/Defs/` | SpriteEvo definitions and outfit mappings |
| `1.7/Assets/Spine/` | In-game skeleton exports, atlases and atlas textures |
| `1.7/Patches/` | XML patches if the integration needs them |
| `1.7/Assemblies/` | Compiled mod DLLs |
| `Source/` | C# source for the apparel adapter if needed |
| `design/` | Character references, review files, and the design workflow |

## Shiroko uniform pilot

Shiroko's regular uniform is the equipment trigger. The cosplay mod defines `Shiroko_uniform` in `Defs/ThingDef/Apparel.xml` and `Shiroko_headgear` separately in `Defs/ThingDef/Headgear.xml`.

- Equipping `Shiroko_uniform` makes an eligible pawn play the approved 2.8-second idle or the 0.7-second walk on the map. Headgear and weapons are optional. The adapter blends between the clips when the pawn starts and stops. SpriteEvo mirrors the mesh for west, and the adapter retains the last east or west facing when the pawn turns north or south. [Production idle and walk source](design/Shiroko/build/shiroko.spine.json)
- A drafted uniform wearer equipped with a ranged weapon plays the approved drafted walk while moving and returns to the drafted idle with a brief ear flick when stopped. South and north use their own facing assets, and west mirrors east. The equipped graphic fits between the two hand anchors in both clips. White Fang 465 has calibrated source anchors. [Production uniform rig assets](design/Shiroko/build/Draft/)
- Carry, aim, and recoil use the same uniform render node as idle and walk. The game target angle drives the gun and both arms. The north aim draws the gun behind the body, and the projectile's visual path starts at the fitted muzzle. [Uniform rig definition](1.7/Defs/ShirokoDraftIdle.xml) · [Projectile rendering](Source/ShirokoProjectileVisual.cs)
- Apparel changes and map spawns update eligibility. RimWorld's draw-list rebuild filters out the original character model while the uniform is worn. A draw without a supported pose can be blank. Removing the uniform restores the pawn's usual appearance. [Map rendering](Source/ShirokoMapRendering.cs)
- If NL Facial Animation is enabled, the [compatibility patch](Source/FacialAnimationCompatibility.cs) suppresses its face nodes and draw check while Shiroko's rig is attached to a uniform wearer. Removing the uniform rebuilds normal graphics and lets NL draw again.
- The build script rebuilds the DLL from PowerShell 7.6 using the installed game and Workshop assemblies, then copies the approved Spine files into `1.7/Assets/Spine/Shiroko/`. [Build script](Source/Build.ps1)

## In-game verification

Test on a map with the add-on, Harmony, SpriteEvo, and the cosplay mod enabled. Equip a human pawn with the Shiroko uniform and watch the idle. Walk west and then north, stop, and check the left-facing pose and the transition back to idle. Walk east and then south to check the right-facing equivalent. Equip White Fang 465, draft the pawn, and walk and stop in each of the four directions. Check that the gun follows both hands in both clips, draws behind the body from the back, and appears once. Watch one full drafted idle cycle after stopping to see the ear flick. Swap to another ranged weapon, then undraft and remove the uniform.

## Pilot acceptance checks

| Scenario | Expected behavior |
| --- | --- |
| Pawn puts on `Shiroko_uniform` | Shiroko's idle appears on that pawn on the map and loops cleanly. |
| Pawn walks and stops | The Spine walk plays while moving and blends back to idle. |
| Drafted uniform wearer switches from a knife to a longsword | The guard and swing change from one hand to two. Both hands follow the hilt and the lead leg stays straight in the two-handed stance. |
| Melee wearer faces west, then north or south | West mirrors east, and north and south keep the last horizontal facing through the strike and recovery. |
| Pawn changes to north or south | The walk and idle reuse the last east or west facing. |
| Drafted pawn with a ranged weapon stops | The drafted hold faces the pawn's actual direction, with west mirrored from east. The equipped graphic follows the two hand anchors. |
| Drafted pawn with a ranged weapon moves | The drafted walk keeps the equipped graphic in both hands, then blends back to the drafted idle when the pawn stops. |
| Pawn drops, removes or replaces the uniform | The add-on's animation ends as soon as the apparel changes. |
| Pawn wears only `Shiroko_headgear`, or wears unrelated apparel | The pawn keeps its normal rendering. |
| Existing save loads with the uniform already worn | The animation activates when the pawn loads onto the map. |
| Two pawns both wear the uniform | Each pawn has its own playback state, and removing one uniform affects only its wearer. |
| Pawn aims and shoots | The gun and both arms follow the target angle. Recoil plays per shot, and the projectile graphic leaves the muzzle. |
| Pawn enters a state without a supported pose | The character model can be blank while the uniform is worn. |
