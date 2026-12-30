# RTFrontier — Mechanics Balance & Feasibility Review

Review target: design doc v3 (`Rogue_Trader_Side_Campaign_Design_Doc-v3.md`),
especially the locked companions (**T'au Fireblade**, **Ork Kommando**), the
provisional companions, and the tabletop **background** package.

This is a design/modding review, not a claim that the mechanics have been
implemented or playtested. The current repo is a compile-check scaffold: the
reference surface in `stubs/RTFrontier.GameStubs/GameStubs.cs` covers
`BlueprintCampaign` and manifests, not combat/ability systems. Feasibility
ratings below are therefore based on the design requirements and the capabilities
of the dependencies already gathered in `dependencies/src/` (blueprint patching,
origin/career patching, pet/formation expansion, outfit/visual overrides).

## 1. Summary Verdicts

| Area | Balance verdict | Feasibility | Main action |
|---|---|---|---|
| **T'au Fireblade — balance gauge** | Needs tuning; currently under-specified and prone to snowball or lockout | Medium | Define numeric bands, stack caps, decay, and lockout recovery |
| **Fireblade — ability overrides** | Directionally sound; Killing Blow + autofire and precision Overwatch are the two spike risks | Medium | Put cooldowns/once-per-round limits and reaction caps in the spec |
| **Fireblade — Drone Controller** | Over-scoped: seven modes + action mimicry + free Exploits is too much output/complexity | Medium–High (MVP Medium) | Ship 2–3 protocols; limit drone actions to one per round; make mode swaps clear |
| **Fireblade — T'au gear rule** | Fair concept, but could starve the character or become a no-op | Medium | Guarantee T'au gear cadence; make penalties partial, not total lockout |
| **Ork Kommando** | Good mirror of the gauge, but AP-venting and guaranteed crits need caps | Medium | Limit Get Stuck In! and ambush crit frequency; cap self-burn |
| **Provisional companions** | Mostly plausible, a few degenerate immunities/permanent shatters | Medium–High | Keep provisional; trim permanent effects and broad immunities |
| **Tabletop backgrounds + Minor Scion** | Good framing; requires a shared power budget so Minor Scion is not strictly better | Medium | Give every background a comparable skill/talent/contact budget |
| **Frontier-world campaign** | Coherent with the agent premise; local hub reduces scope vs multi-planet | Medium | Treat lighting/area work as Unity asset work, not code-only |

**Overall:** The locked Fireblade/Kommando concepts are viable, but the current
v3 text describes **effects and ceilings without numbers or usage limits**. That
is the biggest balance risk. The biggest feasibility risk is not the abilities
themselves — it is the Fireblade's persistent Drone companion with seven
protocols and action mimicry. Recommend an MVP cut for the drone and a tuning
pass on gauge/AP loops before production.

---

## 2. T'au Fireblade Deep Dive

### 2.1 What the spec currently says

The v3 spec gives the Fireblade:
- T'au Fire Caste origin: no penalty on T'au Support Systems/Pulse weapons;
  accuracy/jam penalties on Imperial gear unless Adaptability.
- Fireblade background: a Fury/Patience gauge with stacking bonuses/penalties;
  `Center Balance` resets the gauge and locks out at extremes.
- Overrides: `Killing Blow` (mobile ranged dash; autofire at high Fury),
  `Patient Hunter` (Overwatch cone; deadeye at high Patience),
  `For the Greater Good!` (team accuracy), `Mark` (marks a target for allied
  accuracy).
- Drone Controller: a persistent Drone with Gun, Marker, Shield, Command-Link,
  Guardian, Pulse Accelerator, and Grav-Inhibitor protocols; Gun Drone can mimic
  Fireblade actions; Marker Drone applies Operative Exploits.

### 2.2 Balance findings and tuning recommendations

#### A. Fury/Patience gauge (HIGH priority)

**Risks**
- "Stacking bonuses and penalties" without caps can snowball: damage/accuracy
  stacking plus autofire (`Killing Blow`) can delete priority targets in one turn.
- A hard lockout at both extremes can make the companion unplayable in long
  fights, or create a "do nothing" turn that feels punishing rather than tactical.
- If gauge state decays slowly or is easy to hold at one extreme, the intended
  balance choice collapses into "always pick the better side".
- Stacking team accuracy (`For the Greater Good!` + `Mark`) plus the Fireblade's
  own gauge bonuses multiplies party damage more than a single companion should.

**Recommended envelope (starting point for playtesting)**
- Gauge range `-100 (Fury) .. 0 (Neutral) .. +100 (Patience)`; start at 0.
- Typical gauge shift per ability: `+/-15` to `+/-20`.
- Max 4 stacks per side (stack value e.g. `+4% damage / +3% accuracy` Fury,
  `+3% accuracy / +4% crit confirmation` Patience — tune against vanilla
  Arch-Militant numbers).
- Soft cap at `+/-75`; lockout only at `+/-100`, and lockout should last
  **1 round**, then auto-decay to `+/-60` and restore the baseline kit. Never
  remove basic attacks or movement.
- `Center Balance`: 1 AP, returns gauge to 0, once per 2 rounds (or once per
  encounter); grants no offensive buff on the same turn.
- Add a small out-of-combat/end-of-encounter decay so state does not carry
  awkwardly between fights unless a talent explicitly preserves it.
- UI requirement: visible gauge, current side, stack count, and next lockout
  threshold. If this cannot be surfaced clearly on the HUD, the mechanic will
  feel opaque.

**Validation check:** in a 5-round combat, the Fireblade should not exceed the
locked Kommando or a vanilla Arch-Militant by more than roughly 10–15% total
damage contribution while also providing team accuracy; if it does, trim the
team buffs or autofire frequency first.

#### B. Killing Blow (mobile ranged dash + autofire) (HIGH priority)

**Risks**
- Dash + full autofire on one action is two strong effects (mobility + burst)
  with no downside written into the spec.
- If it inherits Charge's AP/cooldown without limits, it can be used every turn
  to kite while putting out burst damage.
- Ranged movement may bypass melee engagement rules depending on how Charge is
  patched; that can invalidate enemy melee archetypes.

**Recommendation**
- 2 AP, once per round (or 2-round cooldown); straight-line dash with path/LOS
  check; cannot pass through enemies/terrain.
- Fire a single shot by default. At high Fury, allow a **short burst** (e.g., 2
  shots or reduced-accuracy autofire), not a full unbounded autofire action.
- Triggering high-Fury burst should be a commitment: e.g., it adds Fury and
  imposes a 1-round cooldown.
- Explicitly decide opportunity-attack behavior: keep triggers against the
  Fireblade if it leaves melee (or grant an escape once per round via a talent),
  not both automatically.

**Feasibility:** Medium. Reusing/replacing Charge's targeting and movement logic
is plausible via blueprint patches and Harmony; the main work is validating
movement/targeting edge cases and reaction/AoO behavior, not creating new mesh
animation.

#### C. Patient Hunter (Overwatch cone + deadeye precision) (MEDIUM–HIGH priority)

**Risks**
- Overwatch cones can trivialize chokepoints if they trigger on every enemy
  action with no reaction cap.
- Stacking "deadeye precision" at high Patience with ally accuracy buffs and
  high-Fury burst gives the Fireblade both modes' best parts if switching is too
  cheap.
- Replacing `Endure` removes a defensive tool; if Patient Hunter is purely
  offensive, the class may be too fragile or, conversely, too safe behind
  Overwatch.

**Recommendation**
- 1 AP to enter; cone `60°`, range ~8 tiles, until start of next turn.
- Cap at **1–2 reactions per round** and require valid LOS/ammo.
- Deadeye at high Patience: modest bonus (e.g., ignore partial cover or `+10`
  accuracy on the first Overwatch shot), not a full damage multiplier.
- Cannot stack with any other Overwatch effect; switching stance should end the
  previous one and cost an action.

**Feasibility:** Medium–High. Overwatch/reaction hooks are engine-sensitive and
should be prototyped early against the real game assemblies. If cone-based
Overwatch proves invasive, a fallback is a single overwatch lane or a
`Patient Hunter` stance buff to standard attacks.

#### D. For the Greater Good! and Mark (MEDIUM priority)

**Risks**
- Two team accuracy tools plus gauge accuracy can overbuff a party with
  Arch-Militant/Bounty Hunter crit builds.
- If `Mark` is free on top of an attack, it is strictly good; if it replaces an
  attack, it needs to be worth the opportunity cost.

**Recommendation**
- `For the Greater Good!`: 1 AP, radius ~6, `+10` accuracy / small damage bonus
  for 1 round, 3-round cooldown, does not stack with itself.
- `Mark`: replaces an attack (or costs 1 AP), one marked target at a time,
  `+5` accuracy for allies against that target; recasting moves the mark.
- Keep total team accuracy contribution comparable to one vanilla Officer buff.

#### E. T'au Fire Caste gear rule (MEDIUM priority)

**Risks**
- If T'au pulse weapons/support systems are scarce or arrive late, the Fireblade
  is permanently penalized in a campaign whose loot is mostly Imperial/dynastic.
- If T'au gear is abundant, the Imperial penalty is a no-op and the origin is
  purely upside.
- "Jam" may need a custom status if the base game lacks a suitable universal
  jam mechanic; be careful not to introduce a frustrating random failure.

**Recommendation**
- Guarantee an early T'au pulse sidearm/rifle and at least one support-system
  choice in the Prologue or first hub vendor; make later T'au upgrades a
  predictable reward track.
- Imperial gear penalty should be **partial** (e.g., `-10` accuracy or reduced
  reliability), not "cannot equip"; Adaptability should remove the penalty or
  halve it.
- If jam is used, make it deterministic/telegraphed (e.g., on repeated autofire
  or a reload condition) rather than a low-probability frustrating proc.
- If `DPWeaponAssetPack` is unavailable, the documented fallback is custom
  blueprints reusing vanilla models plus Equipment Transmog visuals.

**Feasibility:** Medium. Custom weapon blueprints and restrictions are standard
blueprint work; the dependency is external pack availability and visual
fallback, not code risk.

#### F. Drone Controller (HIGH complexity — the main feasibility risk)

**Current scope:** one persistent Drone with **seven** protocols, some with active
abilities, passive auras, ally buffs, enemy debuffs, and "mimics Fireblade
actions"; Gun Drone adds extra attacks; Marker Drone applies Operative Exploits;
Command-Link relays abilities like a Servo-Skull.

**Balance risks**
- A persistent extra unit that acts every round is effectively an extra party
  member's damage and action economy. If the drone mimics Fireblade actions, the
  Fireblade's personal output is roughly doubled, which is far above one
  companion's budget.
- Marker Drone granting Operative Exploits to a non-Operative creates
  cross-archetype synergy that can be stronger than a dedicated Operative.
- Seven modes create a "tool for every problem" character: Shield/Guardian for
  defence, Command-Link for action economy, Grav-Inhibitor/Pulse Accelerator for
  control, Gun for damage, Marker for debuffs. Even if modes are swapped
  out of combat, the companion has no clear weakness.
- Persistent pets add pathfinding/AI/save-load/formation edge cases; if the
  drone is untargetable it is free value, if targetable it may die constantly
  and feel bad.

**Recommendation — MVP cut**
- Launch with **3 protocols**: Gun (damage), Shield (defence/cover), Marker
  (debuff) — or Gun/Marker/Command-Link if debuff support is preferred over
  defence.
- Treat the drone as a **sidekick with limited action economy**: one drone turn
  per round, 1 AP, base weapon damage around 40–50% of the Fireblade's, no full
  autofire, and no copying of the Fireblade's active abilities. At most 1 attack
  per round; no extra reactions.
- Drone HP/deflection scales with Fireblade level; if destroyed, redeploy with
  an out-of-combat cost or once-per-combat ability. Do not let drone deaths
  create unwinnable attrition loops.
- Protocol switching: out of combat free, in combat 1 AP with a 1-round cooldown;
  only one protocol active at a time.
- Gun Drone: reduced-damage pulse carbine shot (not "mimics Fireblade actions").
- Marker Drone: applies a single marked/exploit effect once per round on hit,
  with a cap and no stacking beyond existing Operative rules.
- Command-Link/Guardian/Pulse Accelerator/Grav-Inhibitor: post-MVP stretch goals
  if the first three are stable and fun.

**Feasibility:** Medium for a 3-protocol MVPs using pet/unit spawning, a simple
AI controller, and `RT_Formation_Fixer` for formation size. High for the full
seven-protocol, action-mimicking version; it requires custom AI, ability
delegation, save/load persistence, UI for protocols, and extensive edge-case
testing. Defer the full set until the game assemblies are available and the base
drone loop is proven.

### 2.3 Fireblade feasibility breakdown

| Component | Feasibility | Why / dependency |
|---|---|---|
| Custom gauge state + HUD | Medium | Needs Harmony state tracking + custom UI/status display; shared gauge component can also serve Kommando |
| Ability overrides (replace Charge/Endure/Taunting Scream/Sworn Enemy) | Medium | Blueprint patching + ability logic; verify replacement doesn't break progression/level-up ability lists |
| Ranged dash (Killing Blow) | Medium | Movement/targeting integration; test AoO, pathing, animation fallbacks |
| Overwatch cone (Patient Hunter) | Medium–High | Reaction/overwatch hooks are engine-sensitive; prototype early |
| Team buff + Mark | Medium | Blueprint buffs/markers are comparatively straightforward |
| T'au gear + penalties/Adaptability | Medium | Custom items/restrictions; `DPWeaponAssetPack` external reference or transmog fallback |
| Persistent Drone + protocols | Medium (MVP) / High (full) | Pet spawning, AI, save/load, formation cap (`RT_Formation_Fixer`), UI; seven protocols multiply scope |

**Recommended implementation order:** gauge + basic overrides → T'au gear rule →
single Gun/Shield/Marker drone MVP → Overwatch cone validation → stretch
protocols. This de-risks the two engine-sensitive pieces (reactions and pet AI)
before content is authored around them.

---

## 3. Ork Kommando Review

The mirrored Kunnin'/Brutal gauge reuses the Fireblade gauge component (good
feasibility), but several loops need caps:

- **Get Stuck In! (vents gauge to restore AP):** if venting can restore AP and
  the gauge can be refilled cheaply, it creates extra-action loops. Recommend
  once per round, restore 1 AP (not 2+), and require at least a threshold of
  gauge.
- **Rokkit Jump + Red Button Override:** mobility + AoE + free Choppa strike at
  high Brutal is a strong alpha/burst package. Add a 2-round cooldown, make the
  free strike once per combat (or only on a target hit by the blast), and define
  self-burn as non-lethal or capped (e.g., cannot reduce below 1 HP, or a modest
  fixed self-damage).
- **Kunnin' Ambush:** smoke + break target lock + guaranteed crit is very strong
  on demand, especially with Bounty Hunter crit talents. Recommend once per
  combat or 3-round cooldown, guaranteed crit only on the next attack, and
  verify smoke/LOS and AI target-lock patches are feasible in-engine.
- **Grot/Stikkbomb Rig:** Smokebomb/Tankbusta/Grot Oiler are reasonable;
  jam-clearing depends on whether a jam mechanic exists (see Fireblade note).
- **Narrative:** the betrayed Freebooter Warboss hook remains the strongest
  built-in rival/antagonist thread and fits the frontier-world setting.

**Feasibility:** Medium overall. Gauge and buffs are shared with the Fireblade;
Rokkit Jump/forced movement/smoke are the riskiest engine pieces; "breaks target
lock" may require AI/aggro patching rather than just a buff.

---

## 4. Provisional Companion Review

These remain provisional; the review flags what to trim if retained.

| Candidate | Balance issues | Feasibility notes | Suggested trim |
|---|---|---|---|
| **Ironhead Squat Prospector** | Permanent Armor/Deflection shatter on bosses; broad immunities; heavy armor + tools without Strength/Dodge penalty removes build tax | Medium–High; kitbash rig scaling is supported by ToyBox techniques; cover destruction needs map/cover hooks | Make shatter last for encounter (or limited stacks) rather than permanent; cap cover destruction per combat; make immunities conditional/talent-based |
| **Transubstantial Initiate** | Complete smoke/darkness/fog/blind immunity is a hard counter to those encounter types; extra Divination + Telepathy on Blade Dancer expands power budget; WP drain/armor bypass can invalidate bosses | Medium; psyker school access and custom resources need real game API validation; teleport/opportunity-attack bypass is engine-sensitive | Partial immunity or immunity only while Warp-Sight stance is active; scaling replaces (not adds) Blade Dancer stats; cap armor bypass/Willpower drain once per round; give bosses stagger immunity |
| **Ex-Militarum Vox-Operator** | Officer orders ignoring range/LOS removes the class's positioning weakness; off-map artillery and cover-ignore can trivialize encounters if spammable | Medium; zone targeting/AoE blueprints and smoke/lighting effects need testing | Keep orders LOS-free only within a vox-link radius or while stationary; give artillery limited uses/cooldown, scatter or friendly-fire risk; Danger Close a single marked attack per round |
| **Imperial Navy Breacher** | Broad knockback/prone/explosion immunity; shield-wall converting blocked hits to allied temp wounds can create infinite sustain; Bulkhead/charge combo can chain-control | Medium–High; Zealot base class availability should be verified against installed DLC/content before committing; directional cone/adjacency tracking needs custom logic | Immunity while shield equipped or as a save bonus; cap Hold the Bulkhead temp wounds per round; verify Zealot or use a base archetype that exists in the installed game |

---

## 5. Backgrounds and Minor Scion Review

The tabletop background list is strong for the new "agent of the dynasty"
premise, and `Minor Scion` fills a useful narrative niche without making the
player the heir. Two balance rules should be explicit:

1. **Shared power budget:** every background should grant a comparable package
   (e.g., 2–3 skill proficiencies, 1 thematic talent/feature, and 1 gear/contact
   hook). `Minor Scion` should get social/economic access and flexible picks
   **offset by obligations, rivals, or investigation hooks**, not extra combat
   stats. Avoid a "best in slot" background.
2. **Backgrounds are not full archetypes:** they should not duplicate a Tier-1
   archetype's combat kit. Keep them as narrative + skill/talent packages so
   any background can pair with any archetype.

**Feasibility:** Medium. The Archetype Framework dependency is the intended
registration path for custom background/career cards, and PlayableX shows how
non-standard origins were unlocked for the base game. Both need validation
against the installed game build (Archetype Framework is a manual Nexus download
and is not in `dependencies/src/`). The new code-side definitions in
`RTFrontierBackgrounds.cs` are data/metadata only; chargen integration remains
future work.

---

## 6. Frontier-World Setting Feasibility

The single frontier-world setting is simpler than a multi-planet tour:
- **Feasible:** reusing Janus/Vheabos VI/Kiava Gamma/Footfall/voidship tilesets
  with lighting/skybox/fog/prop changes; local hub + local deployment areas.
- **Needs Unity/asset work, not just C#:** scene assembly, navmesh, area enter
  points, lighting/weather, and bundle builds. The repo's Unity tooling
  (`RTModificationTemplate`) supports this, but it cannot be verified on this
  headless Linux environment without Unity/game install.
- **Risk:** ensure the campaign selector, localized title/description, and area
  transitions are validated against the live game build before relying on the
  `.jbp` skeleton.

---

## 7. Open Questions / Decisions Needed Before Implementation

1. What are the concrete numeric values and loop limits for the Fury/Patience
   and Kunnin'/Brutal gauges (stack caps, lockout duration, cooldowns)?
2. Does the live game build have a jam/overheat state suitable for T'au/Ork gear
   penalties, or must it be a custom status?
3. What is the MVP drone protocol list, and what is the drone's action-economy
   budget relative to the Fireblade?
4. Is `Zealot` available in the target game/DLC configuration for the
   provisional Navy Breacher?
5. Which backgrounds actually receive custom chargen cards, and what shared
   budget defines their skill/talent packages?

Until these are answered, the locked companions are **thematically and
architecturally viable**, but the Fireblade in particular should be treated as
**prototype-first**: validate the gauge, ranged dash, Overwatch cone, and a
3-protocol drone before expanding to the full seven-protocol Drone Controller.
