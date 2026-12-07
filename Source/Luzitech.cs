using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace LuciferiumOverhaul
{
    public static class Luzitech
    {
        public static LOSettings Settings => LoadedModManager.GetMod<LOMod>().GetSettings<LOSettings>();
        public static bool Supplied(Pawn pawn)
        {
            if (!ModsConfig.BiotechActive || pawn?.health?.hediffSet == null) return false;
            var needDef = DefDatabase<NeedDef>.GetNamedSilentFail("Chemical_Luciferium");
            return LuzitechRules.Supplied(ModsConfig.BiotechActive,
                pawn.health.hediffSet.hediffs.Any(h => h.def.defName == "LuciferiumHigh"),
                needDef == null ? 0f : pawn.needs?.TryGetNeed(needDef)?.CurLevel ?? 0f);
        }
        public static string Active(Pawn pawn)
        {
            if (!Supplied(pawn)) return null;
            var h = pawn.health.hediffSet.hediffs.OfType<Hediff_Luzitech>().FirstOrDefault();
            if (h == null || (h.def.defName == "LO_LuzitechPsycast" && !ModsConfig.RoyaltyActive)) return null;
            return h.def.defName;
        }
        public static bool Is(Pawn pawn, string kind) => Active(pawn) == "LO_Luzitech" + kind;
        public static float Factor(int value) => LuzitechRules.Factor(value);
        public static float Dodge(int value) => LuzitechRules.Dodge(value);
        // Explicit physical damage allowlist excludes fire, poison, hunger, weather and disease.
        public static bool Combat(DamageInfo info) => info.Instigator != null
            && (info.Instigator is Pawn || info.Instigator is Building_Turret)
            && Physical(info.Def?.defName);
        public static bool Physical(string name) => LuzitechRules.Physical(name);
    }

    public class IngestionOutcomeDoer_Luzitech : IngestionOutcomeDoer
    {
        public string specialization;
        protected override void DoIngestionOutcomeSpecial(Pawn pawn, Thing ingested, int ingestedCount)
        {
            if (!ModsConfig.BiotechActive || (specialization == "LO_LuzitechPsycast" && !ModsConfig.RoyaltyActive)) return;
            var def = DefDatabase<HediffDef>.GetNamedSilentFail(specialization);
            if (def == null || pawn?.health == null) return;
            foreach (var old in pawn.health.hediffSet.hediffs.OfType<Hediff_Luzitech>().ToList())
                pawn.health.RemoveHediff(old);
            pawn.health.AddHediff(def);
        }
    }

    public class Hediff_Luzitech : Hediff
    {
        private readonly HediffStage inactive = new HediffStage();
        private readonly HediffStage defense = new HediffStage();
        private bool wasActive;
        private int lastMovement;
        public override bool ShouldRemove => false;
        public override HediffStage CurStage
        {
            get
            {
                if (def.defName != "LO_LuzitechDefense" || !Luzitech.Supplied(pawn)) return inactive;
                var high = pawn.health.hediffSet.hediffs.FirstOrDefault(h => h.def.defName == "LuciferiumHigh");
                var moving = DefDatabase<PawnCapacityDef>.GetNamedSilentFail("Moving");
                float bonus = high?.CurStage?.capMods?.FirstOrDefault(c => c.capacity == moving)?.offset ?? 0f;
                defense.capMods = new List<PawnCapacityModifier> {
                    new PawnCapacityModifier { capacity = moving, offset = LuzitechRules.AdditionalMovement(bonus, Luzitech.Settings.luzitechMovementFactor) }
                };
                // Replace the existing luciferium pain factor with 0.1 overall.
                float baseline = high?.CurStage?.painFactor ?? 1f;
                defense.painFactor = baseline > 0f ? 0.1f / baseline : 1f;
                return defense;
            }
        }
        public override void PostTickInterval(int delta)
        {
            base.PostTickInterval(delta);
            bool active = Luzitech.Supplied(pawn);
            int movement = Luzitech.Settings.luzitechMovementFactor;
            if (active != wasActive || movement != lastMovement)
            {
                wasActive = active; lastMovement = movement;
                pawn.health.Notify_HediffChanged(this);
            }
        }
    }

    [StaticConstructorOnStartup]
    public static class LuzitechStartup
    {
        static LuzitechStartup() { new Harmony("local.luciferiumoverhaul.luzitech").PatchAll(typeof(LuzitechStartup).Assembly); }
    }

    // Only the root work stat is multiplied. Research, construction and medical stats
    // already inherit WorkSpeedGlobal in the supplied 1.6 definitions.
    [HarmonyPatch(typeof(StatWorker), nameof(StatWorker.GetValue), new Type[] { typeof(StatRequest), typeof(bool) })]
    public static class LuzitechStats
    {
        public static void Postfix(StatDef ___stat, StatRequest req, ref float __result)
        {
            var pawn = req.Thing as Pawn;
            string active = Luzitech.Active(pawn);
            if (active == null) return;
            var s = Luzitech.Settings;
            string stat = ___stat.defName;
            if (active == "LO_LuzitechWork")
            {
                if (stat == "WorkSpeedGlobal") __result *= Luzitech.Factor(s.luzitechWorkFactor);
                else if (stat == "GlobalLearningFactor") __result *= Luzitech.Factor(s.luzitechLearningFactor);
            }
            else if (active == "LO_LuzitechPsycast")
            {
                if (stat == "PsychicSensitivity" || stat == "PsychicEntropyRecoveryRate" || stat == "PsychicEntropyMax")
                    __result *= Luzitech.Factor(s.luzitechPsychicFactor);
            }
            else if (active == "LO_LuzitechDefense" && stat == "MeleeDodgeChance")
                __result = Luzitech.Dodge(s.luzitechMeleeDodgePercent);
        }
    }

    // Remove only the inherited sensitivity multiplier before finalizing heat capacity;
    // then multiply the complete capacity once, including gear offsets.
    [HarmonyPatch(typeof(StatWorker), nameof(StatWorker.GetValueUnfinalized))]
    public static class LuzitechHeatBase
    {
        public static void Postfix(StatDef ___stat, StatRequest req, ref float __result)
        {
            if (___stat.defName == "PsychicEntropyMax" && Luzitech.Is(req.Thing as Pawn, "Psycast")
                && ___stat.statFactors != null && ___stat.statFactors.Any(s => s.defName == "PsychicSensitivity"))
                __result /= Luzitech.Factor(Luzitech.Settings.luzitechPsychicFactor);
        }
    }

    [HarmonyPatch(typeof(MeditationUtility), nameof(MeditationUtility.PsyfocusGainPerTick))]
    public static class LuzitechMeditation
    {
        public static void Postfix(Pawn pawn, ref float __result)
        {
            if (Luzitech.Is(pawn, "Psycast")) __result *= Luzitech.Factor(Luzitech.Settings.luzitechPsychicFactor);
        }
    }
    [HarmonyPatch(typeof(Pawn_PsychicEntropyTracker), nameof(Pawn_PsychicEntropyTracker.OffsetPsyfocusDirectly))]
    public static class LuzitechFocusGain
    {
        public static void Prefix(Pawn ___pawn, ref float offset)
        {
            if (offset > 0f && Luzitech.Is(___pawn, "Psycast")) offset *= Luzitech.Factor(Luzitech.Settings.luzitechPsychicFactor);
        }
    }
    [HarmonyPatch(typeof(Verb_MeleeAttack), "GetDodgeChance")]
    public static class LuzitechMelee
    {
        public static void Postfix(LocalTargetInfo target, ref float __result)
        {
            if (Luzitech.Is(target.Thing as Pawn, "Defense")) __result = Luzitech.Dodge(Luzitech.Settings.luzitechMeleeDodgePercent);
        }
    }
    // One roll per direct projectile impact, including its extra damage components.
    // A dodge becomes a ground impact, preserving projectile disposal and environmental effects.
    [HarmonyPatch(typeof(Bullet), "Impact")]
    public static class LuzitechRanged
    {
        public static void Prefix(Bullet __instance, ref Thing hitThing, bool blockedByShield)
        {
            if (!blockedByShield && Luzitech.Physical(__instance.DamageDef.defName)
                && Luzitech.Is(hitThing as Pawn, "Defense") && Rand.Chance(Luzitech.Dodge(Luzitech.Settings.luzitechRangedDodgePercent)))
                hitThing = null;
        }
    }
    [HarmonyPatch(typeof(Thing), nameof(Thing.TakeDamage))]
    public static class LuzitechDamage
    {
        public static void Prefix(Thing __instance, ref DamageInfo dinfo)
        {
            if (Luzitech.Is(__instance as Pawn, "Defense") && Luzitech.Combat(dinfo)) dinfo.SetAmount(dinfo.Amount * 0.5f);
        }
    }
}
