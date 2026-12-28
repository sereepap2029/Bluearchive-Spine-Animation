using Verse;

namespace BlueArchive.SpineAnimation
{
    // A sidearm can own the active verb while the primary slot is empty or already restored.
    internal sealed class ShirokoRangedAttack
    {
        private const int ShootTicks = 21;
        private ThingWithComps shot;
        private int shotTick;

        internal void Clear() => shot = null;

        internal void Fired(ThingWithComps weapon, int tick)
        {
            shot = weapon;
            shotTick = tick;
        }

        internal float ShotTime(ThingWithComps weapon, int tick)
            => weapon != null && weapon == shot && (uint)(tick - shotTick) < ShootTicks
                ? (tick - shotTick) / 60f : -1f;

        private static ThingWithComps Gun(Thing weapon)
            => weapon is ThingWithComps { Destroyed: false, def.IsRangedWeapon: true } gun ? gun : null;

        private static ThingWithComps Source(Verb verb)
            => verb?.verbTracker != null && !verb.IsMeleeAttack ? Gun(verb.EquipmentSource) : null;

        internal ThingWithComps Resolve(Pawn pawn, int tick, out bool rangedAction)
        {
            rangedAction = false;
            var job = pawn.CurJob;
            var busy = pawn.stances?.curStance as Stance_Busy;
            if (pawn.carryTracker?.CarriedThing != null || job?.def?.neverShowWeapon == true
                || busy?.verb?.IsMeleeAttack == true || job?.def?.defName == "AttackMelee")
                return null;

            var primary = pawn.equipment?.Primary;
            var swap = job?.def?.defName == "ReequipSecondaryCombat" ? job.targetA.Thing : null;
            if (swap?.def.IsMeleeWeapon == true) return null;

            var active = Source(busy?.verb);
            var requested = Source(job?.verbToUse) ?? Gun(swap);
            var firing = ShotTime(shot, tick) >= 0f ? Gun(shot) : null;
            // A new warmup supersedes recoil. A cooldown can still belong to the previous weapon.
            if (busy is Stance_Cooldown)
            {
                if (requested == null && firing == null && primary?.def.IsMeleeWeapon == true)
                    return null;
                active = firing ?? requested ?? active;
            }
            var weapon = active ?? firing ?? requested;
            rangedAction = weapon != null || busy?.verb?.verbProps?.Ranged == true
                || job?.def?.defName == "AttackStatic";
            return weapon ?? Gun(primary);
        }
    }
}
