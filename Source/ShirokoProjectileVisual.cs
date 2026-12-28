using System;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace BlueArchive.SpineAnimation
{
    internal static class ShirokoProjectileVisual
    {
        private static readonly ConditionalWeakTable<Projectile, ShotPath> Paths = new();
        private static readonly Func<Projectile, float> FlightFraction =
            AccessTools.MethodDelegate<Func<Projectile, float>>(
                AccessTools.PropertyGetter(typeof(Projectile), "DistanceCoveredFraction"));
        [ThreadStatic] private static Projectile drawingProjectile;
        [ThreadStatic] private static ShotPath drawingPath;

        private sealed class ShotPath
        {
            private readonly Vector3 muzzleOffset;
            internal readonly Quaternion Rotation;

            private ShotPath(Vector3 muzzleOffset, Vector3 direction)
            {
                this.muzzleOffset = muzzleOffset;
                Rotation = Quaternion.LookRotation(direction);
            }

            internal static ShotPath Create(Vector3 origin, Vector3 muzzle, Vector3 destination)
            {
                Vector3 offset = (muzzle - origin).Yto0();
                Vector3 originalDirection = (destination - origin).Yto0();
                Vector3 visualDirection = originalDirection - offset;
                // Keep the original draw for a target closer than the muzzle.
                return Vector3.Dot(originalDirection, visualDirection) > 0.0001f
                    ? new ShotPath(offset, visualDirection) : null;
            }

            internal Vector3 DrawPosition(Vector3 position, float fraction)
                => position + muzzleOffset * (1f - fraction);
        }

        [HarmonyPatch(typeof(Projectile), nameof(Projectile.Launch), new[]
        {
            typeof(Thing), typeof(Vector3), typeof(LocalTargetInfo), typeof(LocalTargetInfo),
            typeof(ProjectileHitFlags), typeof(bool), typeof(Thing), typeof(ThingDef)
        })]
        private static class RecordVisualLaunch
        {
            private static void Postfix(Projectile __instance, Thing __0, Thing __6, Vector3 ___origin, Vector3 ___destination)
            {
                Paths.Remove(__instance);
                if (__0 is Pawn pawn && ShirokoIdle.TryGetShotMuzzle(pawn, __6, out Vector3 muzzle))
                {
                    ShotPath path = ShotPath.Create(___origin, muzzle, ___destination);
                    if (path != null)
                    {
                        Paths.Add(__instance, path);
                    }
                }
            }
        }

        [HarmonyPatch(typeof(Projectile), "DrawAt")]
        private static class DrawFromMuzzle
        {
            private static void Prefix(Projectile __instance, ref Vector3 __0, out (Projectile Projectile, ShotPath Path) __state)
            {
                __state = (drawingProjectile, drawingPath);
                drawingProjectile = __instance;
                if (Paths.TryGetValue(__instance, out drawingPath))
                {
                    __0 = drawingPath.DrawPosition(__0, FlightFraction(__instance));
                }
            }

            private static void Finalizer((Projectile Projectile, ShotPath Path) __state)
            {
                drawingProjectile = __state.Projectile;
                drawingPath = __state.Path;
            }
        }

        [HarmonyPatch(typeof(Projectile), nameof(Projectile.ExactRotation), MethodType.Getter)]
        private static class RotateVisual
        {
            private static void Postfix(Projectile __instance, ref Quaternion __result)
            {
                if (__instance == drawingProjectile && drawingPath != null)
                {
                    __result = drawingPath.Rotation;
                }
            }
        }
    }
}
