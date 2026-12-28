# Character sprite design workflow

Use this workflow for new designs and animations on both new and existing characters in Blue Archive Spine Animation. Shiroko’s [production rig](Shiroko/build/) is the current build example. The approved sprite and review clips are kept locally beside the [Kal’tsit motion reference](<Kal'tsit/references/Kal'tsit.webm>).

## Preview and approval required before implementation

1. Create a versioned still for every new design and a playable MP4 for every new animation. Keep editable work in the character's `working/` folder and review files in `previews/`.
2. Show the preview to the user in chat and **wait for explicit approval of that version**. Approval of a character design does not cover later animations.
3. If the user requests revisions, preserve the previous preview, show the revised version, and wait for approval again.
4. After approval, record the approved filename in the character's README and implement only that version. Until then, leave production code, `build/` exports, and installed game files unchanged.

## 1. Set up the character folder

Create `design/<character name>/` and add a `README.md` with the outfit variant, apparel `ThingDef`, approved camera direction, and reference sources. Use the character's ordinary name so later revisions go in the same place.

| Path | What goes there |
| --- | --- |
| `build/` | Approved Spine skeletons, atlas files, and texture pages consumed by the mod build |
| `references/` | Character sheets, local costume layers and motion studies, with source links or Workshop IDs in the README |
| `previews/static/` | Versioned stills for design review |
| `previews/animation/` | Versioned idle or motion clips for review |
| `approved/` | The selected still and the record of approved preview filenames |
| `working/` | Editable artwork, separate layers, composition files, and Spine timeline or rig files worth keeping |

Git tracks `build/` and `references/` within each character folder. The design notes, rejected studies, and review media are local. Links to Shiroko's previews and working files refer to that local library. A fresh checkout builds from the committed production files.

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
6. **Record the approved version.** Once the user approves a clip, link its versioned preview in the character README together with the setup still, reference timestamps, and editable rig. Keep the clip in `previews/animation/`.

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

Set each character's in-game model to **115% of its calibrated base size**. In the character's `SpriteEvo.SpineSkeletonDef` under `1.7/Defs/`, multiply both components of `meshRender.drawSize` by `1.15` once so the proportions stay the same. For Shiroko's baseline of `(1, 1)`, set this inside `<meshRender>`. [Shiroko’s uniform rig definition](../1.7/Defs/ShirokoDraftIdle.xml)

```xml
<drawSize>(1.15, 1.15)</drawSize>
```

Restart RimWorld and check the size and foot placement during idle and walk at normal map zoom. Use `meshRender.drawOffset` to adjust the model's placement if the soles need realignment.

### Facing

- For a character using one three-quarter view in every clip, set SpriteEvo's `flipMode` to `KeepHorizontal`. East uses the authored view, west mirrors it, and north and south retain the last horizontal facing. When the same rig also has front and back combat assets, use `WestOnly` for combat and save the last east or west facing in the pawn adapter for regular `Idle` and `Walk`, as Shiroko does. A fresh rig starts with the setup facing. Set `ignoreBodyRotation` for the flat sprite and sync the skeleton facing when the pawn rotates. [Shiroko’s uniform rig definition](../1.7/Defs/ShirokoDraftIdle.xml) · [Facing update](../Source/ShirokoIdle.cs)
- Check west → north and east → south, then stop after each turn. The sprite should retain the horizontal facing as it blends back into idle. Check the mirror at contact and swing poses so the whole rig, including accessories, follows the facing.

### NL Facial Animation

- Use the MIS Framework suppression pattern when the Spine sprite supplies its own face. With `nals.facialanimation` active, suppress both the NL face nodes from `DrawFaceGraphicsComp.CompRenderNodes` and the draw decision from `FAHelper.ShouldDrawPawn`. Resolve the hooks conditionally so the same mod build works with and without NL. [Shiroko’s compatibility patch](../Source/FacialAnimationCompatibility.cs)
- Suppress NL only while the character's own Spine rig is attached to that pawn. Check that the Spine face and blink draw cleanly and that removing the uniform restores NL facial rendering. Check an unrelated pawn while the rig is attached to confirm the scope.

## 7. Integrate only after the user approves the preview

Use the existing apparel definition as the trigger. Attach one body rig while the uniform is worn and select its approved clips as the pawn changes state. After approval, promote changed exports to the character's `build/` directory. With Shiroko, run `node Source/PackDraft.cjs --promote` from the mod root when the local approved combat exports change. The script combines the regular and combat clips and strips preview-only skins and attachment keys. [Promotion script](../Source/PackDraft.cjs)

Run `pwsh -NoProfile -File Source/Build.ps1` to compile the adapter and copy the committed production assets into `1.7/Assets/Spine/Shiroko/`. This is the only build command needed when using the committed exports. [Build script](../Source/Build.ps1)

Select the looping `Walk` clip when the pawn starts moving and blend back to `Idle` when it stops. Switch on movement changes so the loop can play through. Shiroko uses RimWorld's `MovingNow` state and a 0.14-second Spine mix on the same body rig. [Movement adapter](../Source/ShirokoIdle.cs)

On a test map, verify equip and removal, a save with the uniform already worn, multiple wearers, and directional alignment. Check that an unsupported pose can leave the model blank and that normal rendering returns after outfit removal. Follow the release scope and acceptance checks in [PLAN.md](../PLAN.md).

### Keep weapon adjustments specific to the outfit

Apply melee and ranged weapon adjustments only to pawns wearing the matching outfit. For Shiroko, check `Shiroko_uniform` before changing the grip, angle, carry pose, aim, recoil, swing, or projectile visuals. Suppress the vanilla weapon draw only when the active outfit rig has fitted that pawn's current weapon. Clear the custom pose and restore normal rendering when the outfit comes off. Leave shared weapon definitions, textures, stats, and combat mechanics unchanged. [Outfit and weapon checks](../Source/ShirokoIdle.cs) · [Projectile visuals](../Source/ShirokoProjectileVisual.cs)

Verify with two pawns using the same weapon type, one wearing the outfit and one without it. Compare melee guard and swing, then ranged carry, aim, and fire. The second pawn must retain vanilla behavior throughout. Remove the outfit from the first pawn and repeat the checks to confirm normal rendering returns.

## 8. Design, review, and integrate a drafted weapon hold

1. **Block the carry pose from the reference.** Keep the stock high and the fore-end sloping down across the body. Place the higher grip near the chest. Put the lower hand underneath the fore-end and show the curled fingers on its visible side. Draw the wrists into the cuffs and keep the elbows consistent with those hand positions. On Shiroko, the [approved front hold](Shiroko/previews/animation/shiroko-drafted-hold-south-v5.mp4) is the pose reference for the other facings.
2. **Carry the same grip through all views.** Author a true front, a true back, and a right-facing three-quarter pose. Mirror the right-facing art and animation for left. From the back, the stock and support sleeve trade screen sides and the torso covers the central section of the weapon and hands. Reuse the front pose's finger artwork where it fits the side projection. Put the support palm behind the prop and the curled fingers in front. Preserve a continuous layer of clothing under the weapon so other equipped graphics can expose that area.
3. **Rig and preview the hold.** In Spine 4.2, give the carry pose its own looping `DraftIdle`, with distinct `draft-grip` and `draft-support` bones and the `held-weapon` slot at the appropriate depth. The weapon and hands should follow the same breathing motion while the soles stay planted. Use a preview-only skin for the gray prop and render all facings. Check the cuffs, finger overlaps, and loop closure in the runtime. Keep versioned previews and obtain approval before packaging. [Shiroko’s north and south rigs](Shiroko/working/combat-directional/README.md) · [Shiroko’s side rig](Shiroko/working/combat-preview/README.md)
4. **Fit the equipped graphic between the two anchors.** Mark the grip and support points in normalized texture coordinates measured from the top-left. Add a `ShirokoWeaponGripDef` for an item that needs exact placement. Shiroko's White Fang uses a calibrated profile in the drafted-idle XML. For a gun without a profile, estimate the two points from its visible alpha bounds. Use the length and angle of the two point pairs to scale and rotate the graphic uniformly, then align the primary grip. Insert the graphic into `held-weapon` so it inherits the pawn's scale and draws at the intended depth. The north pose fits the graphic from behind, and Spine mirrors the entire east rig for west. [Weapon fitting code](../Source/ShirokoDraftWeapon.cs) · [Shiroko’s drafted-idle definitions](../1.7/Defs/ShirokoDraftIdle.xml)
5. **Select the drafted clips on one rig.** Assign the south asset as the preset's default, the back asset to north, and the same side asset to east and west with `WestOnly`. For eligible drafted ranged-weapon wearers, select `DraftWalk` while `MovingNow` is true and `DraftIdle` when it becomes false. Keep the same rig attached from carry through aim, fire, and the return to carry. Shiroko uses a 0.12-second mix between the drafted idle and walk. Scope the duplicate carried-weapon suppression and NL Facial Animation compatibility to pawns that use the rig. [Shiroko’s combat preset](../1.7/Defs/ShirokoDraftIdle.xml) · [Pawn adapter](../Source/ShirokoIdle.cs)
6. **Verify locally before the map test.** Sample a complete `DraftIdle` and `DraftWalk` plus the idle → walk → idle transition in the installed Spine runtime. Compare both fitted weapon contacts to the hand anchors on every sample. Verify loop closure, weapon orientation and draw order, and the ear flick settling before the next cycle. In RimWorld, draft a uniform wearer with White Fang 465, walk and stop in each facing, and watch a complete idle cycle after stopping. Check a second ranged weapon, undrafting, and removing the uniform. When the user reserves the in-game test, leave those checks to them.

### Equipped weapon orientation

Shiroko's front drafted pose showed the equipped gun upside down in RimWorld even though the offline hand-anchor checks passed. The fix sets `v = 1` and `v2 = 0` on the runtime weapon `AtlasRegion`, reversing only the vertical texture sampling. The grip profile still uses normalized coordinates from the source image's top-left, and the fitted quad still follows the same two Spine bones. The user confirmed the fix in RimWorld. [Weapon attachment code](../Source/ShirokoDraftWeapon.cs)

For a future character that uses this attachment code, reuse the same vertical mapping. If the weapon appears inverted, compare the top and bottom of the equipped sprite in-game and check the two hand contacts separately. Keep the correction in the equipped texture UVs so it applies across facings and stays independent of west mirroring. Rebuild with `pwsh -File Source/Build.ps1` and restart RimWorld after changing the adapter. To test each facing, draft a uniform wearer with a ranged weapon in a clear area, move in the desired direction, and let the pawn stop. Check the upright graphic, stock and tip placement, hand contact, and draw order during both clips.

### Drafted walk and idle ear flick

1. **Reuse the walk timing and the drafted grip.** Shiroko’s `DraftWalk` uses the approved 0.7-second, two-step cycle. On the side rig, reuse the hip and leg tracks from `Walk` and keep the upper arms, hands, and weapon in the approved drafted pose. On the front and back rigs, weight the hips, knees, and feet for depth-projected steps. Use the same body mesh for both drafted clips so the feet blend into the stop. West mirrors the whole east rig, including the weapon.
2. **Animate the ears in drafted idle.** Key a brief, staggered flick and rebound with both ear bones at rest at the loop endpoints. In Shiroko’s 1.6-second `DraftIdle`, the first ear peaks at about 1.22 seconds and the second at 1.28 seconds. The side view uses its existing ear bones. The front and back use local mesh weights that taper into the head and keep the halo isolated. Key the ear bones at rest in `DraftWalk` so an interrupted idle flick settles through the walk blend.
3. **Render the two clips locally.** Use the local working rig to render both clips with the fitted preview weapon. Review the front, back, right, and mirrored left views. Preserve the approved MP4 and obtain approval before promoting a revised walk. For Shiroko the review clips are `shiroko-drafted-walk-v1.mp4` and `shiroko-drafted-idle-ear-flick-v1.mp4` under `design/Shiroko/previews/animation/`.
4. **Keep both clips in the production rig.** Export `DraftIdle` and `DraftWalk` with the approved uniform clips. Promote and install them together using the integration step above. [Draft packaging script](../Source/PackDraft.cjs)

To regenerate Shiroko's previews from the local working files, run `node design/Shiroko/working/draft-walk/build.cjs` for walk or add `--idle` for idle. The user confirmed the drafted walk and ear flick in RimWorld.

### One-handed melee

1. **Block the hold, strike, and recovery together.** Shiroko's blade starts angled up from the waist. Her free hand stays separate and tucks behind the torso with its sleeve during the forward strike. Seat the wrist inside the cuff. Keep the skirt, satchel, and shoes on their own stable layers so the sleeve and leg motion does not pull the costume out of shape. [Approved v5 preview](Shiroko/previews/animation/shiroko-one-handed-melee-v5.mp4) · [Editable review rig](Shiroko/working/melee-review-v5/pose-review.cjs)
2. **Fit the equipped weapon to the near hand.** Keep the review prop in the local preview and use the near-hand grip and length guide in the installed rig. The same three-quarter clips are available on every facing asset. West mirrors east, and north and south retain the last horizontal facing through guard, strike, and recovery. [Weapon fitting](../Source/ShirokoDraftWeapon.cs) · [Facing and clip selection](../Source/ShirokoIdle.cs)
3. **Promote after approval.** Run `node design/Shiroko/working/melee-review-v5/pose-review.cjs` and `pwsh -File design/Shiroko/working/melee-review-v5/render-review.ps1 -ForGame` before `node Source/PackDraft.cjs --promote`. Promotion splits the review into `MeleeIdle` and `MeleeSwing`, removes the review sword, and shares the repaired satchel with the side-facing aim and firing clips. Run `node Source/PackDraft.cjs` to install an asset-only update. Rebuild with `Source/Build.ps1` when the C# adapter changes. [Draft packaging](../Source/PackDraft.cjs)
4. **Verify the stance handoff.** Draft a uniform wearer with a melee weapon and check the stationary guard, strike, and return to guard. Repeat facing west, then turn north or south. Check the single weapon draw, the far hand passing behind the body, and the return from melee to ordinary movement. Check ranged aim and fire after switching weapons.


#### Melee weapon pointing down

Core melee sprites have the handle on the left and the tip on the right. RimWorld uses `equippedAngleOffset` for its own draw pose. Treating that value as the sprite's orientation turned the approved 21° guard into a −44° blade angle on a sword with a −65° offset. Fit the weapon along the horizontal centerline of its visible bounds, with the grip at 18% and the second anchor at 82%. Let `melee-grip` and `melee-length` set the direction throughout the guard, strike, and recovery. Mirror the entire pose together.

After rebuilding the DLL, run the [local melee angle check](Shiroko/working/melee-angle/check-melee.ps1). It passes a horizontal test texture through the installed weapon adapter with offsets of −65°, −25°, and 0°. Check that the handle stays in the fist and the blade follows the length guide on every frame. A preview prop alone skips the equipped weapon adapter and can hide this error.

### Two-handed melee

1. **Use the approved v2 guard and swing.** The near hand grips just below the crossguard. The far hand grips nearer the pommel. Keep both hands on the same rigid hilt while the sleeves follow the wrists. The far sleeve stays behind the torso and both sets of fingers draw over the handle. The near sleeve passes in front of the scarf during extension. [Approved preview](Shiroko/previews/animation/shiroko-two-handed-melee-v2.mp4) · [Motion reference](<../references/twohand/2026-12-28 11-21-51.mp4>)
2. **Keep the lead leg straight.** The first preview bent the front knee and retained wrist and torso weights on the leg. In v2 the lead leg follows the straight hip-to-ankle line, with the calf centered on the shin. Keep the front shoe and rear toe planted as the rear heel rises. Check the knee in guard, extension, and recovery on both sides. [Editable v2 rig](Shiroko/working/twohand-review-v2/guard.cjs)
3. **Fit the actual weapon to both fists.** Shiroko uses the two-handed clips for the long weapons listed in the [README](../README.md) and melee weapons tagged `LongSword`, `Spear`, `TwoHanded`, or `TwoHandedMelee`. Other melee items keep the one-handed clips. For horizontal weapon art, the primary grip sits at 17% of the visible width and the support grip sits 73/788 of that width closer to the pommel. Fit those points to `twohand-grip` and its child `twohand-support-grip`. The animated grip supplies the entire rotation. [Weapon selection and fitting](../Source/ShirokoDraftWeapon.cs)
4. **Promote and verify.** Regenerate the local review with `node design/Shiroko/working/twohand-review-v2/guard.cjs` and `pwsh -File design/Shiroko/working/twohand-review-v2/render.ps1` when needed. Promotion requires both approved melee exports. Run `node Source/PackDraft.cjs --promote`, then `pwsh -File Source/Build.ps1`. The packer removes the prop and splits the 60 Hz timeline at frame 110 into `TwoHandedMeleeIdle` and `TwoHandedMeleeSwing`, ending at frame 216. Run the [local installed-rig check](Shiroko/working/twohand-review-v2/check-installed.ps1). Compare the v2 body and grip positions, switch between a knife, longsword, spear and gun, then check the actual equipped art in RimWorld. West mirrors east. Test north and south after facing each horizontal direction.

### Shiroko disappears during a melee sidearm swap

The primary slot can contain the gun or be empty when the melee attack draws. The old renderer required a visible primary melee weapon and a successful graphic fit before it would play the body clip. A busy attack stance also blocked ordinary idle, so the wearer could disappear.

Use the melee verb or job to identify the weapon, and retain the item reported by the attack through its swing. Check the combat re-equip target and current melee primary when the attack source is missing. Play the approved one- or two-handed motion independently of the weapon graphic. If no weapon can be identified, use the one-handed motion. Retry missing graphics and suppress the vanilla primary draw only while the outfit has a fitted replacement. Clear the attack on recovery, ranged fire, or outfit removal. [Melee selection](../Source/ShirokoMeleeAttack.cs) · [Weapon notifications and rendering](../Source/ShirokoIdle.cs)

Run the [local sidearm check](Shiroko/working/sidearm-fix/check-sidearm.ps1) after rebuilding. On the map, start with a rifle, attack with a knife and then a longsword as sidearms, and resume shooting. Check the swap during gun cooldown, the first swing, and the return to ranged carry. Verify one visible body and one weapon throughout, including on a pawn without the uniform.

## 9. Design, review, and integrate Aim and Shoot

1. **Block raised, level, and lowered aim poses from the character's references.** Use the east view to establish the two-handed grip and give both arms enough reach for a clear silhouette. As the gun points up, raise both arms visibly through the shoulders and elbows. As it points down, lower both arms with it. Check the wrist and cuff connection at each extreme, and allow the sleeves to stretch as needed. In Shiroko's raised side pose, the gun draws **in front of the face**. Show the sweep and recoil in a versioned preview and get approval before putting the animation in RimWorld. [Shiroko’s approved v4 preview](Shiroko/previews/animation/shiroko-aim-shoot-v4.mp4)
2. **Share the side aim pose across east, west, and south.** Author east and mirror the entire pose for west, including the gun and both arms. For south, reuse the side aim pose and let the game angle point the weapon down. Give north its own back-facing pose. Put the north `held-weapon` slot **behind the body and head**. Check that the sprite covers the normal-length weapon and that a long barrel can extend above the hair. Fit the equipped graphic so the amount visible comes from its length beyond the support hand. [Shiroko’s combat preset](../1.7/Defs/ShirokoDraftIdle.xml) · [Equipped weapon fit](../Source/ShirokoDraftWeapon.cs)
3. **Drive the weapon and both arms from one game angle.** Use the active ranged stance's focus target. Compute RimWorld's flat angle from the pawn and target draw positions, or use the center of the target cell. Honor the verb's `AimAngleOverride` when it supplies one. Convert that angle into the rig's local facing, accounting for the mirror. Shiroko samples an `AimPitch` timeline by angle to position the torso, shoulders, and grip. The adapter corrects for torso lean and the equipped texture's grip axis so the gun stays on the target angle. It fits the graphic between `weapon-grip` and `weapon-support`, then solves each side-rig shoulder and elbow chain to meet the wrist marker attached to its own hand mount. Recompute both arms when the angle or recoil changes so both cuffs meet the hands throughout the motion. [Target-angle adapter](../Source/ShirokoIdle.cs) · [Live aim and arm solve](../Source/ShirokoAimPose.cs)
4. **Play recoil on successful weapon use.** Run `Aim` during the matching ranged stance. Shiroko records the gun and tick from RimWorld's successful `Notify_UsedWeapon` event, including shots fired by a sidearm. Sample `Shoot` for that gun only. Each shot in a burst restarts the recoil. Apply the shot motion to the current aim angle and refit both arms. When recoil ends, return to aim if the ranged stance is still active, or resume the applicable idle or walk. Suppress the duplicate vanilla gun draw only while the custom attachment is fitted. [Aim state and draw hooks](../Source/ShirokoIdle.cs)
5. **Promote the approved export and verify the installed assets.** Package `Aim`, `Shoot`, and `AimPitch` together with the approved drafted clips. Keep the fitted review gun and preview flash in the review files. Shiroko's promotion step adds the hand-side and sleeve-side wrist markers to the side rig and strips the preview skin and attachment keys. Sample the production rig across steep up and down angles, all four facings, and several shot times. Check both hand contacts, west mirroring, the raised gun in front of the face, the north layer with short and long weapons, and the return to drafted idle or walk. Leave the map test to the user when requested. [Promotion script](../Source/PackDraft.cjs) · [Build script](../Source/Build.ps1)

To regenerate Shiroko's local aim preview and editable export, run `node design/Shiroko/working/aim-shoot/build.cjs` from the mod root. The combined promotion uses the approved aim and drafted exports. Shiroko's pose references cover the raised and lowered silhouettes from multiple angles. [Raised view 1](../references/shootUp01.jpg) · [Raised view 2](../references/shoot_up.jpg) · [Raised view 3](../references/shootup02.jpg) · [Raised view 4](../references/shootup03.jpg) · [Lowered view](../references/pointdown01.jpg)

### Ranged sidearms and missing weapon graphics

During a swap, the primary slot can be empty or already hold another weapon. Reading only that slot could select the wrong gun, skip recoil, or leave Shiroko without a body clip during a busy stance.

Use the active verb's equipment for aim. Check the attack job and Simple Sidearms' combat re-equip target when needed. Keep the gun that fired through its 21 ticks of recoil, even if the previous gun's cooldown is still visible. A new warmup can take over. Apply a custom muzzle position only when the launch weapon matches the fitted gun. [Ranged selection](../Source/ShirokoRangedAttack.cs) · [Draw and notification hooks](../Source/ShirokoIdle.cs)

If the gun graphic is unavailable, clear the old gun from both weapon slots and keep the approved aim and recoil poses visible. Retry the graphic every 15 ticks while needed. Without a fitted replacement, leave RimWorld's equipment draw available. Keep all overrides scoped to the Shiroko uniform. [Aim modifier](../Source/ShirokoAimPose.cs)

Run the [local ranged sidearm check](Shiroko/working/sidearm-fix/check-ranged.ps1) after rebuilding. On the map, fire a pistol sidearm with a rifle and then a melee weapon as primary. Check the first shot, bursts, the return to carry, and a switch back to melee. Verify one body, one gun, and recoil on the firing weapon. Repeat with a pawn without the uniform to verify vanilla behavior.

### Shooting flicker

Shiroko's in-game recording showed the entire original RimWorld pawn replacing the Spine sprite several times during one attack. Earlier changes covered two possible handoffs. Changes in stance or native animation could make the original render check give up the draw, and switching between the old aim and carry definitions rebuilt SpriteEvo's render host. The recorded flicker persisted after those changes, so the final fix also checked the pawn's actual draw requests. [Pawn adapter](../Source/ShirokoIdle.cs)

Keep the aim rig active for the full recoil clip after a successful shot with the same weapon. Use the game target angle whenever the ranged stance supplies it, and use the last valid angle if the stance briefly drops. Shiroko uses a 21-tick recoil window that restarts on each shot. While the custom aim rig owns the draw, block native `PawnRenderer.SetAnimation` requests and use SpriteEvo's `AllVanilla` setting to skip the original body layers. Suppress both the stock aimed and carried weapon draws only while the equipped attachment is fitted. [Render hooks](../Source/ShirokoIdle.cs) · [Aim preset](../1.7/Defs/ShirokoDraftIdle.xml)

If a drafted pawn is still holding the same ranged weapon between combat stances, use `DraftIdle` or `DraftWalk` so the brief gap stays on the Spine rig. Check for mods that draw extra hands after the pawn itself has been drawn. Shiroko's optional Show Me Your Hands patch skips that separate pass while the pawn wears her uniform. [Drafted fallback](../Source/ShirokoIdle.cs) · [Hand rendering compatibility](../Source/HandRenderingCompatibility.cs)

Check for skeleton replacement when a pawn changes poses. Shiroko's earlier setup switched skeleton definitions at stance changes and rebuilt SpriteEvo's render host. The current preset attaches one body rig while the uniform is worn. Each facing asset contains the approved idle, walk, carry, aim, and shoot clips. The packer adds the regular body slots and reuses the existing texture regions. Animation tracks switch the visible art, and the pose modifier fits the equipped gun in carry and aim. For ordinary idle and walk the rig retains the last horizontal facing toward north or south. The south combat asset combines front carry and side aim, and west mirrors east. Unsupported draws can be blank. [Asset packing](../Source/PackDraft.cjs) · [Pose selection](../Source/ShirokoIdle.cs)

#### Keep vanilla suppression in the draw-list rebuild

1. **Keep one Spine render node for the uniform.** Select the clip before the render tree initializes. Change the clip and pose modifier on the existing rig as the pawn walks, drafts, aims, or shoots. Keep the live map draw in `PawnRenderer.ParallelGetPreRenderResults` while the uniform is worn so RimWorld cannot reuse an earlier pawn image. [Pose selection](../Source/ShirokoIdle.cs) · [Live render hook](../Source/ShirokoMapRendering.cs)
2. **Hide the vanilla model when the draw list is built.** Keep SpriteEvo's `AllVanilla` setting on the uniform rig. In `PawnRenderTree.ParallelPreDraw`, wrap the root node's `AppendRequests` call so the filter runs only when RimWorld rebuilds the list. After the root adds its requests, use SpriteEvo's vanilla-node filter and remove other body and head skeleton requests for uniform wearers. Keep the uniform's own Spine request and unrelated requests such as status indicators. Apply the filter even when there is no supported Spine pose so the model can stay blank. [Uniform rig definition](../1.7/Defs/ShirokoDraftIdle.xml) · [Draw-request filter](../Source/ShirokoMapRendering.cs)
3. **Reuse the filtered list between rebuilds.** Outfit changes invalidate the render tree. Request a recache when the uniform's Spine visibility changes, such as when entering or leaving an unsupported pose. [Visibility update](../Source/ShirokoIdle.cs)
4. **Verify in-game transitions.** Check regular and drafted movement, aim and recoil, the return to idle, an unsupported pose, and appearance after removing the outfit. [Current render hooks](../Source/ShirokoMapRendering.cs)

Shiroko's temporary recovery inspected both render passes, forced a rebuild for missing or mixed requests, retried on the draw thread, and logged failures after shooting. The single-rig build with filtering at draw-list creation replaced that recovery. Offline checks verified list reuse and outfit-scoped suppression. The user confirmed the optimized build in RimWorld.

### Legs crossing when firing after a stop

Shiroko could enter `Aim` while `DraftWalk` was still blending into `DraftIdle`. At that point the thighs, shins, and feet could still have the translations, rotations, and scales from a partially completed step. Spine's setup blend writes only the channels keyed by the sampled clip. The previous `Aim` and `Shoot` exports left those leg channels unkeyed, so the feet could stay in the interrupted stride during recoil. The visible distortion depended on the phase at which the pawn stopped. [Aim pose sampling](../Source/ShirokoAimPose.cs)

During promotion, find the thigh, shin, and foot bones keyed by `DraftWalk`, including the root-weighted side chains and the north walk bones. On both `Aim` and `Shoot`, fill missing translation and rotation channels with zero setup offsets and missing scale channels with unit multipliers. Keep any authored firing keys. The south asset takes the corrected side clips, and west mirrors east. Promote and install the regenerated draft assets, then restart RimWorld to reload them. [Planted firing keys](../Source/PackDraft.cjs)

Compare leg and shoe vertices from a standing aim and shot with those from several phases of drafted walking. Include a shot that interrupts the walk-to-idle blend after one tick, a direct walk-to-aim transition, multiple recoil times, and the return to aim. The installed-runtime check reproduced the larger leg displacement on east and mirrored west during the stop blend. After promotion, every sampled firing pose matched the corresponding standing sample across all four facings. [Walk-to-fire check](Shiroko/working/firing-stance-fix/check-walk-to-fire.ps1)

### Projectile visual alignment

Moving the fitted gun sprite through the Spine pose left RimWorld drawing the projectile from its pawn-centered launch point. Record a `muzzle` point in the equipped weapon's `ShirokoWeaponGripDef` using normalized coordinates measured from the top-left of the texture, just like `grip` and `support`. If a profile lacks a muzzle point, the attachment code estimates it from the visible edge of the texture when readable. Set the `weapon-tip` bone from the fitted weapon mesh after updating the pose. At launch, read that bone's map position through SpriteEvo so the muzzle follows the current aim, facing, mirror, and draw scale. [Weapon fit](../Source/ShirokoDraftWeapon.cs) · [White Fang profile](../1.7/Defs/ShirokoDraftIdle.xml)

Apply the offset and rotation only while drawing the projectile. The visual path starts at the muzzle and rejoins RimWorld's original destination as the flight progresses. The game still handles hit detection and damage. Use the standard projectile draw if the muzzle cannot be resolved or the destination lies too close for a forward visual path. [Projectile draw hooks](../Source/ShirokoProjectileVisual.cs)

Verify single shots and bursts in all four facings. Watch the first shot, the gaps between shots, and the return to carry. Check that the pawn and gun each draw once, and that the projectile starts at the muzzle and reaches the expected impact point. Include a second weapon to check the automatic muzzle estimate.
