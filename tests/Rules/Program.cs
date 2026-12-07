using System;
using LuciferiumOverhaul;
class Program
{
    static void Check(bool ok, string name) { if (!ok) throw new Exception(name); }
    static void Main()
    {
        Check(!LuzitechRules.Supplied(true, true, 0), "Withdrawal must disable bonuses");
        Check(!LuzitechRules.Supplied(false, true, .9f), "Biotech guard");
        Check(!LuzitechRules.Supplied(true, false, .9f), "High required");
        Check(LuzitechRules.Supplied(true, true, .9f), "Redose resumes bonuses");
        Check(Math.Abs(.5f + LuzitechRules.AdditionalMovement(.5f, 10) - 5f) < .001f, "Multiply bonus, not total movement");
        Check(LuzitechRules.AdditionalMovement(.5f, 1) == 0f, "Slider minimum");
        Check(LuzitechRules.Factor(100) == 10 && LuzitechRules.Factor(-1) == 1, "Persisted multiplier bounds");
        Check(LuzitechRules.Dodge(90) == .9f && LuzitechRules.Dodge(100) == .95f, "Dodge bounds");
        foreach (var n in new[]{"Flame", "Burn", "Frostbite", "Toxic", "Rotting", "Deterioration", "Extinguish", "EMP", "Stun", "Smoke"})
            Check(!LuzitechRules.Physical(n), "Environmental/nonphysical exclusion: " + n);
        foreach (var n in new[]{"Bullet", "Arrow", "Blunt", "Cut", "Stab", "Scratch", "Bite", "Bomb"})
            Check(LuzitechRules.Physical(n), "Physical combat: " + n);
        Check(LuzitechRules.RejuvenatedAge(50*3600000L,21*3600000L,3600000,2)==48*3600000L,"Two years/day");
        Check(LuzitechRules.RejuvenatedAge(22*3600000L,21*3600000L,3600000,2)==21*3600000L,"Target clamp");
        Check(LuzitechRules.RejuvenatedAge(18*3600000L,21*3600000L,3600000,2)==18*3600000L,"Do not age children");
        Console.WriteLine("PASS: withdrawal/redose, DLC, movement, bounds, damage exclusions and age rules. Not a game runtime test.");
    }
}
