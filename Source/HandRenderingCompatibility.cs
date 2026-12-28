using HarmonyLib;
using Verse;

namespace BlueArchive.SpineAnimation
{
    internal static class HandRenderingCompatibility
    {
        internal static void Install(Harmony harmony)
        {
            if (!ModsConfig.IsActive("mlie.showmeyourhands"))
            {
                return;
            }

            var shouldSkip = AccessTools.Method("ShowMeYourHands.HandDrawer:shouldSkipPawnPostDraw", new[] { typeof(Pawn) });
            if (shouldSkip?.ReturnType != typeof(bool))
            {
                Log.Warning("[Blue Archive Spine Animation] Show Me Your Hands is active, but its pawn hand-draw hook was not found.");
                return;
            }

            harmony.Patch(shouldSkip, postfix: new HarmonyMethod(typeof(HandRenderingCompatibility), nameof(SkipExtraHands)));
        }

        private static void SkipExtraHands(Pawn __0, ref bool __result)
        {
            if (!__result && ShirokoIdle.WearsUniform(__0))
            {
                __result = true;
            }
        }
    }
}
