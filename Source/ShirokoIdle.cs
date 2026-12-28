using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using SpriteEvo;
using UnityEngine;
using Verse;

namespace BlueArchive.SpineAnimation
{
    public sealed class ShirokoIdleWorker : PawnRenderNodeWorker_Skeleton
    {
        public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            return (parms.flags & (PawnRenderFlags.Portrait | PawnRenderFlags.Cache
                | PawnRenderFlags.Statue | PawnRenderFlags.NoBody)) == 0
                && ShirokoIdle.CanDrawOnMap(parms.pawn)
                && base.CanDrawNow(node, parms);
        }
    }

    [StaticConstructorOnStartup]
    internal static class ShirokoIdle
    {
        private const string PackageId = "BlueArchive.SpineAnimation";
        private const string BodyChannel = "body";
        private const string IdleClip = "Idle";
        private const string WalkClip = "Walk";
        private const string DraftClip = "DraftIdle";
        private const string DraftWalkClip = "DraftWalk";
        private const string MeleeIdleClip = "MeleeIdle";
        private const string MeleeSwingClip = "MeleeSwing";
        private const int ShootTicks = 21;
        private static readonly ThingDef Uniform = DefDatabase<ThingDef>.GetNamedSilentFail("Shiroko_uniform");
        private static readonly SpineSkeletonDef LegacyIdleRig = DefDatabase<SpineSkeletonDef>.GetNamedSilentFail("BASA_ShirokoIdle");
        private static readonly SpineSkeletonDef UniformRig = DefDatabase<SpineSkeletonDef>.GetNamedSilentFail("BASA_ShirokoDraftIdle");
        private static readonly ConditionalWeakTable<Pawn, WearerState> UniformWearers = new ConditionalWeakTable<Pawn, WearerState>();
        [ThreadStatic] private static ThingWithComps replacedWeapon;

        private enum CombatDraw { None, Carry, Aim, Melee }

        private sealed class WearerState
        {
            public bool WearingUniform;
            public bool Updating;
            public CompSkeletonPawn Body;
            public SpineSkeletonDef PreviousBody;
            public string PreviousVariant;
            public bool AttachmentFailed;
            public bool AimClipsUnavailable;
            public bool Visible;
            public CombatDraw Draw;
            public bool Aiming => Draw == CombatDraw.Aim;
            public Rot4? LastSyncedRotation;
            public bool LastHorizontalWest;
            public ThingWithComps DraftedItem;
            public ShirokoDraftWeapon DraftWeapon;
            public ShirokoDraftWeapon AppliedDraftWeapon;
            public bool AppliedAimPose;
            public ShirokoAimPose AimPose;
            public ThingWithComps LastAimItem;
            public float LastAimAngle;
            public ThingWithComps LastShotItem;
            public int LastShotTick;
            public ThingWithComps MeleeItem;
            public ShirokoDraftWeapon MeleeWeapon;
            public ShirokoDraftWeapon AppliedMeleeWeapon;
            public ThingWithComps LastMeleeItem;
            public int LastMeleeTick;
            public int SampledMeleeTick;
            public int AppliedMeleeTick;
        }

        static ShirokoIdle()
        {
            if (Uniform == null || UniformRig == null)
            {
                Log.Warning("[Blue Archive Spine Animation] Shiroko's uniform or Spine skeleton definition is unavailable.");
                return;
            }

            var harmony = new Harmony(PackageId);
            harmony.PatchAll(typeof(ShirokoIdle).Assembly);
            FacialAnimationCompatibility.Install(harmony);
            HandRenderingCompatibility.Install(harmony);
            LongEventHandler.ExecuteWhenFinished(() => SkeletonUtil.Preload(UniformRig));
        }

        private static WearerState ReadUniform(Pawn pawn)
        {
            var state = new WearerState();
            RefreshUniform(pawn, state);
            return state;
        }

        private static void RefreshUniform(Pawn pawn, WearerState state)
        {
            bool wearing = false;
            if (pawn.RaceProps.Humanlike && pawn.apparel != null)
            {
                foreach (Apparel item in pawn.apparel.WornApparel)
                {
                    if (item.def == Uniform)
                    {
                        wearing = true;
                        break;
                    }
                }
            }

            state.AttachmentFailed = false;
            if (wearing || !state.WearingUniform)
            {
                state.WearingUniform = wearing;
                return;
            }

            state.WearingUniform = false;
            if (IsOurRig(state.Body?.ActiveSkeletonDef))
            {
                state.Body.SetPoseModifier(null);
                if (state.PreviousBody == null || !state.Body.TrySetSkeleton(state.PreviousBody, state.PreviousVariant))
                {
                    state.Body.ResetSkeletonToDef();
                }
            }
            state.Body = null;
            state.PreviousBody = null;
            state.PreviousVariant = null;
            state.LastSyncedRotation = null;
            state.LastHorizontalWest = false;
            state.Draw = CombatDraw.None;
            state.Visible = false;
            state.AppliedDraftWeapon = null;
            state.AppliedAimPose = false;
            state.AimClipsUnavailable = false;
            state.LastAimItem = null;
            state.LastShotItem = null;
            state.AppliedMeleeWeapon = null;
            state.LastMeleeItem = null;
        }

        private static bool TryGetWearer(Pawn pawn, out WearerState state)
        {
            state = null;
            return pawn != null && UniformWearers.TryGetValue(pawn, out state) && state.WearingUniform;
        }

        internal static bool WearsUniform(Pawn pawn) => TryGetWearer(pawn, out _);

        internal static bool OwnsBodyRig(Pawn pawn)
            => TryGetWearer(pawn, out WearerState state) && state.Body?.ActiveSkeletonDef == UniformRig;

        internal static bool CanDrawOnMap(Pawn pawn)
            => TryGetWearer(pawn, out WearerState state) && state.Visible
                && state.Body?.ActiveSkeletonDef == UniformRig;

        private static bool IsOurRig(SpineSkeletonDef def)
            => def != null && (def == LegacyIdleRig || def == UniformRig);

        private static bool CanPose(Pawn pawn)
            => pawn.Spawned && !pawn.DeadOrDowned && pawn.GetPosture() == PawnPosture.Standing
                && pawn.stances?.stunner?.Stunned != true;

        private static ThingWithComps VisibleEquipment(Pawn pawn)
        {
            if (pawn.carryTracker?.CarriedThing != null || pawn.CurJob?.def.neverShowWeapon == true)
            {
                return null;
            }

            return pawn.equipment?.Primary;
        }

        private static ThingWithComps RangedEquipment(Pawn pawn)
            => VisibleEquipment(pawn) is { def: { IsRangedWeapon: true } } equipment ? equipment : null;

        private static ThingWithComps MeleeEquipment(Pawn pawn)
            => VisibleEquipment(pawn) is { def: { IsMeleeWeapon: true } } equipment ? equipment : null;

        private static Stance_Busy AimStance(Pawn pawn, ThingWithComps equipment)
        {
            // RimWorld aims the equipped graphic at the focus target even when a mod supplies a different verb owner.
            return equipment != null
                && pawn.stances?.curStance is Stance_Busy { neverAimWeapon: false, focusTarg: { IsValid: true } } busy
                && busy.verb?.IsMeleeAttack != true
                ? busy : null;
        }

        private static bool CanCarryRanged(Pawn pawn, ThingWithComps equipment)
            => pawn.Drafted && equipment != null
                && pawn.stances?.curStance is not Stance_Busy { verb: { IsMeleeAttack: true } };

        private static float AimAngle(Pawn pawn, Stance_Busy stance)
        {
            float? overridden = pawn.CurrentEffectiveVerb?.AimAngleOverride;
            if (overridden.HasValue)
            {
                return overridden.Value;
            }

            LocalTargetInfo focus = stance.focusTarg;
            Vector3 target = focus.HasThing ? focus.Thing.DrawPos : focus.Cell.ToVector3Shifted();
            Vector3 offset = target - pawn.DrawPos;
            return offset.MagnitudeHorizontalSquared() > 0.001f ? offset.AngleFlat() : 0f;
        }

        private static bool TryResolveRangedAim(Pawn pawn, WearerState state, ThingWithComps equipment, int tick, out float angle)
        {
            Stance_Busy stance = AimStance(pawn, equipment);
            if (stance != null)
            {
                angle = AimAngle(pawn, stance);
                if (float.IsNaN(angle) || float.IsInfinity(angle))
                {
                    return false;
                }

                state.LastAimItem = equipment;
                state.LastAimAngle = angle;
                return true;
            }

            angle = state.LastAimAngle;
            // Hold the last ranged pose through recoil when the shot briefly changes the pawn's stance.
            return equipment != null && equipment == state.LastAimItem && IsShooting(state, equipment, tick)
                && pawn.stances?.curStance is not Stance_Busy { verb: { IsMeleeAttack: true } };
        }

        private static bool IsShooting(WearerState state, ThingWithComps equipment, int tick)
            => state.LastShotItem == equipment && (uint)(tick - state.LastShotTick) < ShootTicks;

        private static bool HasRangedPose(WearerState state)
            => (state.Draw == CombatDraw.Carry || state.Aiming) && state.Body?.ActiveSkeletonDef == UniformRig;

        private static bool HasAimedRig(Pawn pawn, WearerState state)
            => state.Aiming && HasRangedPose(state) && RangedEquipment(pawn) == state.DraftedItem;

        private static void UpdateAimPose(Pawn pawn, CompSkeletonPawn body, WearerState state, float angle, int tick)
        {
            float yaw = Mathf.Repeat(angle, 360f);
            bool mirror = pawn.Rotation != Rot4.North && (yaw > 180f
                || ((yaw == 0f || yaw == 180f) && pawn.Rotation == Rot4.West));
            bool flip = mirror != (pawn.Rotation == Rot4.West);
            if (body.FlipX != flip)
            {
                body.SetFlipX(flip);
            }

            float shotTime = IsShooting(state, state.DraftedItem, tick) ? (tick - state.LastShotTick) / 60f : -1f;
            bool poseChanged = state.AimPose.Update(ShirokoAimPose.LocalHeading(yaw, mirror), (tick % 72) / 60f, shotTime);
            if (state.AppliedDraftWeapon != state.DraftWeapon || !state.AppliedAimPose)
            {
                body.SetPoseModifier(state.AimPose.Apply);
                state.AppliedDraftWeapon = state.DraftWeapon;
                state.AppliedAimPose = true;
                state.AppliedMeleeWeapon = null;
            }
            else if (poseChanged)
            {
                body.InvalidatePose();
            }
        }

        internal static bool TryGetShotMuzzle(Pawn pawn, Thing equipment, out Vector3 muzzle)
        {
            muzzle = default;
            if (equipment == null || !TryGetWearer(pawn, out WearerState state)
                || !CanPose(pawn) || !HasAimedRig(pawn, state) || equipment != state.DraftedItem)
            {
                return false;
            }

            int tick = Find.TickManager.TicksGame;
            if (!TryResolveRangedAim(pawn, state, state.DraftedItem, tick, out float angle))
            {
                if (state.LastAimItem != equipment || pawn.stances?.curStance is Stance_Busy { verb: { IsMeleeAttack: true } })
                {
                    return false;
                }
                angle = state.LastAimAngle;
            }

            CompSkeletonPawn body = state.Body;
            if (state.LastSyncedRotation != pawn.Rotation)
            {
                body.SyncFacingNow();
            }
            UpdateAimPose(pawn, body, state, angle, tick);
            return body.TryGetBoneWorldPosition(ShirokoDraftWeapon.MuzzleBone, out muzzle)
                && state.AppliedDraftWeapon?.Fitted == true;
        }

        private static void UpdateVisiblePawn(PawnRenderTree tree, WearerState state)
        {
            Pawn pawn = tree.pawn;
            bool wasVisible = state.Visible;
            state.Updating = true;
            try
            {
                state.Visible = pawn.Spawned && !pawn.Dead && AttachUniformRig(pawn, state)
                    && UpdatePose(pawn, state);
                if (!state.Visible)
                {
                    state.Draw = CombatDraw.None;
                }
            }
            finally
            {
                state.Updating = false;
                if (state.Visible != wasVisible && tree.rootNode != null)
                {
                    tree.rootNode.requestRecache = true;
                }
            }
        }

        private static bool AttachUniformRig(Pawn pawn, WearerState state)
        {
            CompSkeletonPawn body = state.Body ??= SkeletonUtil.GetSkeletonComp(pawn, BodyChannel);
            if (body?.ActiveSkeletonDef == UniformRig)
            {
                return true;
            }

            if (state.AttachmentFailed)
            {
                return false;
            }

            SpineSkeletonDef previous = body?.ActiveSkeletonDef;
            string previousVariant = body?.ActiveVariantId;
            if (body == null || !body.TrySetSkeleton(UniformRig))
            {
                state.AttachmentFailed = true;
                Log.WarningOnce("[Blue Archive Spine Animation] Could not attach Shiroko's uniform rig.",
                    Gen.HashCombineInt(704268118, pawn.thingIDNumber));
                return false;
            }

            if (previous != null && !IsOurRig(previous))
            {
                state.PreviousBody = previous;
                state.PreviousVariant = previousVariant;
            }
            state.LastSyncedRotation = null;
            state.AppliedDraftWeapon = null;
            state.AppliedAimPose = false;
            state.AppliedMeleeWeapon = null;
            return true;
        }

        private static bool UpdatePose(Pawn pawn, WearerState state)
        {
            if (!CanPose(pawn))
            {
                return false;
            }

            CompSkeletonPawn body = state.Body;
            if (state.LastSyncedRotation != pawn.Rotation)
            {
                body.SyncFacingNow();
                state.LastSyncedRotation = pawn.Rotation;
                if (pawn.Rotation == Rot4.East || pawn.Rotation == Rot4.West)
                {
                    state.LastHorizontalWest = pawn.Rotation == Rot4.West;
                }
            }

            int tick = Find.TickManager.TicksGame;
            bool moving = pawn.pather?.MovingNow == true;
            ThingWithComps melee = MeleeEquipment(pawn);
            if (melee != null && UpdateMeleePose(pawn, state, melee, moving, tick))
            {
                return true;
            }
            if (melee != state.LastMeleeItem)
            {
                state.LastMeleeItem = null;
            }

            ThingWithComps equipment = RangedEquipment(pawn);
            float angle = 0f;
            bool hasAim = !state.AimClipsUnavailable
                && TryResolveRangedAim(pawn, state, equipment, tick, out angle);
            bool canCarry = CanCarryRanged(pawn, equipment);
            if ((hasAim || canCarry) && state.DraftedItem != equipment)
            {
                FitWeapon(state, equipment);
            }

            if (hasAim && state.AimPose != null)
            {
                if ((state.Aiming || (body.HasAnimation(ShirokoAimPose.AimClip)
                    && body.HasAnimation(ShirokoAimPose.ShootClip) && body.HasAnimation(ShirokoAimPose.PitchClip)))
                    && PlayClip(body, ShirokoAimPose.AimClip, 0f))
                {
                    ClearNativeAnimation(pawn);
                    UpdateAimPose(pawn, body, state, angle, tick);
                    state.Draw = CombatDraw.Aim;
                    return true;
                }

                state.AimClipsUnavailable = true;
                Log.Warning("[Blue Archive Spine Animation] Shiroko's aim clips are unavailable.");
            }

            bool drafted = canCarry && state.DraftWeapon != null;
            if (!drafted && (pawn.stances?.FullBodyBusy == true || pawn.Drawer.renderer.CurAnimation != null))
            {
                return false;
            }

            float carryMix = state.Draw == CombatDraw.Carry ? 0.12f : 0f;
            if (drafted && !PlayClip(body, moving ? DraftWalkClip : DraftClip, carryMix))
            {
                drafted = PlayClip(body, DraftClip, 0f);
            }
            if (!drafted)
            {
                float normalMix = state.Draw == CombatDraw.None ? 0.14f : 0f;
                if (!PlayClip(body, moving ? WalkClip : IdleClip, normalMix) && !PlayClip(body, IdleClip, 0f))
                {
                    return false;
                }
            }

            // The combined rig uses WestOnly. Carry uses the actual facing and regular clips retain the last side.
            bool flip = !drafted && state.LastHorizontalWest != (pawn.Rotation == Rot4.West);
            if (body.FlipX != flip)
            {
                body.SetFlipX(flip);
            }

            ShirokoDraftWeapon weapon = drafted ? state.DraftWeapon : null;
            if (state.AppliedDraftWeapon != weapon || state.AppliedAimPose || state.AppliedMeleeWeapon != null)
            {
                body.SetPoseModifier(drafted ? weapon.Apply : null);
                state.AppliedDraftWeapon = weapon;
                state.AppliedAimPose = false;
                state.AppliedMeleeWeapon = null;
            }
            if (drafted)
            {
                ClearNativeAnimation(pawn);
            }

            state.Draw = drafted ? CombatDraw.Carry : CombatDraw.None;
            return true;
        }

        private static bool UpdateMeleePose(Pawn pawn, WearerState state, ThingWithComps equipment, bool moving, int tick)
        {
            CompSkeletonPawn body = state.Body;
            float elapsed = (uint)(tick - state.LastMeleeTick) / 60f;
            bool swinging = state.LastMeleeItem == equipment
                && body.TryGetAnimationDuration(MeleeSwingClip, out float duration) && elapsed < duration;
            if (!swinging)
            {
                state.LastMeleeItem = null;
            }
            bool inMeleeStance = pawn.stances?.curStance is Stance_Busy { verb: { IsMeleeAttack: true } };
            if (!swinging && (moving || (!pawn.Drafted && !inMeleeStance)
                || (!inMeleeStance && (pawn.stances?.FullBodyBusy == true || pawn.Drawer.renderer.CurAnimation != null))))
            {
                return false;
            }

            if (state.MeleeItem != equipment)
            {
                state.MeleeItem = equipment;
                state.MeleeWeapon = TryFitWeapon(equipment, true);
            }
            if (state.MeleeWeapon == null)
            {
                return false;
            }

            if (swinging)
            {
                bool start = body.CurrentAnimation != MeleeSwingClip || state.AppliedMeleeTick != state.LastMeleeTick;
                if (start && !body.SetAnimation(0, MeleeSwingClip, false, 0f))
                {
                    return false;
                }
                if (start || state.SampledMeleeTick != tick)
                {
                    body.SetTrackTime(0, elapsed);
                    state.SampledMeleeTick = tick;
                }
                state.AppliedMeleeTick = state.LastMeleeTick;
            }
            else if (!PlayClip(body, MeleeIdleClip, 0f))
            {
                return false;
            }

            // The same three-quarter clip is present in all facing assets.
            bool flip = state.LastHorizontalWest != (pawn.Rotation == Rot4.West);
            if (body.FlipX != flip)
            {
                body.SetFlipX(flip);
            }
            if (state.AppliedMeleeWeapon != state.MeleeWeapon)
            {
                body.SetPoseModifier(state.MeleeWeapon.ApplyMelee);
                state.AppliedMeleeWeapon = state.MeleeWeapon;
                state.AppliedDraftWeapon = null;
                state.AppliedAimPose = false;
            }
            ClearNativeAnimation(pawn);
            state.Draw = CombatDraw.Melee;
            return true;
        }

        private static bool PlayClip(CompSkeletonPawn body, string clip, float mix)
            => body.CurrentAnimation == clip || body.SetAnimation(0, clip, true, mix);

        private static void ClearNativeAnimation(Pawn pawn)
        {
            if (pawn.Drawer.renderer.CurAnimation != null)
            {
                pawn.Drawer.renderer.SetAnimation(null);
            }
        }

        private static void FitWeapon(WearerState state, ThingWithComps equipment)
        {
            state.DraftedItem = equipment;
            state.DraftWeapon = TryFitWeapon(equipment, false);
            state.AimPose = state.DraftWeapon == null ? null : new ShirokoAimPose(state.DraftWeapon);
        }

        private static ShirokoDraftWeapon TryFitWeapon(ThingWithComps equipment, bool melee)
        {
            try
            {
                return ShirokoDraftWeapon.TryCreate(equipment, melee);
            }
            catch (Exception ex)
            {
                Log.WarningOnce($"[Blue Archive Spine Animation] Could not fit {equipment.def.defName}. {ex.Message}",
                    Gen.HashCombineInt(704268116, equipment.def.shortHash));
                return null;
            }
        }

        [HarmonyPatch(typeof(PawnRenderUtility), nameof(PawnRenderUtility.DrawEquipmentAndApparelExtras))]
        private static class EquipmentDrawScope
        {
            private static void Prefix(Pawn __0, PawnRenderFlags __3, out ThingWithComps __state)
            {
                __state = replacedWeapon;
                replacedWeapon = null;
                const PawnRenderFlags excluded = PawnRenderFlags.Portrait | PawnRenderFlags.Cache
                    | PawnRenderFlags.Statue | PawnRenderFlags.NoBody;
                if ((__3 & excluded) != 0 || !TryGetWearer(__0, out WearerState state) || !CanPose(__0))
                {
                    return;
                }
                if (state.Draw == CombatDraw.Melee && state.Body?.ActiveSkeletonDef == UniformRig
                    && state.AppliedMeleeWeapon?.Fitted == true && MeleeEquipment(__0) == state.MeleeItem)
                {
                    replacedWeapon = state.MeleeItem;
                }
                else if (state.AppliedDraftWeapon?.Fitted == true && HasRangedPose(state)
                    && RangedEquipment(__0) == state.DraftedItem)
                {
                    replacedWeapon = state.DraftedItem;
                }
            }

            private static void Finalizer(ThingWithComps __state)
            {
                replacedWeapon = __state;
            }
        }

        [HarmonyPatch(typeof(PawnRenderUtility), nameof(PawnRenderUtility.DrawCarriedWeapon))]
        private static class ReplaceCarriedWeapon
        {
            private static bool Prefix(ThingWithComps __0) => __0 != replacedWeapon;
        }

        [HarmonyPatch(typeof(PawnRenderUtility), nameof(PawnRenderUtility.DrawEquipmentAiming))]
        private static class ReplaceAimedWeapon
        {
            private static bool Prefix(Thing __0) => __0 != replacedWeapon;
        }

        [HarmonyPatch(typeof(PawnRenderer), nameof(PawnRenderer.SetAnimation))]
        private static class ReplaceFiringAnimation
        {
            private static bool Prefix(PawnRenderer __instance, AnimationDef __0)
            {
                Pawn pawn = __instance.renderTree.pawn;
                if (__0 == null || !TryGetWearer(pawn, out WearerState state) || !CanPose(pawn))
                {
                    return true;
                }

                return !HasRangedPose(state) || RangedEquipment(pawn) != state.DraftedItem
                    || pawn.stances?.curStance is Stance_Busy { verb: { IsMeleeAttack: true } };
            }
        }

        [HarmonyPatch(typeof(Pawn_DrawTracker), nameof(Pawn_DrawTracker.Notify_MeleeAttackOn))]
        private static class MeleeAttacked
        {
            private static void Postfix(Pawn ___pawn)
            {
                if (TryGetWearer(___pawn, out WearerState state) && CanPose(___pawn)
                    && MeleeEquipment(___pawn) is ThingWithComps equipment)
                {
                    state.LastMeleeItem = equipment;
                    state.LastMeleeTick = Find.TickManager.TicksGame;
                }
            }
        }

        [HarmonyPatch(typeof(ThingWithComps), nameof(ThingWithComps.Notify_UsedWeapon))]
        private static class Fired
        {
            private static void Postfix(ThingWithComps __instance, Pawn __0)
            {
                if (__instance.def.IsRangedWeapon && __0?.equipment?.Primary == __instance
                    && __0.stances?.curStance is not Stance_Busy { verb: { IsMeleeAttack: true } }
                    && TryGetWearer(__0, out WearerState state))
                {
                    int tick = Find.TickManager.TicksGame;
                    state.LastShotItem = __instance;
                    state.LastShotTick = tick;
                    if (!state.Aiming && AimStance(__0, __instance) == null)
                    {
                        state.LastAimItem = null;
                    }
                    TryResolveRangedAim(__0, state, __instance, tick, out _);
                }
            }
        }

        [HarmonyPatch(typeof(Pawn_ApparelTracker), nameof(Pawn_ApparelTracker.Notify_ApparelChanged))]
        private static class ApparelChanged
        {
            private static void Postfix(Pawn ___pawn)
            {
                RefreshTrackedUniform(___pawn);
            }
        }

        [HarmonyPatch(typeof(Pawn), nameof(Pawn.SpawnSetup))]
        private static class Spawned
        {
            private static void Postfix(Pawn __instance)
            {
                RefreshTrackedUniform(__instance);
            }
        }

        private static void RefreshTrackedUniform(Pawn pawn)
        {
            if (UniformWearers.TryGetValue(pawn, out WearerState state))
            {
                RefreshUniform(pawn, state);
            }
            else
            {
                UniformWearers.GetValue(pawn, ReadUniform);
            }
        }

        [HarmonyPatch(typeof(PawnRenderTree), nameof(PawnRenderTree.EnsureInitialized))]
        private static class DrawVisiblePawn
        {
            [HarmonyPriority(Priority.First)]
            private static void Prefix(PawnRenderTree __instance, PawnRenderFlags __0)
            {
                WearerState state = UniformWearers.GetValue(__instance.pawn, ReadUniform);
                const PawnRenderFlags excluded = PawnRenderFlags.Portrait | PawnRenderFlags.Cache | PawnRenderFlags.Statue;
                if (state.WearingUniform && !state.Updating && (__0 & excluded) == 0)
                {
                    UpdateVisiblePawn(__instance, state);
                }
            }
        }
    }
}
