# Character sprite design workflow

Use this workflow when designing another cosplay pawn for Blue Archive Spine Animation. Shiroko’s [production rig](Shiroko/build/) is the current build example. The approved sprite and review clips are kept locally beside the [Kal’tsit motion reference](<Kal'tsit/references/Kal'tsit.webm>).

## 1. Set up the character folder

Create `design/<character name>/` and add a `README.md` with the outfit variant, apparel `ThingDef`, approved camera direction, and reference sources. Use the character's ordinary name so later revisions go in the same place.

| Path | What goes there |
| --- | --- |
| `build/` | Approved Spine skeletons, atlas files, and texture pages consumed by the mod build |
| `references/` | Character sheets, local costume layers and motion studies, with source links or Workshop IDs in the README |
| `previews/static/` | Versioned stills for design review |
| `previews/animation/` | Versioned idle or motion clips for review |
| `approved/` | The selected still and any separately approved animation preview |
| `working/` | Editable artwork, separate layers, composition files, and Spine timeline or rig files worth keeping |

Git tracks `build/` and `references/` within each character folder. Keep the local design notes, rejected studies, and review media for iteration. The Shiroko build copies the selected files from `design/Shiroko/build/` into `1.7/Assets/Spine/Shiroko/` after compiling the adapter. A fresh checkout can build without the review library.

Gather front, back, expression, and three-quarter views where available. Check the installed cosplay mod for the worn uniform, hair, headgear, halo, and directional texture variations. Record which files are used directly, which are style references, and where a source is unknown. Use artwork cleared for the intended use and draw new assets as needed. Keep this library outside the game content load folder.

## 2. Choose a pose from the motion reference

1. Review the saved video at a few points across the idle. Pick a stable frame where the face, hands, and both feet are visible. Record the video filename, timestamp, and why it works as a setup pose.
2. Write down the facing, gaze, weight-bearing leg, depth of each foot, arm positions, and which side of the head and body is nearer the camera. Record the clothing and hair motion separately from the held pose.
3. Build the target character's sprite from their own design references and cleared costume layers. Use the recorded stance and camera angle to place the head, torso, arms, knees, and shoes in perspective. The target character's reference sheets supply the expression, colors, outfit details, and accessories.
4. Record the setup-pose timestamp and the motion timestamps separately. The setup frame defines the stance, and the motion notes describe how the character leaves and returns to that stance.

For an Arknights-style standing idle, the default reference is [Kal’tsit at 0:00](<Kal'tsit/references/Kal'tsit.webm>). She faces screen right in a compact three-quarter view, with one foot set behind the other and her weight held through the pose. Shiroko's approved design uses that facing and general stance. Her blue eyes, uniform, plaid, sneakers, and halo come from her own design brief. Use another pose when a character's outfit or role calls for it and record the new frame in that character's README.

## 3. Design a still first

1. **Set the facing and gaze.** Start with the face and a readable three-quarter pose. Align the nose, gaze, ears, shoulders, knees, and toes toward the chosen direction. Make the far eye and far limbs read in perspective.
2. **Establish compact proportions.** Use a large head, short body and limbs, and a clear, grounded stance. Check the silhouette at normal RimWorld map zoom. Use a slight depth stagger when it helps the pose read.
3. **Work outward from the face.** Choose the iris color, eye shape, and expression from the character brief. Design the hair and ears for that viewing angle. Check that hair ends and the halo remain distinct against the head and shoulders.
4. **Fit the outfit to the pose.** Check collar and scarf placement, jacket and skirt edges, sleeves and visible hands, knee and ankle alignment, and body-to-clothing overlaps. Assign each decorative detail enough contrast to survive at pawn size. Wrap fabric patterns around folds and pleats.
5. **Seat the shoes under the ankles.** Keep the pair the same physical size with modest foreshortening. Align toes with the facing, preserve the important colors and lace details, and place both soles on the intended ground plane.
6. **Show a transparent PNG.** Use ImageGen for original artwork or targeted edits and compose cleared local layers directly when their exact appearance matters. Review the whole sprite for stray pixels, cropped limbs, wardrobe alignment, readability, and alpha before showing it.

Revise the requested features in a new preview file. Keep the last version easy to compare. The Shiroko review corrected the irises to cyan-blue, matched the sneaker sizes, and aligned the navy checks with the skirt pleats.

Put the selected still in `approved/` after the user approves it. Record the exact approved filename and the working files that produce it. Use that still as the target when building its rig.

## 4. Build and review one Spine idle

1. **Map the motion before keying.** Scrub at least one complete loop of the saved reference. Record when the character is at rest, starts to rise or shift, reaches each peak, and settles. Use the soles or the ground as a fixed point and compare a stable head or torso landmark in both axes. Track each wrist relative to its shoulder to see how much of the arm motion comes from the arm itself. Record the dominant direction, rough amount of movement relative to sprite height, and the limb timing in the character README.
2. **Preserve the setup pose in the rig.** Separate the head, eyelid states, hair, accessories, torso, arms, hands, legs, and shoes as needed. Compare the reassembled layers with the approved still. Use overlapping art or shared mesh weights at joints and folds. Keep each visible animal ear on its own layer and bone, with the root blended into the head. Give loose fabric enough separation from the sleeves to pass behind them cleanly.
3. **Animate the body and arms together.** For the Kal’tsit-style standing idle, keep both soles planted and build the rise and settle through the hips, torso, and head. Keep lateral drift small so the vertical lift reads at pawn zoom. Give the near and far arms their own shoulder, elbow, and wrist motion. Let the shoulders lift first, the elbows open or bend, and the wrists follow a few frames later. Check the range against the reference and let the arms settle naturally with the body. For a different requested reference, use the direction and rhythm recorded for that character.
4. **Time the secondary motion.** Let hair, loose clothing, and accessories follow and settle after the torso. Add a blink where it fits the rhythm. For a character with animal ears, key a brief flick and rebound over a few frames, then return the ears to their resting shape. Stagger the near and far ear peaks when both ears are visible.
5. **Verify the export and show the loop.** Use the installed SpriteEvo runtime when sampling or exporting. Use Spine 4.2 for a new rig unless the artwork or runtime calls for Spine 3.8. Compare the setup, each lift, and the settle at full size and at normal pawn zoom. Verify foot contact and the loop boundary. Check cuffs, elbows, fabric overlaps, ear roots, and patterned clothing through the full cycle. Save the editable rig in `working/` and show a silent MP4 with at least two cycles in `previews/animation/`.
6. **Record the approved version.** Keep revised previews versioned for comparison. Once the user approves a clip, copy it into `approved/` and link it in the character README together with its setup still, reference timestamps, and editable rig.

**Shiroko example.** The reference rises around 0.6 and 2.0 seconds. Her approved 2.8-second loop places the blink between those rises and the staggered ear flicks during the second settle. In the rig’s source coordinates, the head travels about 29 pixels vertically and 1 pixel laterally. The near and far wrists rise about 47 and 42 pixels, respectively, through separate shoulder, elbow, and wrist keys. Use these values to check Shiroko’s rig. Scale the motion for each future sprite using its own proportions and reference.

## 5. Build and review a Spine walk

1. **Start from the approved rig.** Give each leg a hip, knee, and ankle pivot. Keep the sneakers on their own layers and blend the mesh weights under the skirt, around the knees, and at the cuffs. Reuse the existing `Idle` on the same skeleton and add a looping `Walk` clip.
2. **Block two alternating steps in place.** For each foot, key heel contact, the planted pass under the body, toe-off, forward swing, and the next contact. Offset the two feet by half a cycle. During the planted phase, move the foot backward relative to the torso at a steady rate and keep the sole on the ground as it rolls. During the swing, lift the foot and bring it forward. RimWorld supplies the pawn's movement across the map.
3. **Keep the planted leg straight and the swing bend shallow.** Set knee flex from foot lift so the knee extends at contact and through the planted phase, then bends briefly while that foot is airborne. In a two-bone leg solve, use the ankle position and the intended knee angle to fit the projected leg length. Compensate at the foot so the sneaker keeps its size through the step.
4. **Tune stride and timing independently.** For a longer step, move the front and rear foot targets farther apart along the facing direction. Increase that travel before changing knee bend or foot clearance. For a quicker walk, shorten the cycle and keep the foot contacts and swings in the same order. Swing each arm opposite its leg and give the torso and accessories a small follow-through so the steps stay readable at pawn zoom.
5. **Check the full cycle and transitions.** Scrub both contacts and both swing peaks in the Spine runtime. Check planted knees, sole contact, shoe size, crossing legs, and seams under the outfit. Verify matching loop endpoints and smooth `Idle` → `Walk` → `Idle` transitions. Record at least two silent loops facing each way in a versioned MP4. Compare the current preview against the previous pass at normal pawn zoom.

**Shiroko example.** The [v3 walk preview](Shiroko/previews/animation/shiroko-spine-walk-v3.mp4) has a 0.7-second cycle for two steps. Her feet travel about 214 and 204 pixels in source coordinates, about 27% farther than v2. The planted knees stay straight, and the lifted knee peaks at about 51° after reaching about 81° in v2. In the [rig source](Shiroko/working/approved-idle/rig-art.js), `stride` controls horizontal foot travel, `clearance` controls lift, and `swingBend` sets the maximum knee bend. Tune those values for the proportions and pose of each character.

## 6. Set up map size, facing, and facial compatibility

### In-game render size

Set each character's in-game model to **115% of its calibrated base size**. In the character's `SpriteEvo.SpineSkeletonDef` under `1.7/Defs/`, multiply both components of `meshRender.drawSize` by `1.15` once so the proportions stay the same. For Shiroko's baseline of `(1, 1)`, set this inside `<meshRender>`. [Shiroko’s SpriteEvo definition](../1.7/Defs/ShirokoIdle.xml)

```xml
<drawSize>(1.15, 1.15)</drawSize>
```

Restart RimWorld and check the size and foot placement during idle and walk at normal map zoom. Use `meshRender.drawOffset` to adjust the model's placement if the soles need realignment.

### Facing

- For a character with one right-facing three-quarter rig, use the authored pose for east and its horizontal mirror for west. Set SpriteEvo's `flipMode` to `KeepHorizontal` so north and south retain the last east or west facing in both `Idle` and `Walk`. A fresh rig starts with the setup facing. Set `ignoreBodyRotation` for the flat sprite and sync the skeleton facing when the pawn rotates. [Shiroko’s SpriteEvo definition](../1.7/Defs/ShirokoIdle.xml) · [Facing update](../Source/ShirokoIdle.cs)
- Check west → north and east → south, then stop after each turn. The sprite should retain the horizontal facing as it blends back into idle. Check the mirror at contact and swing poses so the whole rig, including accessories, follows the facing.

### NL Facial Animation

- Use the MIS Framework suppression pattern when the Spine sprite supplies its own face. With `nals.facialanimation` active, suppress both the NL face nodes from `DrawFaceGraphicsComp.CompRenderNodes` and the draw decision from `FAHelper.ShouldDrawPawn`. Resolve the hooks conditionally so the same mod build works with and without NL. [Shiroko’s compatibility patch](../Source/FacialAnimationCompatibility.cs)
- Suppress NL only while the character's own Spine rig is attached to that pawn. Check that the Spine face and blink draw cleanly and that removing the uniform restores NL facial rendering. Check an unrelated pawn while the rig is attached to confirm the scope.

## 7. Integrate after the user asks to apply it

Use the existing apparel definition as the trigger. Package the verified skeleton, atlas, textures, and definitions under `1.7/` when ready. Review the planned implementation and acceptance checks in [PLAN.md](../PLAN.md).

Select the looping `Walk` clip when the pawn starts moving and blend back to `Idle` when it stops. Switch on movement changes so the loop can play through. Shiroko uses RimWorld's `MovingNow` state and a 0.14-second Spine mix on the same body rig. [Movement adapter](../Source/ShirokoIdle.cs)

In a separate test map, verify equip and removal, a pawn loading with the uniform already worn, multiple pawns, directional alignment, and restoration of ordinary rendering when the effect ends. Check portrait rendering, downed pawns, and conflicts with an existing animation. Keep evaluation scoped to the visible pawns that need it. Exclude the design library from a Workshop release.

## 8. Design, review, and integrate a drafted weapon hold

1. **Block the carry pose from the reference.** Keep the stock high and the fore-end sloping down across the body. Place the higher grip near the chest. Put the lower hand underneath the fore-end and show the curled fingers on its visible side. Draw the wrists into the cuffs and keep the elbows consistent with those hand positions. On Shiroko, the [approved front hold](Shiroko/previews/animation/shiroko-drafted-hold-south-v5.mp4) is the pose reference for the other facings.
2. **Carry the same grip through all views.** Author a true front, a true back, and a right-facing three-quarter pose. Mirror the right-facing art and animation for left. From the back, the stock and support sleeve trade screen sides and the torso covers the central section of the weapon and hands. Reuse the front pose's finger artwork where it fits the side projection. Put the support palm behind the prop and the curled fingers in front. Preserve a continuous layer of clothing under the weapon so other equipped graphics can expose that area.
3. **Rig and preview the hold.** In Spine 4.2, give the carry pose its own looping `DraftIdle`, with distinct `draft-grip` and `draft-support` bones and the `held-weapon` slot at the appropriate depth. The weapon and hands should follow the same breathing motion while the soles stay planted. Use a preview-only skin for the gray prop and render all facings. Check the cuffs, finger overlaps, and loop closure in the runtime. Keep versioned previews and obtain approval before packaging. [Shiroko’s north and south rigs](Shiroko/working/combat-directional/README.md) · [Shiroko’s side rig](Shiroko/working/combat-preview/README.md)
4. **Fit the equipped graphic between the two anchors.** Mark the grip and support points in normalized texture coordinates measured from the top-left. Add a `ShirokoWeaponGripDef` for an item that needs exact placement. Shiroko's White Fang uses a calibrated profile in the drafted-idle XML. For a gun without a profile, estimate the two points from its visible alpha bounds. Use the length and angle of the two point pairs to scale and rotate the graphic uniformly, then align the primary grip. Use the mirrored graphic orientation for the north view and let Spine mirror the whole side rig for west. Insert the fitted graphic into the `held-weapon` slot so the same 115% pawn scale and depth apply to both the character and weapon. [Weapon fitting code](../Source/ShirokoDraftWeapon.cs) · [Shiroko’s drafted-idle definitions](../1.7/Defs/ShirokoDraftIdle.xml)
5. **Package and select the approved carry.** Export only the approved `DraftIdle` for the draft preset, with the preview skin removed. Assign the front asset as the preset's default, the back asset to north, and the same side asset to east and west with `WestOnly`. Select it for eligible uniform wearers who are drafted, stationary, and holding a ranged weapon. During movement, use the regular walk and its `KeepHorizontal` behavior. Leave RimWorld's aiming and weapon rendering available outside the fitted carry. Scope the duplicate carried-weapon suppression and NL Facial Animation compatibility to pawns that use the rig. Run `node Source/PackDraft.cjs --promote` from the mod root to refresh the production draft files after approving the local exports. Run `pwsh -File Source/Build.ps1` to build the adapter and install the production Spine assets. [Packaging script](../Source/PackDraft.cjs) · [Pawn adapter](../Source/ShirokoIdle.cs)
6. **Verify locally before the map test.** Build the DLL and sample each packaged direction in the installed Spine runtime with both hand anchors. Check that the weapon graphic is submitted at the intended slot depth and the loop closes. In RimWorld, draft a uniform wearer equipped with the character's usual weapon, stop while facing each direction, and check the grip and support hand at map zoom. Try a second gun, movement, undrafting, and removing the uniform. When the user reserves the in-game test, leave those checks to them.
