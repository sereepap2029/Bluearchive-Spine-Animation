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
        public Vector2 muzzle;
    }

    internal sealed class ShirokoDraftWeapon
    {
        internal const string MuzzleBone = "weapon-tip";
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
        private float meleeScale;
        private Vector2 aimSupport;
        private Vector2 muzzle = new(0.97f, 0.5f);
        private readonly ConditionalWeakTable<Skeleton, MeshAttachment> attachments = new();
        private volatile bool fitted;

        private ShirokoDraftWeapon(Texture2D texture, Color color, Vector2 grip, Vector2 support)
        {
            this.color = color;
            this.grip = grip;
            this.support = support;
            aimSupport = support;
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
                // Reverse the equipped texture's V direction while keeping the fit in image coordinates.
                originalWidth = texture.width, originalHeight = texture.height, u2 = 1, v = 1, v2 = 0
            };
        }

        internal bool Fitted => fitted;
        private bool twoHanded;
        internal string MeleeIdleClip => IdleFor(twoHanded);
        internal string MeleeSwingClip => SwingFor(twoHanded);
        internal static string IdleFor(bool twoHands) => twoHands ? "TwoHandedMeleeIdle" : "MeleeIdle";
        internal static string SwingFor(bool twoHands) => twoHands ? "TwoHandedMeleeSwing" : "MeleeSwing";

        // RimWorld has no universal hand-count field. Keep this choice local to the outfit.
        internal static bool UsesTwoHands(ThingDef def)
        {
            if (def.defName is "MeleeWeapon_LongSword" or "MeleeWeapon_Spear" or "MeleeWeapon_BreachAxe"
                or "MeleeWeapon_Warhammer" or "MeleeWeapon_PsyfocusStaff"
                or "MeleeWeapon_MonoSword" or "MeleeWeapon_MonoSwordBladelink"
                or "MeleeWeapon_PlasmaSword" or "MeleeWeapon_PlasmaSwordBladelink"
                or "MeleeWeapon_Zeushammer" or "MeleeWeapon_ZeusHammerBladelink")
            {
                return true;
            }
            return def.weaponTags?.Exists(tag => tag is "LongSword" or "Spear" or "TwoHanded" or "TwoHandedMelee") == true;
        }

        internal float GripAxisAngle => Mathf.Atan2(
            (grip.y - aimSupport.y) * region.height, (aimSupport.x - grip.x) * region.width) * Mathf.Rad2Deg;

        internal static ShirokoDraftWeapon TryCreate(ThingWithComps weapon, bool melee = false)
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

            if (melee)
            {
                TextureBounds silhouette = BoundsCache.GetValue(texture, FindBounds);
                // Core melee textures point right. The grip bone supplies the entire pose angle,
                // including the tilt that vanilla would otherwise add via equippedAngleOffset.
                if (UsesTwoHands(weapon.def))
                {
                    // Match the v2 hilt. Both hands are fixed on the handle, 73 units apart
                    // over a visible length of 788. The support hand is nearer the pommel.
                    const float primary = 0.17f;
                    const float rear = primary - 73f / 788f;
                    return new ShirokoDraftWeapon(texture, material.color,
                        silhouette.Sample(primary, 0.5f), silhouette.Sample(rear, 0.5f))
                    {
                        twoHanded = true
                    };
                }
                const float handle = 0.18f;
                const float blade = 1f - handle;
                return new ShirokoDraftWeapon(texture, material.color,
                    silhouette.Sample(handle, 0.5f), silhouette.Sample(blade, 0.5f))
                {
                    meleeScale = Mathf.Clamp(graphic.drawSize.x, 0.55f, 1.45f) * (blade - handle)
                };
            }

            foreach (ShirokoWeaponGripDef profile in DefDatabase<ShirokoWeaponGripDef>.AllDefsListForReading)
            {
                if (profile.weapon == weapon.def && (profile.support - profile.grip).sqrMagnitude > 0.0001f)
                {
                    return new ShirokoDraftWeapon(texture, material.color, profile.grip, profile.support)
                    {
                        muzzle = profile.muzzle.x > profile.support.x && profile.muzzle.x <= 1f
                            && profile.muzzle.y >= 0f && profile.muzzle.y <= 1f
                            ? profile.muzzle : BoundsCache.GetValue(texture, FindBounds).Muzzle
                    };
                }
            }

            TextureBounds bounds = BoundsCache.GetValue(texture, FindBounds);
            var result = new ShirokoDraftWeapon(texture, material.color,
                bounds.Sample(0.34f, 0.61f), bounds.Sample(0.69f, 0.51f)) { muzzle = bounds.Muzzle };
            // Estimate the hand span from the receiver height on long sprites so their muzzle can extend past the hands.
            float aspect = bounds.Aspect(texture);
            if (aspect > 3.5f)
            {
                float receiverSpan = Mathf.Max(0.12f, 0.35f * 3.5f / aspect);
                result.aimSupport = bounds.Sample(0.34f + receiverSpan, 0.51f);
            }
            return result;
        }

        internal void Apply(ISkeletonPose pose)
        {
            Fit(GetSkeleton(pose), false);
        }

        internal void ApplyMelee(ISkeletonPose pose)
        {
            Skeleton skeleton = GetSkeleton(pose);
            Slot slot = skeleton?.FindSlot(twoHanded ? "twohand-weapon" : "melee-weapon");
            Bone guide = skeleton?.FindBone(twoHanded ? "twohand-support-grip" : "melee-length");
            if (slot == null || guide == null || guide.Parent != slot.Bone)
            {
                fitted = false;
                return;
            }

            MeshAttachment mesh = attachments.GetValue(skeleton, CreateMesh);
            Vector2 target = twoHanded ? new Vector2(guide.X, guide.Y) : new Vector2(guide.Data.X * meleeScale, 0f);
            fitted = FitQuad(mesh.Vertices, region.width, region.height, grip, support, Vector2.zero, target, false);
            mesh.Triangles = FrontTriangles;
            slot.Attachment = fitted ? mesh : null;
        }

        internal static Skeleton GetSkeleton(ISkeletonPose pose)
            => RuntimeSkeleton?.DeclaringType.IsInstanceOfType(pose) == true
                ? RuntimeSkeleton.GetValue(pose) as Skeleton : null;

        internal static void ClearRangedSlots(Skeleton skeleton)
        {
            // Neither slot is keyed while aiming. A failed sidearm fit must not leave the old gun behind.
            if (skeleton.FindSlot(WeaponSlot) is Slot side) side.Attachment = null;
            if (skeleton.FindSlot("front-carry-held-weapon") is Slot front) front.Attachment = null;
        }

        internal void Fit(Skeleton skeleton, bool aiming)
        {
            Slot sideSlot = skeleton?.FindSlot(WeaponSlot);
            Slot frontSlot = skeleton?.FindSlot("front-carry-held-weapon");
            bool frontCarry = !aiming && frontSlot != null;
            Slot slot = frontCarry ? frontSlot : sideSlot;
            Bone main = skeleton?.FindBone(aiming ? "weapon-grip" : frontCarry ? "front-carry-draft-grip" : "draft-grip");
            Bone fore = skeleton?.FindBone(aiming ? "weapon-support" : frontCarry ? "front-carry-draft-support" : "draft-support");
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
            Slot otherSlot = frontCarry ? sideSlot : frontSlot;
            if (otherSlot?.Attachment == mesh)
            {
                otherSlot.Attachment = null;
            }
            bool rear = !aiming && supportX < gripX;
            fitted = FitQuad(mesh.Vertices, region.width, region.height, grip, aiming ? aimSupport : support,
                gripTarget, supportTarget, rear);
            if (fitted)
            {
                mesh.Triangles = rear ? RearTriangles : FrontTriangles;
                slot.Attachment = mesh;
                if (aiming)
                {
                    PlaceMuzzle(skeleton.FindBone(MuzzleBone), slot.Bone, mesh.Vertices);
                }
            }
            else if (slot.Attachment == mesh)
            {
                slot.Attachment = null;
            }
        }

        private void PlaceMuzzle(Bone tip, Bone attachmentBone, float[] vertices)
        {
            if (tip?.Parent == null)
            {
                return;
            }

            float x = vertices[0] + muzzle.x * (vertices[2] - vertices[0]) + muzzle.y * (vertices[6] - vertices[0]);
            float y = vertices[1] + muzzle.x * (vertices[3] - vertices[1]) + muzzle.y * (vertices[7] - vertices[1]);
            if (tip.Parent != attachmentBone)
            {
                attachmentBone.LocalToWorld(x, y, out float worldX, out float worldY);
                tip.Parent.WorldToLocal(worldX, worldY, out x, out y);
            }
            tip.X = x;
            tip.Y = y;
            tip.UpdateWorldTransform();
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
            internal readonly Vector2 Muzzle;
            internal TextureBounds(Rect rect, Vector2 muzzle)
            {
                this.rect = rect;
                Muzzle = muzzle;
            }
            internal Vector2 Sample(float x, float y) => new(rect.x + x * rect.width, rect.y + y * rect.height);
            internal float Aspect(Texture2D texture) => rect.width * texture.width / (rect.height * texture.height);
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
                        int muzzleTop = bottom, muzzleBottom = top;
                        int edgeStart = Math.Max(left, right - Math.Max(1, (right - left) / 80));
                        for (int y = top; y <= bottom; y++)
                        {
                            int row = (height - 1 - y) * width;
                            for (int x = edgeStart; x <= right; x++)
                            {
                                if (pixels[row + x].a >= 48)
                                {
                                    muzzleTop = Math.Min(muzzleTop, y);
                                    muzzleBottom = Math.Max(muzzleBottom, y);
                                    break;
                                }
                            }
                        }
                        return new TextureBounds(new Rect(left / (float)width, top / (float)height,
                            (right - left + 1f) / width, (bottom - top + 1f) / height),
                            new Vector2((right + 0.5f) / width, (muzzleTop + muzzleBottom + 1f) / (2f * height)));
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

            return new TextureBounds(new Rect(0, 0, 1, 1), new Vector2(0.97f, 0.5f));
        }
    }
}
