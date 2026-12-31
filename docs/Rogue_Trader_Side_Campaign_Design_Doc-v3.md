# Warhammer 40,000: Rogue Trader — Frontier Side Campaign

**Design & Modding Specification — Version 3.0**

An Act-length standalone side campaign inspired by *Siege of Dragonspear*. The
player is an **agent of a Rogue Trader dynasty**, not a member or heir of the
dynasty, and the campaign's main setting is a single **frontier world**.

Changes in v3 (supersedes v2):
- The player is an **agent/retainer of a Rogue Trader dynasty**, not the
  dynasty's Rogue Trader, heir, or warrant holder.
- Player **backgrounds follow the tabletop Rogue Trader options** — Void-Master,
  Seneschal, Arch-Militant, Astropath Transcendent, Navigator, Explorator,
  Missionary — plus the custom **Minor Scion** (a minor cousin or by-blow).
- Companions: only the **T'au Fireblade** and **Ork Kommando** are locked. The
  other four slots are provisional candidates and may shift.
- **Main setting: a frontier world.** The campaign's hub and deployments are
  rooted in one frontier world rather than a tour of multiple planets.

---

## 1. Campaign Scope & Technical Architecture

### Player Role — Agent of the Dynasty

The player is a trusted operative and retainer of a Rogue Trader dynasty. The
dynasty's Rogue Trader — the warrant holder — is an NPC patron; the player does
not hold the Warrant of Trade, does not inherit it, and does not command the
dynasty as its Lord Captain. The campaign is about what an agent is willing to
do, and what they can become, while serving (or quietly shaping) a great house's
interests on the frontier. Backgrounds decide what kind of agent the player is;
the **Minor Scion** background adds a blood tie without making the player the
heir or the Rogue Trader.

### Main Setting — The Frontier World

The campaign takes place primarily on **one frontier world** on the Koronus
fringe: a contested, partially settled world of frontier ports, outposts,
wilderness, xenos ruins, and rival claims. The persistent Central Hub is a
frontier settlement/station on that world (the dynasty's foothold), and the
campaign's deployments are regions, sites, and local expeditions on or directly
around the frontier world — not a multi-planet tour or a 3D sector-map crawl.
Streamlined travel uses a local frontier mission map / vox board on the hub that
transitions directly between `BlueprintAreaEnterPoint` scenes.

### Native Campaign Entry (BlueprintCampaign)

Registering a custom `BlueprintCampaign` asset enables the native campaign
selector on the New Game screen, isolating all mod etudes, quest flags, and
party rosters from vanilla Acts 1–5.

### Hub-and-Spoke Pacing

Follows a tight, replayable chapter loop:
1. Linear Prologue on the frontier world.
2. Persistent Central Hub — the dynasty's frontier-world settlement/station.
3. 3–4 frontier-world deployments (outposts, wilderness regions, ruins, or
   local sites; 1–2 maps each).
4. Multi-stage finale on the frontier world.

### Asset Repurposing & Visual Kitbashing

Existing tilesets suited to a frontier world — Janus, Vheabos VI, Kiava Gamma,
Footfall, and Voidship decks — are transformed through altered lighting,
skyboxes, weather fog, and xenos prop dressing. Non-standard characters (Ork
Kommando; a Squat kitbash if that provisional companion is retained) use scaled
human/Astartes rigs with swapped helmets, armor meshes, and existing animation
sets.

---

## 2. Character Creation: Tabletop Backgrounds

The player creates an **agent of the Rogue Trader dynasty**. Backgrounds follow
the tabletop *Rogue Trader* career options and each grants a narrative tie to
the dynasty plus a focused package of skills, talents, and starting gear.
Backgrounds are not locked to a single combat archetype; each should support
multiple builds.

| Background | Tabletop source | Role in the dynasty | Core fantasy / mechanical focus |
|---|---|---|---|
| **Void-Master** | Rogue Trader Core (Void-Master) | Fleet liaison, boarding officer, void-combat specialist | Shipboard command, Pilot/Gunnery, void combat and zero-g, boarding actions, crew leadership |
| **Seneschal** | Rogue Trader Core (Seneschal) | Steward, spymaster, quartermaster, trader | Commerce, logistics, Intrigue, information networks, managing the dynasty's holdings |
| **Arch-Militant** | Rogue Trader Core (Arch-Militant) | Master-at-arms and bodyguard of the dynasty's agents | Personal combat, heavy weapons, melee, command and protection |
| **Astropath Transcendent** | Rogue Trader Core (Astropath Transcendent) | Soul-bound astropath and warp-communications link | Astropathy, Telepathy and Divination, warp lore; soul-bound to the dynasty's Choir |
| **Navigator** | Rogue Trader Core (Navigator) | Navigator of the dynasty's house | Warp navigation, the Third Eye, void survival, Navigator powers |
| **Explorator** | Rogue Trader Core (Explorator) | Mechanicus tech-priest attached to the dynasty | Tech-Use, augmetics, salvage, xenotech analysis, machine rites |
| **Missionary** | Rogue Trader Core (Missionary) | Ecclesiarchy confessor and firebrand | Oratory, faith, warp lore, fear and inspiration, converting the frontier |
| **Minor Scion** | RTFrontier custom | A minor cousin or by-blow of the Rogue Trader dynasty | Not the heir and not the warrant holder: carries the family name (or a quiet claim to it), a modest stipend, and social access — along with family obligations, rivals, and entanglements. Flexible skill/talent picks and a dynasty contact edge |

**Not a player background:** the tabletop *Rogue Trader* career belongs to the
player's NPC patron, who holds the Warrant of Trade. If a tabletop option is
referenced in UI text, label it as the dynasty's Rogue Trader rather than a
player choice.

**Implementation notes:** register background cards through the Archetype
Framework if custom career/background cards are required, and keep every
background's localization keys and identifiers stable in
`src/RTFrontier/Campaign/RTFrontierBackgrounds.cs` and
`Assets/Modifications/RTFrontier/Localization/enGB.json`.

---

## 3. Companion Roster: Two Locked Companions + Provisional Slots

Only two companions are locked in scope. The remaining roster is intentionally
open: candidates below are provisional and may be reworked, swapped, or cut as
the campaign develops.

### Locked Companion 1 — T'au Fireblade (Dakon-Style Traditionalist)

- **Tabletop source:** Rogue Trader (Fire Warrior)
- **Base class:** Warrior → Arch-Militant
- **Role:** Mobile mid-range skirmisher
- **Origin:** FEL +5, WP +5, PER +5, WS -5 | Background: BS +5, AGI +5
- **Origin — T'au Fire Caste:** Equips T'au Support Systems and Pulse weaponry
  without penalty; suffers accuracy/jam penalties on Imperial gear unless taking
  the Adaptability talent.
- **Background — Fireblade (Balance Mechanic):** Abilities shift a central
  gauge toward Fury or Patience, granting stacking bonuses and penalties. An
  active Center Balance ability resets the gauge, locking out if pushed too far
  to either extreme.
- **Ability overrides:** Killing Blow replaces Charge (mobile ranged dash;
  triggers autofire at high Fury). Patient Hunter replaces Endure (sets an
  Overwatch cone; grants deadeye precision at high Patience). For the Greater
  Good! replaces Taunting Scream, and Mark replaces Sworn Enemy (applies allied
  accuracy bonuses).
- **Gear slot — Drone Controller:** Grants a persistent Drone companion whose
  active and passive behaviors shift via sidegrade protocols: Gun Drone
  (suppressive dual pulse carbines + mimics Fireblade actions), Marker Drone
  (applies Operative Exploits), Shield Drone, Command-Link Drone (relays
  abilities like a Servo-Skull), Guardian, Pulse Accelerator, and Grav-Inhibitor.

### Locked Companion 2 — Ork Kommando (Betrayed Freebooter Outcast)

- **Tabletop source:** Rogue Trader (Freebooter)
- **Base class:** Soldier → Bounty Hunter / Master Tactician
- **Role:** Close-quarters ambush and Stormboy skirmisher
- **Origin:** STR +5, TGH +5, AGI +5, INT -5
- **Origin — Ork Freebooter Outcast:** Uses Ork Choppas, Shootas, and heavy
  weapons without penalty; suffers accuracy and jam penalties on refined
  Imperial or Aeldari gear without an Improvised Tinkering talent.
- **Background — Kommando / Stormboy (Mirrored Balance):** Mirrors the
  Fireblade's gauge by shifting between Kunnin' (stealth, cover efficiency, and
  armor penetration on flanked targets) and Brutal (melee damage, crit chance,
  and movement). Get Stuck In! vents excess gauge to restore AP.
- **Ability overrides:** Rokkit Jump replaces Run and Gun (launches to a target
  tile via jump arc with concussive AoE fire damage; high Brutal triggers Red
  Button Override for a larger blast and free Choppa strike at the cost of
  self-burn). Kunnin' Ambush replaces Entrench (drops smoke, breaks target lock,
  and guarantees a critical hit on the next close-quarters attack).
- **Gear slot — Grot / Stikkbomb Rig:** Swaps sidegrade demolition packs
  outside combat: Smokebomb Rig (mobile obscurement aura), Tankbusta Rig
  (anti-armor melta-charges), or Grot Oiler (clears jams and restores temporary
  wounds).
- **Narrative hook:** his betrayal by a former Freebooter Warboss supplies a
  recurring sub-sector antagonist.

### Provisional Companion Candidates (Not Locked)

These four are working candidates only. Keep their mechanics, archetypes, and
even their presence flexible; they may shift to fit the frontier-world setting
and the two locked companions.

#### Candidate A — Ironhead Squat Prospector (Necromunda Abhuman) — PROVISIONAL

- **Base class:** Operative → Vanguard / Bounty Hunter
- **Role:** Heavily armored frontline cover-breaker and armor-stripper
- **Origin:** TGH +5, INT +5, STR +5, AGI -5
- **Origin — Ironhead Squat Kin:** Equips Heavy Armor and Power/Melta/Industrial
  tools without Strength requirements or Dodge penalties (-1 base MP). Immune to
  toxic gas, blinding dust, and knockback.
- **Background — Chartered Claim-Jumper:** Bonuses to Demolition, Tech-Use, and
  Carouse; two-handed industrial tools fire in melee without point-blank
  penalties.
- **Ability overrides:** Seismic Scan (Analyze Enemies applies Exploits in a
  frontal cone), Strip-Mining Blast (Expose Weakness shatters Armor/Deflection
  and destroys adjacent cover), Claim-Marker Beacon (physical beacon grants
  allies cover and stacks Exploits).
- **Gear slot — Exo-Suit Mining Rig:** Grav-Harvester, Thermal Cutter, or
  Servo-Driller.

#### Candidate B — Transubstantial Initiate (Blind Soul-Bound Astropath) — PROVISIONAL

- **Base class:** Blade Dancer → Assassin / Overseer
- **Role:** Warp-precognitive melee duelist
- **Origin:** WP +5, PER +5, AGI +5, FEL -5
- **Origin — Adeptus Astra Telepathica (Soul-Bound):** Immunity to smoke,
  darkness, fog, and blind via Warp-Sight. Unlocks Divination and Telepathy
  alongside Force Swords.
- **Background — Transubstantial Initiate:** Choir Precognition scales Blade
  Dancer abilities with Perception and Willpower alongside Agility/Weapon Skill.
- **Ability overrides:** Warp Echoes (Resonance stacks vent into a staggering
  Psychic Shriek), Astral Step (warp-slipstream teleport without opportunity
  attacks, leaving obscuring static), Soul-Scourge Flurry (bypasses armor
  deflection and drains Willpower).
- **Gear slot — Soul-Bound Psy-Focus:** Predictive Cadence, Neural Static, or
  Astral Anchor.

#### Candidate C — Ex-Militarum Vox-Operator / Master of Ordnance — PROVISIONAL

- **Base class:** Officer → Master Tactician / Grand Strategist
- **Role:** Backline comms relay and off-map artillery spotter
- **Origin:** PER +5, AGI +5, FEL +5, WP -5
- **Origin — Regimental Survivor:** Lone survivor of a wiped-out Astra Militarum
  regiment; proficient with Las and Solid Projectile weapons, high Tech-Use and
  Awareness.
- **Background — Field Vox-Tech & Ordnance Spotter:** Officer orders bypass
  range and line-of-sight restrictions from full cover.
- **Ability overrides:** Fire for Effect! (delayed/immediate off-map mortar,
  smoke, or illumination), Danger Close Coordinates (next allied ranged attack
  ignores cover), Jamming Static (strips Dodge and suppresses enemy leader
  buffs).
- **Gear slot — Heavy Vox-Caster Frequencies:** Ordnance Uplink, Auspex Sweep,
  or Med-Evac Beacon.

#### Candidate D — Imperial Navy Breacher (Void-Boarding Armsman) — PROVISIONAL

- **Base class:** Zealot → Vanguard
- **Role:** Reserved defensive shield-wall anchor and shock-maul controller
- **Origin:** TGH +5, WS +5, WP +5, AGI -5
- **Origin — Navis Imperialis Armsman:** Immunity to forced movement, prone, and
  explosion knockback; proficiency with Boarding Shields, One-Handed Bludgeoning
  Weapons, and Shotguns.
- **Background — Void-Breacher / Hatchcutter:** Void-Boarding Drill swaps Lore
  scaling on Zealot talents for Athletics/Demolition and rewards stationary,
  defensive turns.
- **Ability overrides:** Phalanx Discipline (Bulkhead stacks → directional
  Concussive Shield-Bash), Breach & Clear (shield-charge or shock-baton with
  mobile cover), Hold the Bulkhead (Ardour locks the shield and converts blocked
  hits into allied temporary wounds).
- **Gear slot — Void-Breach Pack:** C.A.T./Gheistskull Unit, Melta-Cutter Rig,
  or Grav-Anchor.

### Party Synergy Core

The two locked companions define the fixed combat spine: the T'au Fireblade
and Drones control mid-range firing lanes while the Ork Kommando collapses
enemy flanks through ambush and close-quarters pressure. Provisional slots
should be chosen to complement that spine — front-line anchor, cover-breaker,
support/artillery, or duelist — without assuming any particular four are final.

### Mechanics Implementation (code)

The concrete numeric mechanics described above (gauge bands, ability
overrides, cooldowns, caps, and the Drone Controller MVP cut of three
protocols: Gun, Shield, and Marker) are implemented in code at
`src/RTFrontier/Mechanics/Talents.cs`. The background talent package uses the
shared power budget defined there (2-3 skill proficiencies, 1 thematic
talent/feature, 1 gear/contact hook; Minor Scion gets social/economic access
offset by obligations).

---

## 4. Existing Mods, Asset Packs & Dependency Pipeline

To accelerate development without building every 3D asset or engine hook from
scratch — while strictly respecting Nexus Mods and open-source licensing — the
project leverages existing open-source codebases and external dependency
bundles.

### A. Core Dependency Packs & Modding Frameworks

Setting these packages as external dependencies allows the mod to mount custom
Unity bundles, reference xenos weapon prefabs, and inject career/background and
archetype cards without bundling restricted third-party files into our release
archive.

| Dependency / Framework | Author | Role in project | License / reuse terms |
|---|---|---|---|
| **MicroPatches** (Nexus #203, not #1) | microsoftenator2022 | Core UMM runtime patcher required to load custom Unity asset bundles and standalone areas. Standard dependency for all Owlcat Unity template mods. | Required foundation; BSD-3-Clause code. |
| **Weapon Asset Pack** (Nexus #428) | DarthParametric | 23 custom weapon prefabs and icons, including T'au Pulse Rifles, via dummy template prefabs. | External reference allowed: point blueprints at the pack; do not bundle its files or earn Nexus DP from them. |
| **Expanse Asset Pack** (Nexus #884) | OdinThePine | Standalone modder resource bundle (v0.8.0) with custom unit variants, Stryxis art, and decimated Battlefleet Gothic ships. | Ask author before public release (Nexus permissions field is blank). |
| **Archetype Framework** (Nexus #933) | dddzmpzmp | Public API for registering and ordering custom archetype/background cards cleanly in character creation and level-up UIs. | Public API dependency; reference externally. |
| **Mods.RogueTrader.Shared** (GitHub) | mindattic | Shared C# helper library for Harmony patching, blueprint manipulation, and game-path props. | Source available on GitHub; confirm terms with author before redistributing (repo lacks a LICENSE file). |

### B. Open-Source Codebases & Permitted Asset-Swapping Mods

| Mod / Repository | Author | License / permissions | Reusable mechanics and techniques |
|---|---|---|---|
| **RTModificationTemplate** (GitHub) | OwlcatOpenSource | Apache-2.0 | Official Unity editor template, blueprint builders, and asset-bundle compiler for custom `BlueprintCampaign` entries and scenes. |
| **Playable X** (GitHub: xADDBx) | ADDB | MIT | Unlocking non-standard Origins/backgrounds at character creation, bypassing restrictions, and auto-attaching backpack/rig meshes. |
| **ToyBox-RogueTrader** (GitHub: xADDBx) | ADDB | MIT | Blueprint patching, party roster injection, and skeleton/bone scaling for resizing human rigs (e.g., Ork Kommando, or Ironhead Squat if retained). |
| **RT_Formation_Fixer** (GitHub) | DarthParametric | Open-source GitHub | Harmony patches for expanding party slots and pet formations when Drones and Gheistskulls push active unit counts past vanilla limits. |
| **Equipment Transmog for RT** (Nexus #135) | ADDB | Explicitly allowed with credit | Visual-override logic to reskin vanilla rifles into T'au Pulse Carbines/Ork Shootas and Servo-Skulls into T'au Drones/Gheistskulls without altering stats. |
| **ReDress** (Nexus #104) | ADDB | Explicitly allowed with credit; ask before forks | Outfit-part mixing, color tinting, and NPC mesh assembly for kitbashing frontier companion armor and uniforms from vanilla parts. |

### C. Xenos & Specialist Weapon Sourcing Strategy

- **T'au Pulse Weapons:** Reference DarthParametric's Weapon Asset Pack
  externally for Pulse Rifle models/icons, or source original CC-BY 3D models
  and import them via RTModificationTemplate.
- **Ork & Squat Armaments:** Neither existing asset pack includes Ork
  Shootas/Choppas or Necromunda Squat mining gear. Build custom
  `BlueprintItemWeapon` entries that reuse vanilla heavy stubbers, shotguns,
  melta-cutters, power picks, and chain/power axes with custom stats,
  descriptions, and Equipment Transmog visual swaps. (Squat gear is only needed
  if that provisional companion is retained.)
- **Restricted Reference Mods:** Armoury of the Expanse (#400), Weapon Expert
  Plus (#355), and Lore Accurate Weapons and Armor (#227) do not grant open
  file-reuse permissions on Nexus; use their public documentation only for
  mechanical reference unless direct author permission is obtained.
