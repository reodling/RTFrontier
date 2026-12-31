# RTFrontier — Agent / Contributor Guide

## Mission

**RTFrontier** is a standalone, Act-length side-campaign mod for *Warhammer 40,000:
Rogue Trader*, inspired by *Siege of Dragonspear*. It uses Owlcat's native
`BlueprintCampaign` selector on the New Game screen so all etudes, quest flags,
and party rosters stay isolated from vanilla Acts 1–5.

Authoritative spec: [`Rogue_Trader_Side_Campaign_Design_Doc-v3.pdf`](Rogue_Trader_Side_Campaign_Design_Doc-v3.pdf)
(markdown source: [`docs/Rogue_Trader_Side_Campaign_Design_Doc-v3.md`](docs/Rogue_Trader_Side_Campaign_Design_Doc-v3.md)).
Section 1 is campaign scope, section 2 is the background list, section 3 is the
companion roster (2 locked + provisional candidates), and section 4 is the
dependency pipeline.

Core premise (spec v3):
- **Player role:** the player is an **agent of a Rogue Trader dynasty**, not a
  dynasty member, heir, or warrant holder. The dynasty's Rogue Trader is an NPC
  patron.
- **Main setting:** a single **frontier world** on the Koronus fringe. Its
  frontier settlement is the persistent Central Hub and deployments are local
  regions/sites on or directly around that world.
- **Backgrounds:** tabletop Rogue Trader options — Void-Master, Seneschal,
  Arch-Militant, Astropath Transcendent, Navigator, Explorator, Missionary —
  plus the custom **Minor Scion** (a minor cousin or by-blow of the dynasty).
  The tabletop *Rogue Trader* career belongs to the NPC patron, not the player.
- **Campaign structure (spec §1):** linear Prologue → persistent Central Hub
  on the frontier world → 3–4 frontier-world deployments (1–2 maps each) →
  multi-stage finale. Streamlined travel uses a local frontier mission map/vox
  board that transitions directly between `BlueprintAreaEnterPoint` scenes (no
  3D sector map or colony management).
- **Asset kitbashing:** repurpose Janus, Vheabos VI, Kiava Gamma, Footfall, and
  Voidship decks with altered lighting/skyboxes/fog/xenos props; scale
  human/Astartes rigs with swapped helmets/armor for the Ork Kommando (and an
  Ironhead Squat only if that provisional companion is retained).

## Repo layout

| Path | Role | Git |
|---|---|---|
| `docs/Rogue_Trader_Side_Campaign_Design_Doc-v3.md` | Markdown source of the v3 design spec (authoritative text) | tracked |
| `docs/Mechanics_Balance_and_Feasibility_Review.md` | Balance + feasibility review of companion/background mechanics (prototype-first recommendations) | tracked |
| `src/RTFrontier/Mechanics/Talents.cs` | Concrete talent/mechanic definitions for the Fireblade, Kommando, and provisional companions (gauge bands, ability overrides, drone MVP, background talent budget) | tracked |
| `src/RTFrontier/` | **Canonical C# source** (net48 SDK project) + `Info.json` + `OwlcatModificationManifest.json` | tracked |
| `stubs/RTFrontier.GameStubs/` | Compile-only API stubs so the assembly type-checks with no game install | tracked |
| `Directory.Build.props` | Configurable `RT_GAME_DIR`, `RT_MANAGED_DIR`, `RT_GAME_DATA_DIR`, `RT_USE_STUBS`; auto-detects real vs stub mode and game path from `Player.log` | tracked |
| `RTFrontier.sln` | Solution for the code project + stubs (what CI builds) | tracked |
| `Assets/Modifications/RTFrontier/` | Unity/Owlmod content skeleton: `.asset`, `Blueprints/RTFrontierCampaign.jbp`, `Content/`, `Localization/enGB.json`, `Scripts/RTFrontier.Scripts.asmdef` | tracked |
| `Assets/Editor/`, `Assets/AssetBundleTool/`, `Assets/NeXt.Vdf/`, `Assets/Owlcat.SharedTypes/`, `Packages/`, `ProjectSettings/` | Unity **2021.3.3f1** project tooling imported from `OwlcatOpenSource/RTModificationTemplate` @ `f6fbbe0` (Apache-2.0; see `docs/licenses/`) | tracked |
| `dependencies/README.md`, `fetch-dependencies.sh`, `checksums.sha256` | Dependency manifest, reproducible gather script, release hashes | tracked |
| `dependencies/src/`, `dependencies/releases/` | Cloned dependency repos and downloaded release artifacts | **ignored** |
| `tools/validate_structure.py` | Cross-platform structure/manifest/meta + packaging self-test validator | tracked |
| `tools/package_mod.py` | Assembles a deployable Owlcat/UMM mod folder + Nexus/Vortex zip; rejects stub-built DLLs | tracked |
| `.github/workflows/build.yml` | Zero-secret CI: validate + compile on `ubuntu-latest` / `windows-latest` | tracked |
| `.github/workflows/release.yml` | Opt-in tag/manual real-assembly build & GitHub Release via `xADDBx/BuildOwlcatMod@v2` | tracked |
| `Repository.json` | UMM update feed | tracked |

**Single source of truth for gameplay C# is `src/RTFrontier/`.** Do not duplicate
`Main.cs` into `Assets/Modifications/RTFrontier/Scripts/` — that Unity folder is
for content-only Owlmod assets; place the compiled `RTFrontier.dll` into the
built mod's `Assemblies/` when packaging a Unity build.

## Build & CI

```bash
# 1. Compile check with NO game install (auto-selects stubs; 0 warnings/errors)
export PATH="$HOME/.dotnet:$PATH"        # or any .NET 8 SDK
dotnet build RTFrontier.sln -c Release

# 2. Release build against a real Rogue Trader install (Windows)
$env:RT_GAME_DIR = "D:\Games\Steam\steamapps\common\Warhammer 40,000 Rogue Trader"
dotnet build src/RTFrontier/RTFrontier.csproj -c Release -p:RTUseStubs=false

# 3. Structure / manifest / Unity meta validation + packaging self-test
python3 tools/validate_structure.py

# 4. Package a deployable mod folder + dist/RTFrontier-<version>.zip (real-mode DLL)
python3 tools/package_mod.py                     # uses Build/RTFrontier if present, else Assets skeleton
python3 tools/package_mod.py --unity-build Build/RTFrontier
python3 tools/package_mod.py --self-test         # zero-install pipeline test
```

- `RT_USE_STUBS=true|false` or `-p:RTUseStubs=...` forces a mode; otherwise
  `Directory.Build.props` detects real managed assemblies automatically,
  including a `Player.log` lookup (read-only) and both Steam installs and
  bare `Assemblies/` folders. `RT_MANAGED_DIR` and `RogueTraderInstallDir` are
  also accepted (the latter is used by the community `xADDBx/BuildOwlcatMod` action).
- **A stub-built `RTFrontier.dll` is a compile-check artifact, NOT shippable:**
  it compiles against `RTFrontier.GameStubs` rather than the game's assemblies.
  Only a real-mode build produces a deployable DLL; `tools/package_mod.py`
  detects and rejects stub-built DLLs unless `--allow-stub` is passed for CI.
- Packaging (either `tools/package_mod.py` or the `PackageOwlcatMod` MSBuild
  target in real-mode Release builds) guarantees the loader-mandated `Bundles/`
  folder, `OwlcatModificationSettings.json` with `BundlesLayout.m_Bundles` and
  `BundleDependencies.m_List`, and validates `.jbp_patch` `m_Flags` strings.
  Never bundle MicroPatches, DPWeaponAssetPack, or other external dependency
  files into the release archive.
- Unity side: open the repo root in **Unity 2021.3.3f1**, run
  *Modification Tools → Setup project with Steam*, then run the MicroPatches
  `MicroPatches-Editor-Installer.exe` against the template for asset work.
  Remember the game ships a version-matched `Modding/WhRtModificationTemplate.tar`
  that is newer than the 2023 GitHub template snapshot; prefer it for real
  bundle builds.
- CI (`.github/workflows/build.yml`) is zero-secret: `ubuntu-latest` validates
  structure and runs the packaging pipeline self-test; `windows-latest` validates
  + builds `RTFrontier.sln` against stubs and additionally checks real DLLs if
  `vars.RT_MANAGED_DIR` is present.
- `.github/workflows/release.yml` is opt-in (version tags `v*` or manual
  dispatch): validates, then imports `xADDBx/BuildOwlcatMod@v2` to build against
  real Rogue Trader assemblies from the public GitHub package registry using the
  built-in `GITHUB_TOKEN` (`packages: read`), and publishes the zip for tags.

## Dependency rules

Full details, pinned commits, checksums, and install paths:
[`dependencies/README.md`](dependencies/README.md). Gathered from design doc §4:

- **9 GitHub repos cloned** in `dependencies/src/`: `RTModificationTemplate`,
  `MicroPatches`, `Mods.RogueTrader.Shared`, `PlayableX`,
  `ToyBox-RogueTrader`, `RT_Formation_Fixer`, `RT_Weapon_Asset_Pack`,
  `RTTransmog`, `ReDress-WH40K-Rogue-Trader`. Plus 8 release artifacts in
  `dependencies/releases/` (checksums in `checksums.sha256`).
- **Manual Nexus downloads still required:** Expanse Asset Pack **#884**
  (doc cites v0.8.0) and Archetype Framework **#933**. Neither has a public
  GitHub repo; Nexus login is required.
- **Doc correction:** MicroPatches is Nexus **#203**, not "#1".
- **Declared runtime dependencies** (minimum tested versions):
  - `Info.json` (`Requirements`, UMM-level): `MicroPatches` only, because UMM
    requirements must be UMM mods — `DPWeaponAssetPack` is an Owlmod.
  - `OwlcatModificationManifest.json` (`Dependencies`, Owlcat-level) and
    `RTFrontier.asset`: `MicroPatches` 1.21.1 **and** `DPWeaponAssetPack` 1.1.0.
  - Keep `RTFrontierCampaignIds.CampaignAssetId`, `RTFrontierCampaign.jbp`,
    and `Dependencies` consistent across these files.
- **Licensing / bundling red lines** (not legal advice):
  - Weapon Asset Pack (#428): **external blueprint references only**. Never
    bundle its prefabs/icons into a release; users install the pack separately;
    no Nexus DP from its files.
  - Expanse Asset Pack (#884): **ask OdinThePine before public release** (blank
    Nexus permissions field).
  - Restricted mods *Armoury of the Expanse* (#400), *Weapon Expert Plus*
    (#355), *Lore Accurate Weapons and Armor* (#227): **no file reuse**;
    public documentation for mechanical reference only without permission.
  - MIT/Apache-2.0/BSD code: keep copyright/license/NOTICE attributions.
    Transmog (#135) and ReDress (#104): credit ADDB; ask before ReDress forks.
  - `Mods.RogueTrader.Shared`, `RT_Formation_Fixer`, and `RT_Weapon_Asset_Pack`
    have **no LICENSE file** on GitHub despite the doc calling them open-source —
    confirm with mindattic / DarthParametric before redistributing their code.
- Do **not** commit `dependencies/src/` or `dependencies/releases/`; the
  `.gitignore` excludes them deliberately.

## Player backgrounds (design doc §2)

The player is an agent of the Rogue Trader dynasty, not a dynasty member or
warrant holder. Code-side definitions live in
`src/RTFrontier/Campaign/RTFrontierBackgrounds.cs` with localization keys in
`Assets/Modifications/RTFrontier/Localization/enGB.json`:

| Background | Tabletop source | Focus |
|---|---|---|
| **Void-Master** | Rogue Trader Core (Void-Master) | Shipboard command, void combat, boarding actions, fleet liaison |
| **Seneschal** | Rogue Trader Core (Seneschal) | Steward, spymaster, quartermaster, trader |
| **Arch-Militant** | Rogue Trader Core (Arch-Militant) | Master-at-arms, bodyguard, personal combat |
| **Astropath Transcendent** | Rogue Trader Core (Astropath Transcendent) | Soul-bound telepath, astropathy, warp communications |
| **Navigator** | Rogue Trader Core (Navigator) | Warp navigation, Third Eye, Navigator powers |
| **Explorator** | Rogue Trader Core (Explorator) | Mechanicus tech-priest, Tech-Use, augmetics, salvage |
| **Missionary** | Rogue Trader Core (Missionary) | Ecclesiarchy oratory, faith, warp lore |
| **Minor Scion** | RTFrontier custom | A minor cousin or by-blow of the dynasty; not the heir or warrant holder, but carries the family name, stipend, social access, and obligations |

The tabletop *Rogue Trader* career is the NPC patron, not a player background.

## Companion roster: 2 locked + provisional candidates (design doc §3)

Only two companions are locked in scope:

| Locked companion | Tabletop source | Base class | Inverted role | Utility gear slot |
|---|---|---|---|---|
| **T'au Fireblade** (Dakon-style Traditionalist) | Rogue Trader (Fire Warrior) | Warrior → Arch-Militant | Mobile mid-range skirmisher (Killing Blow dash + Overwatch) | Drone Controller: Gun, Marker, Shield, Command-Link, Guardian, Pulse Accelerator, Grav-Inhibitor |
| **Ork Kommando** (Betrayed Freebooter Outcast) | Rogue Trader (Freebooter) | Soldier → Bounty Hunter / Master Tactician | Close-quarters ambush flanker (Kunnin' / Brutal + Rokkit Pack) | Grot / Stikkbomb Rig: Smokebomb, Tankbusta, Grot Oiler |

Provisional candidates (not locked; may be reworked, swapped, or cut):

| Provisional candidate | Tabletop source | Base class | Proposed role | Proposed gear slot |
|---|---|---|---|---|
| **Ironhead Squat Prospector** | Necromunda (Prospector) | Operative → Vanguard / Bounty Hunter | Armored frontline cover-breaker & armor-stripper | Exo-Suit Mining Rig: Grav-Harvester, Thermal Cutter, Servo-Driller |
| **Transubstantial Initiate** | Into the Storm (Astropath) | Blade Dancer → Assassin / Overseer | Blind warp-precognitive Force Sword duelist | Soul-Bound Psy-Focus: Predictive Cadence, Neural Static, Astral Anchor |
| **Ex-Militarum Vox-Op / Master of Ordnance** | Only War (Vox / Ordnance) | Officer → Master Tactician / Grand Strategist | Comms relay & off-map artillery spotter | Heavy Vox-Caster Frequencies: Ordnance Uplink, Auspex Sweep, Med-Evac Beacon |
| **Imperial Navy Breacher** | Kill Team / RT (Armsman) | Zealot → Vanguard | Defensive shield-wall anchor & shock-maul controller | Void-Breach Pack: C.A.T./Gheistskull Unit, Melta-Cutter Rig, Grav-Anchor |

Code-side roster metadata lives in
`src/RTFrontier/Campaign/RTFrontierCompanions.cs`; keep statuses (`Locked` vs
`Provisional`) truthful.

Signature mechanics to preserve:
- **Fireblade (locked):** Fury/Patience balance gauge; Killing Blow → mobile
  ranged dash, Patient Hunter → Overwatch cone, For the Greater Good!, Mark;
  persistent Drone companion with sidegrade protocols; Imperial-gear
  accuracy/jam penalties unless Adaptability.
- **Kommando (locked):** mirrored Kunnin' (stealth, cover, flanked armor pen) /
  Brutal (melee damage, crit, movement) gauge; Get Stuck In! vents gauge;
  Rokkit Jump (Run and Gun) with Red Button Override; Kunnin' Ambush
  (Entrench); Imperial/Aeldari gear penalties without Improvised Tinkering.
  His betrayal by a former Freebooter Warboss supplies the recurring
  sub-sector antagonist.
- **Squat (provisional):** heavy armor / industrial tools without Strength
  reqs or Dodge penalties (-1 base MP), immune toxic gas/blinding dust/knockback;
  two-handed industrial tools fire in melee without point-blank penalty;
  Seismic Scan, Strip-Mining Blast (permanent Armor/Deflection shatter + cover
  destruction), Claim-Marker Beacon.
- **Transubstantial Initiate (provisional):** Warp-Sight immunity to
  smoke/darkness/fog/blind; Divination + Telepathy alongside Force Swords;
  Choir Precognition scales Blade Dancer abilities with PER/WP; Warp Echoes
  (Resonance → Psychic Shriek), Astral Step (no opportunity attacks),
  Soul-Scourge Flurry.
- **Vox-Op (provisional):** officer orders bypass range and line of sight from
  full cover; Fire for Effect! (delayed/immediate off-map mortar, smoke,
  illumination), Danger Close Coordinates (ignore cover), Jamming Static; vox
  channels switch between encounters.
- **Navy Breacher (provisional):** immune forced movement/prone/explosion
  knockback; Boarding Shields, one-handed bludgeoning, shotguns; Void-Boarding
  Drill swaps Zealot Lore scaling for Athletics/Demolition and rewards
  defensive turns; Phalanx Discipline (Bulkhead stacks → Concussive
  Shield-Bash), Breach & Clear, Hold the Bulkhead.

**Party synergy core:** the locked Fireblade + Drones control mid-range lanes
while the locked Kommando collapses enemy flanks. Provisional candidates should
fill the remaining needs (anchor, cover-breaker, support/artillery, duelist)
without assuming any fixed four are final.

**Xenos weapon sourcing (spec §4.C):** T'au pulse weapons reference
`DPWeaponAssetPack` externally or use original CC-BY models via the template.
Ork Shootas/Choppas and Squat mining gear have no pack: build custom
`BlueprintItemWeapon` entries reusing vanilla heavy stubbers, shotguns,
melta-cutters, power picks, and chain/power axes, with Equipment Transmog
visual swaps. Squat gear is only needed if that provisional companion is
retained.

## Guardrails for future sessions

1. Keep `CampaignAssetId` (`d3c6c84de10942789eda3bf010a737c5`),
   `CampaignTypeId` (`c2a033e22d0c431fa1c6ee6ded847c56`), the `.jbp`, and the
   localization keys in sync. Keep background IDs/keys in
   `RTFrontierBackgrounds.cs` aligned with `enGB.json`, and keep companion
   `Locked`/`Provisional` status in `RTFrontierCompanions.cs` aligned with the
   design doc. The `.jbp` is a minimal skeleton — validate its serialized field
   shapes in Unity against the installed game build before relying on it.
2. Keep Unity `.meta` GUIDs unique and stable; `RTFrontier.asset`'s `m_Script`
   GUID must match `Assets/Editor/Modification.cs.meta`.
3. Target `net48` and C# 9 in `src/RTFrontier`; do not add game-specific
   assemblies to git.
4. Run `python3 tools/validate_structure.py` and `dotnet build RTFrontier.sln`
   after structural edits; `git add` changes as you go.
