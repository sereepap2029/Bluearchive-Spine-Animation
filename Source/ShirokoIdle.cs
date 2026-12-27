using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using SpriteEvo;
using Verse;

namespace BlueArchive.SpineAnimation
{
    public sealed class ShirokoIdleWorker : PawnRenderNodeWorker_Skeleton
    {
        public override bool CanDrawNow(PawnRenderNode node, PawnDrawParms parms)
        {
            return !parms.Portrait && !parms.Cache && !parms.Statue
                && ShirokoIdle.CanDrawOnMap(parms.pawn)
                && base.CanDrawNow(node, parms);
        }
    }

    [StaticConstructorOnStartup]
    internal static class ShirokoIdle
    {
        private const string PackageId = "BlueArchive.SpineAnimation";
        private const string BodyChannel = "body";
        private const string HeadChannel = "head";
        private const string IdleClip = "Idle";
        private const string WalkClip = "Walk";
        private const string DraftClip = "DraftIdle";
        private static readonly ThingDef Uniform = DefDatabase<ThingDef>.GetNamedSilentFail("Shiroko_uniform");
        private static readonly SpineSkeletonDef Rig = DefDatabase<SpineSkeletonDef>.GetNamedSilentFail("BASA_ShirokoIdle");
        private static readonly SpineSkeletonDef DraftRig = DefDatabase<SpineSkeletonDef>.GetNamedSilentFail("BASA_ShirokoDraftIdle");
        private static readonly ConditionalWeakTable<Pawn, WearerState> UniformWearers = new ConditionalWeakTable<Pawn, WearerState>();
        [ThreadStatic] private static ThingWithComps replacedCarriedWeapon;

        private sealed class WearerState
        {
            public bool AttachmentFailed;
            public bool DraftAttachmentFailed;
            public Rot4? LastSyncedRotation;
            public bool LastHorizontalWest;
            public ThingWithComps DraftedItem;
            public ShirokoDraftWeapon DraftWeapon;
            public ShirokoDraftWeapon AppliedDraftWeapon;
        }

        static ShirokoIdle()
        {
            if (Uniform == null || Rig == null)
            {
                Log.Warning("[Blue Archive Spine Animation] Shiroko's uniform or Spine skeleton definition is unavailable.");
                return;
            }

            var harmony = new Harmony(PackageId);
            harmony.PatchAll(typeof(ShirokoIdle).Assembly);
            FacialAnimationCompatibility.Install(harmony);
            if (DraftRig != null)
            {
                LongEventHandler.ExecuteWhenFinished(() => SkeletonUtil.Preload(DraftRig));
            }
        }

        private static void RefreshUniform(Pawn pawn)
        {
            if (pawn.Spawned && pawn.RaceProps.Humanlike && pawn.apparel != null)
            {
                foreach (Apparel item in pawn.apparel.WornApparel)
                {
                    if (item.def == Uniform)
                    {
                        WearerState state = UniformWearers.GetValue(pawn, _ => new WearerState());
                        state.AttachmentFailed = false;
                        state.DraftAttachmentFailed = false;
                        return;
                    }
                }
            }

            ForgetPawn(pawn);
        }

        private static void ForgetPawn(Pawn pawn)
        {
            UniformWearers.Remove(pawn);
            ReleaseRig(SkeletonUtil.GetSkeletonComp(pawn, BodyChannel));
        }

        private static void ReleaseRig(CompSkeletonPawn body)
        {
            if (IsOurRig(body?.ActiveSkeletonDef))
            {
                body.ResetSkeletonToDef();
            }
        }

        internal static bool CanDrawOnMap(Pawn pawn)
        {
            return pawn != null && UniformWearers.TryGetValue(pawn, out _) && CanAnimate(pawn);
        }

        internal static bool OwnsBodyRig(Pawn pawn)
        {
            return pawn != null && UniformWearers.TryGetValue(pawn, out _)
                && IsOurRig(SkeletonUtil.GetSkeletonComp(pawn, BodyChannel)?.ActiveSkeletonDef);
        }

        private static bool IsOurRig(SpineSkeletonDef def) => def != null && (def == Rig || def == DraftRig);

        private static bool IsStanding(Pawn pawn)
        {
            return pawn.Spawned && !pawn.DeadOrDowned && pawn.GetPosture() == PawnPosture.Standing;
        }

        private static bool CanAnimate(Pawn pawn)
        {
            return IsStanding(pawn)
                && pawn.stances?.FullBodyBusy != true
                && pawn.Drawer.renderer.CurAnimation == null;
        }

        private static ThingWithComps DraftedEquipment(Pawn pawn)
        {
            if (!pawn.Drafted || pawn.pather?.MovingNow == true || pawn.carryTracker?.CarriedThing != null
                || pawn.CurJob?.def.neverShowWeapon == true
                || pawn.stances?.curStance is Stance_Busy { neverAimWeapon: false, focusTarg: { IsValid: true } })
            {
                return null;
            }

            ThingWithComps equipment = pawn.equipment?.Primary;
            return equipment?.def.IsRangedWeapon == true ? equipment : null;
        }

        private static void UpdateVisiblePawn(Pawn pawn)
        {
            if (!UniformWearers.TryGetValue(pawn, out WearerState state))
            {
                return;
            }

            CompSkeletonPawn body = SkeletonUtil.GetSkeletonComp(pawn, BodyChannel);
            if (body == null)
            {
                return;
            }

            CompSkeletonPawn head = SkeletonUtil.GetSkeletonComp(pawn, HeadChannel);
            if (ChannelHasRig(head))
            {
                ReleaseRig(body);
                state.AppliedDraftWeapon = null;
                return;
            }

            if ((ChannelHasRig(body) && !IsOurRig(body.ActiveSkeletonDef)) || state.AttachmentFailed || !CanAnimate(pawn))
            {
                return;
            }

            ThingWithComps equipment = DraftedEquipment(pawn);
            if (equipment != null && DraftRig != null && state.DraftedItem != equipment)
            {
                state.DraftedItem = equipment;
                try
                {
                    state.DraftWeapon = ShirokoDraftWeapon.TryCreate(equipment);
                }
                catch (Exception ex)
                {
                    state.DraftWeapon = null;
                    Log.WarningOnce($"[Blue Archive Spine Animation] Could not fit {equipment.def.defName}. {ex.Message}",
                        Gen.HashCombineInt(704268116, equipment.def.shortHash));
                }
            }

            bool drafted = DraftRig != null && equipment != null && state.DraftWeapon != null && !state.DraftAttachmentFailed;
            SpineSkeletonDef desiredRig = drafted ? DraftRig : Rig;
            if (body.ActiveSkeletonDef != desiredRig)
            {
                if (drafted && !body.TrySetSkeleton(DraftRig))
                {
                    state.DraftAttachmentFailed = true;
                    drafted = false;
                    desiredRig = Rig;
                    Log.Warning("[Blue Archive Spine Animation] Could not attach Shiroko's drafted rig. Using regular idle and walk.");
                }

                if (body.ActiveSkeletonDef != desiredRig && !body.TrySetSkeleton(desiredRig))
                {
                    state.AttachmentFailed = true;
                    ReleaseRig(body);
                    Log.Warning("[Blue Archive Spine Animation] Could not attach the Shiroko rig. Using normal pawn rendering.");
                    return;
                }

                state.LastSyncedRotation = null;
                state.AppliedDraftWeapon = null;
            }

            if (state.LastSyncedRotation != pawn.Rotation)
            {
                body.SyncFacingNow();
                state.LastSyncedRotation = pawn.Rotation;
                bool horizontal = pawn.Rotation == Rot4.East || pawn.Rotation == Rot4.West;
                if (horizontal)
                {
                    state.LastHorizontalWest = pawn.Rotation == Rot4.West;
                    if (body.FlipX)
                    {
                        body.SetFlipX(false);
                    }
                }
                else if (!drafted && body.GetEffectiveFlipX(pawn.Rotation) != state.LastHorizontalWest)
                {
                    body.SetFlipX(!body.FlipX);
                }
            }

            if (drafted && state.AppliedDraftWeapon != state.DraftWeapon)
            {
                body.SetPoseModifier(state.DraftWeapon.Apply);
                state.AppliedDraftWeapon = state.DraftWeapon;
            }

            string clip = drafted ? DraftClip : pawn.pather?.MovingNow == true ? WalkClip : IdleClip;
            if (body.CurrentAnimation != clip && !body.SetAnimation(clip, true))
            {
                state.DraftAttachmentFailed |= drafted;
                state.AttachmentFailed = !drafted;
                state.AppliedDraftWeapon = null;
                ReleaseRig(body);
                Log.Warning($"[Blue Archive Spine Animation] Could not play Shiroko's {clip} clip. Using normal pawn rendering.");
            }
        }

        private static bool ChannelHasRig(CompSkeletonPawn comp)
        {
            return comp != null && (comp.ActiveSkeletonDef != null || comp.BaseProps.skeleton != null);
        }

        [HarmonyPatch(typeof(PawnRenderUtility), nameof(PawnRenderUtility.DrawEquipmentAndApparelExtras))]
        private static class EquipmentDrawScope
        {
            private static void Prefix(Pawn __0, Rot4 __2, PawnRenderFlags __3, out ThingWithComps __state)
            {
                __state = replacedCarriedWeapon;
                replacedCarriedWeapon = null;
                const PawnRenderFlags excluded = PawnRenderFlags.Portrait | PawnRenderFlags.Cache
                    | PawnRenderFlags.Statue | PawnRenderFlags.NoBody;
                if ((__3 & excluded) == 0 && __0.Rotation == __2
                    && UniformWearers.TryGetValue(__0, out WearerState state)
                    && state.AppliedDraftWeapon?.Fitted == true && CanAnimate(__0)
                    && SkeletonUtil.GetSkeletonComp(__0, BodyChannel)?.ActiveSkeletonDef == DraftRig
                    && DraftedEquipment(__0) == state.DraftedItem)
                {
                    replacedCarriedWeapon = state.DraftedItem;
                }
            }

            private static void Finalizer(ThingWithComps __state)
            {
                replacedCarriedWeapon = __state;
            }
        }

        [HarmonyPatch(typeof(PawnRenderUtility), nameof(PawnRenderUtility.DrawCarriedWeapon))]
        private static class ReplaceCarriedWeapon
        {
            private static bool Prefix(ThingWithComps __0) => __0 != replacedCarriedWeapon;
        }

        [HarmonyPatch(typeof(Pawn_ApparelTracker), nameof(Pawn_ApparelTracker.Notify_ApparelChanged))]
        private static class ApparelChanged
        {
            private static void Postfix(Pawn ___pawn)
            {
                RefreshUniform(___pawn);
            }
        }

        [HarmonyPatch(typeof(Pawn), nameof(Pawn.SpawnSetup))]
        private static class Spawned
        {
            private static void Postfix(Pawn __instance)
            {
                RefreshUniform(__instance);
            }
        }

        [HarmonyPatch(typeof(Pawn), nameof(Pawn.DeSpawn))]
        private static class Despawning
        {
            private static void Prefix(Pawn __instance)
            {
                ForgetPawn(__instance);
            }
        }

        [HarmonyPatch(typeof(PawnRenderer), nameof(PawnRenderer.DynamicDrawPhaseAt))]
        private static class DrawVisiblePawn
        {
            [HarmonyPriority(Priority.First)]
            private static void Prefix(PawnRenderer __instance, DrawPhase __0)
            {
                if (__0 == DrawPhase.EnsureInitialized)
                {
                    UpdateVisiblePawn(__instance.renderTree.pawn);
                }
            }
        }
    }
}
