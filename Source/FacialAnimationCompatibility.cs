using System;
using System.Collections.Generic;
using HarmonyLib;
using Verse;

namespace BlueArchive.SpineAnimation
{
    internal static class FacialAnimationCompatibility
    {
        internal static void Install(Harmony harmony)
        {
            if (!ModsConfig.IsActive("nals.facialanimation"))
            {
                return;
            }

            var renderNodes = AccessTools.Method("FacialAnimation.DrawFaceGraphicsComp:CompRenderNodes", Type.EmptyTypes);
            var shouldDraw = AccessTools.Method("FacialAnimation.FAHelper:ShouldDrawPawn", new[] { typeof(Pawn) });
            if (renderNodes?.ReturnType != typeof(List<PawnRenderNode>) || shouldDraw?.ReturnType != typeof(bool))
            {
                Log.Warning("[Blue Archive Spine Animation] NL Facial Animation is active, but its render hooks were not found.");
                return;
            }

            var patch = typeof(FacialAnimationCompatibility);
            harmony.Patch(renderNodes, postfix: new HarmonyMethod(patch, nameof(FilterFaceNodes)));
            harmony.Patch(shouldDraw, postfix: new HarmonyMethod(patch, nameof(FilterFaceDraw)));
        }

        private static void FilterFaceNodes(ThingComp __instance, ref List<PawnRenderNode> __result)
        {
            if (__result != null && __instance.parent is Pawn pawn && ShirokoIdle.OwnsBodyRig(pawn))
            {
                __result = null;
            }
        }

        private static void FilterFaceDraw(Pawn __0, ref bool __result)
        {
            if (__result && ShirokoIdle.OwnsBodyRig(__0))
            {
                __result = false;
            }
        }
    }
}
