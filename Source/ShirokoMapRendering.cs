using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using SpriteEvo;
using Verse;

namespace BlueArchive.SpineAnimation
{
    internal static class ShirokoMapRendering
    {
        private static readonly Func<PawnRenderNode, bool> IsVanillaNode = ResolveVanillaNodeFilter();

        private static Func<PawnRenderNode, bool> ResolveVanillaNodeFilter()
        {
            var method = AccessTools.Method("SpriteEvo.HarmonyPatches.Patch_PawnRenderTree:ShouldSkipForAllVanilla", new[] { typeof(PawnRenderNode) });
            return method?.ReturnType == typeof(bool) ? AccessTools.MethodDelegate<Func<PawnRenderNode, bool>>(method) : null;
        }

        private static bool IsPawnModelRequest(PawnGraphicDrawRequest request)
        {
            if (request.node is PawnRenderNode_Skeleton skeleton)
            {
                return skeleton.Worker is not ShirokoIdleWorker && skeleton.Comp?.Channel is "body" or "head";
            }

            return IsVanillaNode?.Invoke(request.node)
                ?? request.node is PawnRenderNode_Body or PawnRenderNode_Head or PawnRenderNode_Apparel
                    or PawnRenderNode_Hair or PawnRenderNode_Beard or PawnRenderNode_AttachmentHead;
        }

        [HarmonyPatch(typeof(PawnRenderer), "ParallelGetPreRenderResults")]
        private static class UseLiveUniformDraw
        {
            private static void Prefix(PawnRenderer __instance, ref bool __3)
            {
                if (!__3 && ShirokoIdle.WearsUniform(__instance.renderTree.pawn))
                {
                    __3 = true;
                }
            }
        }

        [HarmonyPatch(typeof(PawnRenderTree), nameof(PawnRenderTree.ParallelPreDraw))]
        private static class FilterModelOnRecache
        {
            private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                var append = AccessTools.Method(typeof(PawnRenderNode), nameof(PawnRenderNode.AppendRequests));
                return new CodeMatcher(instructions)
                    .MatchStartForward(new CodeMatch(instruction => instruction.Calls(append)))
                    .ThrowIfInvalid("Could not find where RimWorld rebuilds pawn draw requests.")
                    .Set(OpCodes.Call, AccessTools.Method(typeof(FilterModelOnRecache), nameof(AppendFilteredRequests)))
                    .InstructionEnumeration();
            }

            private static void AppendFilteredRequests(PawnRenderNode root, PawnDrawParms parms, List<PawnGraphicDrawRequest> requests)
            {
                // ParallelPreDraw reuses this filtered list until RimWorld invalidates it.
                root.AppendRequests(parms, requests);
                if (!parms.Statue && ShirokoIdle.WearsUniform(parms.pawn))
                {
                    requests.RemoveAll(IsPawnModelRequest);
                }
            }
        }
    }
}
