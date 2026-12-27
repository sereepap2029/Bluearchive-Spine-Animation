using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Spine;
using SpriteEvo.Runtime;
using UnityEngine;
using Verse;

namespace BlueArchive.SpineAnimation
{
    public sealed class ShirokoWeaponGripDef : Def
    {
        public ThingDef weapon;
        public Vector2 grip;
        public Vector2 support;
    }

    internal sealed class ShirokoDraftWeapon
    {
        private const string WeaponSlot = "held-weapon";
        private static readonly float[] QuadUVs = { 0, 0, 1, 0, 1, 1, 0, 1 };
        private static readonly int[] FrontTriangles = { 0, 3, 1, 1, 3, 2 };
        private static readonly int[] RearTriangles = { 0, 1, 3, 1, 2, 3 };
        private static readonly ConditionalWeakTable<Texture2D, TextureBounds> BoundsCache = new();
        // SpriteEvo exposes a per-instance pose callback. Its Spine 4.2 adapter owns the actual slot and atlas page.
        private static readonly FieldInfo RuntimeSkeleton = AccessTools.TypeByName("Spine42.Waylith.Runtime.SkeletonRuntime")
            ?.GetField("skeleton", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly ConstructorInfo AtlasTexture = AccessTools.TypeByName("Spine42.Waylith.Assets.AtlasTexture")
            ?.GetConstructor(new[] { typeof(Texture2D), typeof(bool) });

        private readonly AtlasRegion region;
        private readonly Color color;
        private readonly Vector2 grip;
        private readonly Vector2 support;
        private readonly ConditionalWeakTable<Skeleton, MeshAttachment> attachments = new();
        private volatile bool fitted;

        private ShirokoDraftWeapon(Texture2D texture, Color color, Vector2 grip, Vector2 support)
        {
            this.color = color;
            this.grip = grip;
            this.support = support;
            // Borrow RimWorld's texture. The attachment owns no Unity texture or material.
            var page = new AtlasPage
            {
                width = texture.width,
                height = texture.height,
                rendererObject = AtlasTexture.Invoke(new object[] { texture, false })
            };
            region = new AtlasRegion
            {
                page = page, width = texture.width, height = texture.height,
                originalWidth = texture.width, originalHeight = texture.height, u2 = 1, v2 = 1
            };
        }

        internal bool Fitted => fitted;

        internal static ShirokoDraftWeapon TryCreate(ThingWithComps weapon)
        {
            if (RuntimeSkeleton == null || AtlasTexture == null)
            {
                Log.WarningOnce("[Blue Archive Spine Animation] The SpriteEvo 4.2 weapon attachment interface is unavailable.", 704268115);
                return null;
            }

            Graphic graphic = weapon.Graphic;
            if (graphic is Graphic_StackCount stack)
            {
                graphic = stack.SubGraphicForStackCount(1, weapon.def);
            }

            Material material = graphic?.MatSingleFor(weapon);
            if (material == null || material.mainTexture is not Texture2D texture || texture.width < 2 || texture.height < 2)
            {
                return null;
            }

            foreach (ShirokoWeaponGripDef profile in DefDatabase<ShirokoWeaponGripDef>.AllDefsListForReading)
            {
                if (profile.weapon == weapon.def && (profile.support - profile.grip).sqrMagnitude > 0.0001f)
                {
                    return new ShirokoDraftWeapon(texture, material.color, profile.grip, profile.support);
                }
            }

            TextureBounds bounds = BoundsCache.GetValue(texture, FindBounds);
            return new ShirokoDraftWeapon(texture, material.color,
                bounds.Sample(0.34f, 0.61f), bounds.Sample(0.69f, 0.51f));
        }

        internal void Apply(ISkeletonPose pose)
        {
            if (!RuntimeSkeleton.DeclaringType.IsInstanceOfType(pose))
            {
                fitted = false;
                return;
            }

            var skeleton = RuntimeSkeleton.GetValue(pose) as Skeleton;
            Slot slot = skeleton?.FindSlot(WeaponSlot);
            Bone main = skeleton?.FindBone("draft-grip");
            Bone fore = skeleton?.FindBone("draft-support");
            if (slot == null || main == null || fore == null)
            {
                fitted = false;
                return;
            }

            slot.Bone.WorldToLocal(main.WorldX, main.WorldY, out float gripX, out float gripY);
            slot.Bone.WorldToLocal(fore.WorldX, fore.WorldY, out float supportX, out float supportY);
            var gripTarget = new Vector2(gripX, gripY);
            var supportTarget = new Vector2(supportX, supportY);
            MeshAttachment mesh = attachments.GetValue(skeleton, CreateMesh);
            bool rear = supportX < gripX;
            fitted = FitQuad(mesh.Vertices, region.width, region.height, grip, support, gripTarget, supportTarget, rear);
            if (fitted)
            {
                mesh.Triangles = rear ? RearTriangles : FrontTriangles;
                slot.Attachment = mesh;
            }
            else if (slot.Attachment == mesh)
            {
                slot.Attachment = null;
            }
        }

        private MeshAttachment CreateMesh(Skeleton _)
        {
            var mesh = new MeshAttachment("shiroko-equipped-weapon")
            {
                Region = region, RegionUVs = QuadUVs, Vertices = new float[8], WorldVerticesLength = 8,
                HullLength = 8, R = color.r, G = color.g, B = color.b, A = color.a
            };
            mesh.UpdateRegion();
            return mesh;
        }

        // Image anchors use top-left UVs and the fit uses the texture's physical aspect ratio.
        internal static bool FitQuad(float[] vertices, int width, int height, Vector2 grip, Vector2 support,
            Vector2 gripTarget, Vector2 supportTarget, bool rear)
        {
            float flip = rear ? -1f : 1f;
            float sx = (support.x - grip.x) * width * flip;
            float sy = (grip.y - support.y) * height;
            float span = sx * sx + sy * sy;
            Vector2 target = supportTarget - gripTarget;
            if (span < 1f || !(target.sqrMagnitude > 0.0000001f))
            {
                return false;
            }

            float a = (target.x * sx + target.y * sy) / span;
            float b = (target.y * sx - target.x * sy) / span;
            for (int i = 0; i < QuadUVs.Length; i += 2)
            {
                float x = (QuadUVs[i] - grip.x) * width * flip;
                float y = (grip.y - QuadUVs[i + 1]) * height;
                vertices[i] = gripTarget.x + a * x - b * y;
                vertices[i + 1] = gripTarget.y + b * x + a * y;
            }

            return true;
        }

        private sealed class TextureBounds
        {
            private readonly Rect rect;
            internal TextureBounds(Rect rect) => this.rect = rect;
            internal Vector2 Sample(float x, float y) => new(rect.x + x * rect.width, rect.y + y * rect.height);
        }

        private static TextureBounds FindBounds(Texture2D texture)
        {
            if (texture.isReadable)
            {
                try
                {
                    int width = texture.width, height = texture.height;
                    Color32[] pixels = texture.GetPixels32();
                    int left = width, top = height, right = -1, bottom = -1;
                    for (int i = 0; i < pixels.Length; i++)
                    {
                        if (pixels[i].a < 48)
                        {
                            continue;
                        }

                        int x = i % width, y = height - 1 - i / width;
                        left = Math.Min(left, x);
                        right = Math.Max(right, x);
                        top = Math.Min(top, y);
                        bottom = Math.Max(bottom, y);
                    }

                    if (right > left && bottom > top)
                    {
                        return new TextureBounds(new Rect(left / (float)width, top / (float)height,
                            (right - left + 1f) / width, (bottom - top + 1f) / height));
                    }
                }
                catch (InvalidOperationException)
                {
                    // Some GPU textures report readability but have no CPU pixel data.
                }
                catch (UnityException)
                {
                    // Fall back to normalized texture coordinates for engine-managed textures.
                }
            }

            return new TextureBounds(new Rect(0, 0, 1, 1));
        }
    }
}
