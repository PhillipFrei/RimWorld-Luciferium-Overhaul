# Luzitech validation and runtime test plan

Implemented against the supplied RimWorld 1.6.4871 reference assembly and Core/Biotech/Royalty XML. Existing 1.6 and 1.7 metadata is retained; **1.7 runtime compatibility is unverified**. No game runtime tests were performed.

## Automated checks

- Compile the complete net472 mod against Krafs.Rimworld.Ref 1.6.4871.
- Existing static regression checks: original recipes, defaults, English labels, XML syntax.
- New static checks: exact new recipe quantities, shared Luciferium chemical and dose, AND DLC guards, texture paths, package identity and supported-version metadata.
- Executable pure-rule tests: withdrawal/redose eligibility, Biotech, movement bonus versus total, bounded settings, physical damage allowlist, age floor and children.
- Inspected provided game code for StatWorker calculation order, meditation/direct psyfocus paths, Bullet.Impact and Thing.TakeDamage.
- Confirmed inherited WorkSpeedGlobal factors in research, construction and both medical speed definitions. PsychicEntropyMax inherits PsychicSensitivity before gear offsets.

## Required in-game tests (not performed)

1. Test Core + Harmony, Biotech only, Royalty only, and Biotech + Royalty. Only Biotech enables Defense/Work; both DLCs enable Psycast. Check startup for XML and Harmony errors.
2. Craft every recipe at Drug Lab. Check exact ingredient counts and one output.
3. Consume each specialization, switch between all pairs and repeat the same pill. Exactly one specialization must remain through save/load. Confirm normal Luciferium replenishes the same need without changing specialization.
4. Reduce Luciferium need to zero. Confirm special bonuses deactivate, original withdrawal mood/pain/capacity loss, berserk/death remain. Redose and check restoration, including after saving during withdrawal.
5. Psycast: compare sensitivity, heat limit (with/without heat gear), heat dissipation, meditation with/without focus objects and positive direct psyfocus gain. Factor 10 each, never 100. Costs, range, psylink level unchanged; psyfocus still caps at 100%.
6. Work: compare general work, research, construction, tending, surgery and skill XP. Confirm one multiplier, no manipulation bonus and no direct quality/success-chance changes. Faster learning can indirectly improve skill-derived quality over time.
7. Defense: sample many melee attacks and ordinary bullet/arrow impacts. Configured dodge is a chance, not guaranteed prevention. Melee dodge also applies to surprise/busy targets. Ranged dodge converts a direct physical Bullet impact into a ground impact, with one roll for the entire impact. Explosions/area attacks and custom projectile classes are not covered by ranged dodge.
8. Check remaining physical hits from pawns/turrets deal half damage before armor. Physical allowlist: Bullet, Arrow, Blunt, Cut, Stab, Scratch, Bite, Bomb. No mitigation for fire, toxic effects, environmental damage or unknown mod damage types. Explosion damage from pawn/turret-instigated Bomb is reduced, never dodged as a blast.
9. Defense movement: the existing Luciferium Moving offset is multiplied (default +0.5 becomes +5.0); total pawn movement is not multiplied. Existing capacity/speed mechanics still apply. Combined Luciferium/Defense pain factor is 0.1 before other conditions; withdrawal disables this addition.
10. Check two biological years/day while supplied with a specialization, stop at existing target age, do not age up younger pawns. Ordinary Luciferium keeps its existing one-year default. Existing daily timer is reused; switching or redosing does not grant immediate age reversal.
11. Change every new slider, close/reopen and restart game. Reset must restore old and new defaults and clear existing healing filters. New multiplier ranges 1–10; dodge 0–95% in steps of five. Existing settings keys retained.
12. Repeat with the actual mod list and on 1.7 before asserting compatibility. Other mods changing stat dependencies, damage types or projectile implementations require separate verification.

## Packaging

Install ZIP root must be Litmitless-Luciferium-RimWorld-1.6. Keep local.luciferiumoverhaul, LuciferiumOverhaul.dll and the namespace. Never distribute game/reference DLLs or Harmony DLL. Preserve the user's actual About/PublishedFileId.txt in their individual package; do not commit it to the shared repository. No Workshop upload.

Crafting time is 9,000 work at Drug Lab with DrugProduction research, chosen because no new crafting time/research requirement was specified. Capsule textures use the agreed purple/blue/gold geometric design.
