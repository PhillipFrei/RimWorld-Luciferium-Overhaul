using System;
namespace LuciferiumOverhaul
{
    // Pure rules shared with the executable regression tests.
    public static class LuzitechRules
    {
        public static float Factor(int value) => Math.Max(1, Math.Min(10, value));
        public static float Dodge(int value) => Math.Max(0, Math.Min(95, value)) / 100f;
        public static bool Supplied(bool biotech, bool high, float need) => biotech && high && need > 0.0001f;
        public static bool Physical(string name) => name == "Bullet" || name == "Arrow"
            || name == "Blunt" || name == "Cut" || name == "Stab" || name == "Scratch"
            || name == "Bite" || name == "Bomb";
        public static float AdditionalMovement(float existingBonus, int multiplier) => existingBonus * (Factor(multiplier) - 1f);
        public static long RejuvenatedAge(long age, long target, long ticksPerYear, int years)
            => age <= target ? age : Math.Max(target, age - ticksPerYear * years);
    }
}
