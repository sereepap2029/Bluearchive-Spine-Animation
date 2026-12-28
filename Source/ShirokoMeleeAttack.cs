using SpriteEvo.Runtime;
using Verse;

namespace BlueArchive.SpineAnimation
{
    // Sidearms can return to inventory between the attack notification and the next draw.
    // Keep the item used by this strike independent of the currently displayed primary.
    internal sealed class ShirokoMeleeAttack
    {
        internal int? Tick { get; private set; }
        private ThingWithComps item;
        private int? appliedTick;
        private int sampledTick;

        internal void Begin(int tick, ThingWithComps weapon)
        {
            Tick = tick;
            item = MeleeItem(weapon);
        }

        internal void Clear()
        {
            Tick = null;
            item = null;
            appliedTick = null;
        }

        private static ThingWithComps MeleeItem(ThingWithComps weapon)
            => weapon is { Destroyed: false, def.IsMeleeWeapon: true } ? weapon : null;

        private static ThingWithComps Source(Verb verb)
            => verb?.verbTracker != null ? MeleeItem(verb.EquipmentSource) : null;

        private ThingWithComps Resolve(Pawn pawn, out bool meleeStance)
        {
            var busy = pawn.stances?.curStance as Stance_Busy;
            Verb verb = busy?.verb;
            var job = pawn.CurJob;
            var swapTarget = job?.def?.defName == "ReequipSecondaryCombat"
                ? MeleeItem(job.targetA.Thing as ThingWithComps) : null;
            bool meleeVerb = verb?.IsMeleeAttack == true;
            // The previous gun's cooldown can outlive the switch to a melee sidearm.
            meleeStance = meleeVerb || swapTarget != null || job?.def?.defName == "AttackMelee"
                || (busy is Stance_Cooldown && MeleeItem(pawn.equipment?.Primary) != null);
            if (!meleeStance)
            {
                if (!Tick.HasValue) return null;
                if (verb != null)
                {
                    Clear();
                    return null;
                }
            }

            ThingWithComps source = meleeVerb ? Source(verb) : null;
            if (source == null && job?.verbToUse?.IsMeleeAttack == true)
                source = Source(job.verbToUse);

            var weapon = source ?? MeleeItem(item) ?? swapTarget ?? MeleeItem(pawn.equipment?.Primary);
            if (Tick.HasValue) item = weapon;
            return weapon;
        }

        internal bool TryPlay(Pawn pawn, ISkeletonController body, ThingWithComps visibleMelee, bool moving,
            int tick, out ThingWithComps equipment, out bool meleeStance)
        {
            equipment = Resolve(pawn, out meleeStance) ?? visibleMelee;
            if (Tick is int started)
            {
                bool twoHands = equipment != null && ShirokoDraftWeapon.UsesTwoHands(equipment.def);
                string swing = ShirokoDraftWeapon.SwingFor(twoHands);
                float elapsed = (uint)(tick - started) / 60f;
                if (body.TryGetAnimationDuration(swing, out float duration) && elapsed < duration)
                {
                    bool restart = body.CurrentAnimation != swing || appliedTick != started;
                    if (restart && !body.SetAnimation(0, swing, false, 0f))
                        return Guard(body, twoHands);
                    if (restart || sampledTick != tick)
                    {
                        body.SetTrackTime(0, elapsed);
                        sampledTick = tick;
                        appliedTick = started;
                    }
                    return true;
                }

                // Do not keep drawing a holstered weapon once its recovery ends.
                Clear();
                equipment = Resolve(pawn, out meleeStance) ?? visibleMelee;
            }

            if (moving || (!meleeStance && (equipment == null || !pawn.Drafted
                || pawn.stances?.FullBodyBusy == true || pawn.Drawer.renderer.CurAnimation != null)))
                return false;

            return Guard(body, equipment != null && ShirokoDraftWeapon.UsesTwoHands(equipment.def));
        }

        private static bool Guard(ISkeletonController body, bool twoHands)
        {
            string idle = ShirokoDraftWeapon.IdleFor(twoHands);
            return body.CurrentAnimation == idle || body.SetAnimation(0, idle, true, 0f);
        }
    }
}
