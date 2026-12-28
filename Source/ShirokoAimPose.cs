using System;
using System.Runtime.CompilerServices;
using Spine;
using SpriteEvo.Runtime;
using UnityEngine;

namespace BlueArchive.SpineAnimation
{
    internal sealed class ShirokoAimPose
    {
        internal const string AimClip = "Aim";
        internal const string ShootClip = "Shoot";
        internal const string PitchClip = "AimPitch";
        private readonly ShirokoDraftWeapon weapon;
        private readonly ConditionalWeakTable<Skeleton, Rig> rigs = new();
        private volatile Frame frame;

        internal ShirokoAimPose(ShirokoDraftWeapon weapon) => this.weapon = weapon;

        internal static float LocalHeading(float aimAngle, bool mirrored)
            => Mathf.DeltaAngle(0f, mirrored ? 90f + aimAngle : 90f - aimAngle);

        internal bool Update(float heading, float aimTime, float shotTime)
        {
            Frame current = frame;
            if (current != null && Math.Abs(current.Heading - heading) < 0.001f
                && current.AimTime == aimTime && current.ShotTime == shotTime)
            {
                return false;
            }

            frame = new Frame(heading, aimTime, shotTime);
            return true;
        }

        internal void Apply(ISkeletonPose pose)
        {
            Skeleton skeleton = ShirokoDraftWeapon.GetSkeleton(pose);
            Frame input = frame;
            if (skeleton != null && input != null
                && rigs.GetValue(skeleton, rig => new Rig(rig)).Apply(input, weapon?.GripAxisAngle ?? 0f))
            {
                if (weapon != null)
                    weapon.Fit(skeleton, true);
                else
                    ShirokoDraftWeapon.ClearRangedSlots(skeleton);
            }
            else
            {
                weapon?.Fit(null, true);
            }
        }

        private sealed class Frame
        {
            internal readonly float Heading;
            internal readonly float AimTime;
            internal readonly float ShotTime;

            internal Frame(float heading, float aimTime, float shotTime)
            {
                Heading = heading;
                AimTime = aimTime;
                ShotTime = shotTime;
            }
        }

        private sealed class Rig
        {
            private readonly Skeleton skeleton;
            private readonly Spine.Animation aim;
            private readonly Spine.Animation shoot;
            private readonly Spine.Animation pitch;
            private readonly Bone grip;
            private readonly Bone support;
            private readonly Bone torso;
            private readonly Bone head;
            private readonly Arm near;
            private readonly Arm far;
            private readonly Bone leftSleeve;
            private readonly Bone rightSleeve;
            private readonly LocalPose restGrip;
            private readonly LocalPose restTorso;
            private readonly LocalPose restHead;
            private readonly LocalPose restLeftSleeve;
            private readonly LocalPose restRightSleeve;

            internal Rig(Skeleton skeleton)
            {
                this.skeleton = skeleton;
                aim = skeleton.Data.FindAnimation(AimClip);
                shoot = skeleton.Data.FindAnimation(ShootClip);
                pitch = skeleton.Data.FindAnimation(PitchClip);
                grip = skeleton.FindBone("weapon-grip");
                support = skeleton.FindBone("weapon-support");
                torso = grip?.Parent;
                head = skeleton.FindBone("head");
                near = Arm.Find(skeleton, "near");
                far = Arm.Find(skeleton, "far");
                leftSleeve = skeleton.FindBone("draft-left-sleeve");
                rightSleeve = skeleton.FindBone("draft-right-sleeve");
                if (aim != null)
                {
                    Sample(aim, 0f);
                }

                restGrip = new LocalPose(grip);
                restTorso = new LocalPose(torso);
                restHead = new LocalPose(head);
                restLeftSleeve = new LocalPose(leftSleeve);
                restRightSleeve = new LocalPose(rightSleeve);
            }

            internal bool Apply(Frame frame, float textureAxis)
            {
                bool rear = leftSleeve != null && rightSleeve != null;
                if (aim == null || shoot == null || pitch == null || grip == null || support == null || torso == null
                    || head == null || (!rear && (near == null || far == null)))
                {
                    return false;
                }

                bool firing = frame.ShotTime >= 0f && frame.ShotTime < shoot.Duration;
                Sample(firing ? shoot : aim, firing ? frame.ShotTime : frame.AimTime % aim.Duration);
                LocalPose gripMotion = new LocalPose(grip).OffsetFrom(restGrip);
                LocalPose torsoMotion = new LocalPose(torso).OffsetFrom(restTorso);
                LocalPose headMotion = new LocalPose(head).OffsetFrom(restHead);
                LocalPose leftMotion = new LocalPose(leftSleeve).OffsetFrom(restLeftSleeve);
                LocalPose rightMotion = new LocalPose(rightSleeve).OffsetFrom(restRightSleeve);

                // This timeline samples the approved poses by angle. The game clock drives Aim and Shoot separately.
                float angle = rear ? Mathf.DeltaAngle(90f, frame.Heading) : frame.Heading;
                Sample(pitch, (Mathf.Clamp(angle, -90f, 90f) + 90f) * (pitch.Duration / 180f));
                torsoMotion.AddTo(torso);
                headMotion.AddTo(head);
                leftMotion.AddTo(leftSleeve);
                rightMotion.AddTo(rightSleeve);

                Vector2 recoil = Rotate(gripMotion.Position, angle);
                grip.X += recoil.x;
                grip.Y += recoil.y;
                skeleton.UpdateWorldTransform(Skeleton.Physics.Pose);
                float axis = Heading(Position(support));
                grip.Rotation = Mathf.DeltaAngle(
                    torso.WorldRotationX + axis - textureAxis, frame.Heading + gripMotion.Rotation);

                if (!rear)
                {
                    near.Reach(grip, recoil);
                    far.Reach(grip, recoil);
                }

                skeleton.UpdateWorldTransform(Skeleton.Physics.Pose);
                return true;
            }

            private void Sample(Spine.Animation clip, float time)
                => clip.Apply(skeleton, 0f, time, false, null, 1f, MixBlend.Setup, MixDirection.In);
        }

        private sealed class Arm
        {
            private readonly Bone upper;
            private readonly Bone elbow;
            private readonly Bone hand;
            private readonly Vector2 upperRest;
            private readonly Vector2 forearmRest;

            private Arm(Bone upper, Bone elbow, Bone hand, Bone wrist)
            {
                this.upper = upper;
                this.elbow = elbow;
                this.hand = hand;
                upperRest = new Vector2(elbow.Data.X, elbow.Data.Y);
                forearmRest = new Vector2(wrist.Data.X, wrist.Data.Y);
            }

            internal static Arm Find(Skeleton skeleton, string side)
            {
                Bone upper = skeleton.FindBone("aim-upper-" + side);
                Bone elbow = skeleton.FindBone("aim-forearm-" + side);
                Bone hand = skeleton.FindBone("aim-hand-wrist-" + side);
                Bone wrist = skeleton.FindBone("aim-sleeve-wrist-" + side);
                return upper != null && elbow != null && hand != null && wrist != null
                    ? new Arm(upper, elbow, hand, wrist) : null;
            }

            internal void Reach(Bone grip, Vector2 recoil)
            {
                upper.X += recoil.x * 0.28f;
                upper.Y += recoil.y * 0.28f;
                Vector2 fromGrip = Position(hand);
                if (hand.Parent != grip)
                {
                    fromGrip += Position(hand.Parent);
                }

                Vector2 target = Position(grip) + Rotate(fromGrip, grip.Rotation) - Position(upper);
                float distance = target.magnitude;
                float segmentA = upperRest.magnitude;
                float segmentB = forearmRest.magnitude;
                float reach = segmentA + segmentB;
                if (distance < reach * 0.008f)
                {
                    return;
                }

                float proportion = Mathf.Clamp01((distance / reach - 0.66f) / 0.34f);
                float stretch = 0.94f + 0.15f * proportion * proportion * (3f - 2f * proportion);
                stretch = Mathf.Min(distance / (Math.Abs(segmentA - segmentB) + reach * 0.004f),
                    Mathf.Max(stretch, distance / reach + 0.008f));
                float a = segmentA * stretch;
                float b = segmentB * stretch;
                float along = (a * a - b * b + distance * distance) / (2f * distance);
                float across = Mathf.Sqrt(Mathf.Max(0f, a * a - along * along));
                Vector2 forward = target / distance;
                Vector2 bend = forward * along + new Vector2(forward.y, -forward.x) * across;
                upper.Rotation = Mathf.DeltaAngle(Heading(upperRest), Heading(bend));
                upper.ScaleX = stretch;
                upper.ScaleY = stretch;
                elbow.Rotation = Mathf.DeltaAngle(Heading(forearmRest) + upper.Rotation, Heading(target - bend));
            }
        }

        private readonly struct LocalPose
        {
            internal readonly Vector2 Position;
            internal readonly float Rotation;

            internal LocalPose(Bone bone) : this(bone == null ? Vector2.zero : ShirokoAimPose.Position(bone), bone?.Rotation ?? 0f) { }

            private LocalPose(Vector2 position, float rotation)
            {
                Position = position;
                Rotation = rotation;
            }

            internal LocalPose OffsetFrom(LocalPose rest)
                => new LocalPose(Position - rest.Position, Mathf.DeltaAngle(rest.Rotation, Rotation));

            internal void AddTo(Bone bone)
            {
                if (bone != null)
                {
                    bone.X += Position.x;
                    bone.Y += Position.y;
                    bone.Rotation += Rotation;
                }
            }
        }

        private static Vector2 Position(Bone bone) => new Vector2(bone.X, bone.Y);
        private static float Heading(Vector2 vector) => Mathf.Atan2(vector.y, vector.x) * Mathf.Rad2Deg;

        private static Vector2 Rotate(Vector2 vector, float angle)
        {
            float radians = angle * Mathf.Deg2Rad;
            float sin = Mathf.Sin(radians);
            float cos = Mathf.Cos(radians);
            return new Vector2(vector.x * cos - vector.y * sin, vector.x * sin + vector.y * cos);
        }
    }
}
