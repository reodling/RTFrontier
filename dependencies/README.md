# RTFrontier — Dependencies & Third-Party Sources

Dependency gather for the RTFrontier side-campaign mod.

- **Source spec:** [`../Rogue_Trader_Side_Campaign_Design_Doc-v3.pdf`](../Rogue_Trader_Side_Campaign_Design_Doc-v3.pdf), **§4 "Existing Mods, Asset Packs & Dependency Pipeline"** (v3 PDF section 4), plus the reuse terms in §4.C.
- **Gathered on:** 2026-12-30.
- **What is here:** shallow clones of every open-source GitHub dependency named in the doc, plus the published release packages that are directly downloadable, with checksums.
- **What is *not* here:** the two Nexus-only resource/framework packs (login + Cloudflare prevent anonymous download) and the commercial game itself. See [Manual Nexus downloads](#manual-nexus-downloads-required).

> **Doc correction — MicroPatches Nexus ID.** The v2 design doc listed *"MicroPatches (Nexus #1)"*; the v3 doc carries the correction. The live Nexus page for MicroPatches by microsoftenator is **<https://www.nexusmods.com/warhammer40kroguetrader/mods/203>** (the other IDs in the doc — 428/884/933/135/104 — all check out). Treat `#1` as a typo; the canonical source is the GitHub repo below.

---

## TL;DR status

| Category | Count | State |
|---|---:|---|
| GitHub source repos cloned to [`src/`](#layout) | 9 | ✅ done (pinned commits below) |
| GitHub release artifacts in [`releases/`](#layout) | 8 | ✅ downloaded + SHA-256 verified |
| Nexus-only packs needing a logged-in browser download | 2 | ⬇️ manual (Expanse Asset Pack #884, Archetype Framework #933) |
| Built / installed into a game | 0 | ⛔ not possible here — no RT install and no real .NET SDK on this Linux box |

Reproduce everything automatable with:

```bash
cd dependencies
./fetch-dependencies.sh           # clones missing repos, downloads missing artifacts, verifies hashes
sha256sum -c checksums.sha256     # verify release artifacts at any time
```

---

## Layout

```
dependencies/
├── README.md                 # this manifest (tracked)
├── fetch-dependencies.sh     # idempotent re-gather script (tracked)
├── checksums.sha256          # SHA-256 for every file in releases/ (tracked)
├── src/                      # shallow git clones — git-ignored
│   ├── RTModificationTemplate/
│   ├── MicroPatches/
│   ├── Mods.RogueTrader.Shared/
│   ├── PlayableX/
│   ├── ToyBox-RogueTrader/
│   ├── RT_Formation_Fixer/
│   ├── RT_Weapon_Asset_Pack/
│   ├── RTTransmog/
│   └── ReDress-WH40K-Rogue-Trader/
└── releases/                 # downloaded upstream packages — git-ignored
```

Only `README.md`, `fetch-dependencies.sh`, and `checksums.sha256` are committed. The clones and binaries are third-party material and are intentionally ignored (see [Reuse & bundling red lines](#reuse--bundling-red-lines)).

---

## A. Core dependency packs & modding frameworks (doc §4.A)

| Doc entry | Author | Role in RTFrontier | Doc license / reuse terms | Source(s) | Local state |
|---|---|---|---|---|---|
| **MicroPatches** | microsoftenator2022 | Core runtime patcher required to load custom Unity asset bundles and standalone areas; extends modding tools. Standard foundation for Owlcat template mods. | Standard dependency for all Owlcat Unity template mods. Code is **BSD-3-Clause**. | GitHub [`microsoftenator2022/MicroPatches`](https://github.com/microsoftenator2022/MicroPatches) · Nexus **#203** | ✅ `src/MicroPatches` @ `c9e60bb` · ✅ mod `v1.21.1` zip · ✅ editor installer `v1.20` exe |
| **Weapon Asset Pack** | DarthParametric | 23 custom weapon prefabs + icons (incl. T'au Pulse Rifles) exposed as dummy/template prefabs to reference from our blueprints. | **External reference only.** Point blueprints at the pack; **do not bundle its files** and do not earn Nexus DP from them. Repo has no LICENSE file; author terms in its README match the doc. | GitHub [`DarthParametric/RT_Weapon_Asset_Pack`](https://github.com/DarthParametric/RT_Weapon_Asset_Pack) · Nexus **#428** | ✅ `src/RT_Weapon_Asset_Pack` @ `2bf924e` · ✅ authoring template `1.1.0` + VFX example zips |
| **Expanse Asset Pack** | OdinThePine | Standalone modder resource bundle (doc cites **v0.8.0**): custom unit variants, Stryxis art, decimated Battlefleet Gothic ships. | **Ask the author before any public release** — it is a modder resource but the Nexus permissions field is blank. | Nexus **#884** only (no GitHub repo found) | ⬇️ **Manual Nexus download** |
| **Archetype Framework** | dddzmpzmp | Public API to register and order custom archetype cards cleanly in character creation and level-up UIs. Needed if RTFrontier adds custom career/archetype cards. | Public API dependency — reference externally. | Nexus **#933** only (no GitHub repo found) | ⬇️ **Manual Nexus download** |
| **Mods.RogueTrader.Shared** | mindattic | Shared C# build setup and runtime helpers (game-path props, assembly references, mod logging, sprite/localization helpers, blueprint archive reader) for Harmony/blueprint work. | Doc: *"Open-Source Library: free to reference or adapt via GitHub."* ⚠️ The repo currently has **no LICENSE file** — confirm terms with mindattic before redistributing. | GitHub [`mindattic/Mods.RogueTrader.Shared`](https://github.com/mindattic/Mods.RogueTrader.Shared) | ✅ `src/Mods.RogueTrader.Shared` @ `108cd13` |

> **Shared library consumption model:** it is **source, not a DLL/NuGet package**. Each consumer compiles its files into its own assembly as internal types in `RogueTrader.Shared`. Import `RogueTrader.Mod.props` and point it at the checkout via `-p:RogueTraderShared=<path>` (or the default relative `..\..\..\Mods.RogueTrader.Shared`). Mod projects target **net48**; its tools target net8+.

---

## B. Open-source codebases & permitted asset-swapping mods (doc §4.B)

| Doc entry | Author | License / permissions | Reusable mechanics for RTFrontier | Source | Local state |
|---|---|---|---|---|---|
| **RTModificationTemplate** | OwlcatOpenSource | **Apache-2.0** | Official Unity editor template, blueprint builders, asset-bundle compiler; basis for custom `BlueprintCampaign` entries and scenes. | [`OwlcatOpenSource/RTModificationTemplate`](https://github.com/OwlcatOpenSource/RTModificationTemplate) | ✅ `src/RTModificationTemplate` @ `f6fbbe0` (pins **Unity 2021.3.3f1**) |
| **Playable X** | ADDB (xADDBx) | **MIT** | Unlocking non-standard Origins at character creation, bypassing Darkest Hour restrictions, auto-attaching backpack/rig meshes. | [`xADDBx/PlayableX`](https://github.com/xADDBx/PlayableX) · Nexus (PlayableX) | ✅ `src/PlayableX` @ `91dd5f9` · ✅ release `v1.2.2` |
| **ToyBox-RogueTrader** | ADDB (xADDBx) | **MIT** | Blueprint patching, party-roster injection, and skeleton/bone scaling used to resize human/Astartes rigs into the locked Ork Kommando (and the Ironhead Squat if that provisional candidate is retained). | [`xADDBx/ToyBox-RogueTrader`](https://github.com/xADDBx/ToyBox-RogueTrader) | ✅ `src/ToyBox-RogueTrader` @ `f0beb42` · ✅ release `v2.0.38` |
| **RT_Formation_Fixer** | DarthParametric | Doc labels it *"Open-Source GitHub"*; ⚠️ repo has **no LICENSE file** | Harmony patches expanding party/pet formations when Drones and Gheistskulls push active unit counts past vanilla limits (up to 24 entities). | [`DarthParametric/RT_Formation_Fixer`](https://github.com/DarthParametric/RT_Formation_Fixer) | ✅ `src/RT_Formation_Fixer` @ `76512b4` |
| **Equipment Transmog for RT** | ADDB (xADDBx) | Nexus **#135**; GitHub code **MIT**; Nexus: *explicitly allowed with credit* | Visual-override logic to reskin vanilla rifles into T'au Pulse Carbines / Ork Shootas and Servo-Skulls into T'au Drones / Gheistskulls without changing stats. | GitHub [`xADDBx/RTTransmog`](https://github.com/xADDBx/RTTransmog) · Nexus **#135** | ✅ `src/RTTransmog` @ `8670e2a` · ✅ release `v0.8.5` |
| **ReDress** | ADDB (xADDBx) | Nexus **#104**; GitHub code **MIT**; Nexus: *explicitly allowed with credit; ask before forks* | Outfit-part mixing, color tinting, and NPC mesh assembly for kitbashing companion armor/uniforms from vanilla parts. | GitHub [`xADDBx/ReDress-WH40K-Rogue-Trader`](https://github.com/xADDBx/ReDress-WH40K-Rogue-Trader) · Nexus **#104** | ✅ `src/ReDress-WH40K-Rogue-Trader` @ `eba05be` · ✅ release `v1.4.8` |

**Related dependency noted by upstream READMEs (not in the doc's table):** RT_Formation_Fixer is designed to pair with ADDB's **More Party Slots RT** — Nexus **#165** (the fixer itself supports up to 24 units; vanilla hard cap is 20). Add it if RTFrontier actually raises party size.

---

## C. Xenos & specialist weapon sourcing (doc §4.C)

- **T'au Pulse weapons:** reference DarthParametric's Weapon Asset Pack **externally** for Pulse Rifle models/icons, **or** source original **CC-BY** 3D models (the approach used by OdinThePine's *Armoury of the Expanse*, which itself lacks a blanket reuse license) and import through `RTModificationTemplate`.
- **Ork & Squat armaments:** no existing pack covers Ork Shootas/Choppas or Necromunda Squat mining gear. Build custom `BlueprintItemWeapon` entries reusing vanilla heavy stubbers, shotguns, melta-cutters, power picks, and chain/power axes with new stats/descriptions, plus Equipment Transmog visual swaps. Squat gear is only needed if that provisional companion is retained.
- **Restricted reference-only mods — do NOT reuse their files** (no open file-reuse permission on Nexus); use their public documentation for mechanical reference only unless the author grants permission:
  - *Armoury of the Expanse* — Nexus **#400**
  - *Weapon Expert Plus* — Nexus **#355**
  - *Lore Accurate Weapons and Armor* — Nexus **#227**

---

## Manual Nexus downloads (required)

Nexus downloads need a logged-in account (and the CDN blocks anonymous/Cloudflare-scraped fetching), so these two were **not** auto-downloaded. On the Windows modding machine:

1. **Expanse Asset Pack** — <https://www.nexusmods.com/warhammer40kroguetrader/mods/884>
   - Doc-cited version **v0.8.0** (latest may differ). Resource/modder pack by OdinThePine.
   - ⚠️ **Contact OdinThePine before RTFrontier's public release** because the Nexus permission field is blank.
2. **Archetype Framework** — <https://www.nexusmods.com/warhammer40kroguetrader/mods/933>
   - By dddzmpzmp. Required only if RTFrontier registers custom archetype/career cards.

Optional Nexus installs (the GitHub releases already gathered here are the same code; use Nexus/ModFinder if you prefer a managed install): MicroPatches **#203**, Weapon Asset Pack **#428** (the end-user runtime pack needed for testing external references), Equipment Transmog **#135**, ReDress **#104**, More Party Slots RT **#165**. **ModFinder RT** (Nexus **#146**) is the dependency-aware installer several of these READMEs recommend.

### Install locations (Windows), from upstream docs

- **Owlcat/Owlmod format** (Weapon Asset Pack, template-built mods):
  `%USERPROFILE%\AppData\LocalLow\Owlcat Games\Warhammer 40000 Rogue Trader\Modifications\<ModFolder>\`
  then enable in `…\Warhammer 40000 Rogue Trader\OwlcatModificationManagerSettings.json` under `EnabledModifications` / `ActiveModifications` (use the manifest name, not necessarily the folder name).
- **UMM format** (MicroPatches, PlayableX, etc.):
  `…\AppData\LocalLow\Owlcat Games\Warhammer 40000 Rogue Trader\UnityModManager\`. UMM is **built into the game** — no separate UMM install needed; **Ctrl+F10** opens the UMM panel, **Shift+F10** the Owlcat Modification Manager.
- **Game directory (default):** `D:\Games\Steam\steamapps\common\Warhammer 40,000 Rogue Trader`
  - Managed assemblies: `WH40KRT_Data\Managed\`
  - Matching official template tar: `Modding\WhRtModificationTemplate.tar`

---

## Build & toolchain prerequisites (not installed in this environment)

This gather was done on a headless Linux box with **no Rogue Trader install** and a `dotnet` entrypoint that is only a Cloud Shell stub, so **no compilation or Unity import was performed**. To actually build RTFrontier, use the Windows game/Unity machine:

1. **Warhammer 40,000: Rogue Trader** installed via Steam — supplies `WH40KRT_Data\Managed\*` assemblies, the built-in UMM, and `Modding\WhRtModificationTemplate.tar`.
2. **Unity 2021.3.3f1** — the exact editor version pinned by `RTModificationTemplate/ProjectSettings/ProjectVersion.txt` (needed for asset bundles/scenes).
3. **.NET / C# build tooling** capable of **net48** (Visual Studio or Rider with the .NET Framework 4.8 targeting pack). The Shared library's standalone tools target net8+.
4. **MicroPatches Editor Installer** — for Unity template asset work, run `MicroPatches-Editor-Installer-v1.20.exe` against the mod template (per the MicroPatches and Weapon Asset Pack READMEs). The mod runtime zip is separate.
5. Override paths as needed: `-p:GameDir="…\Warhammer 40,000 Rogue Trader"` and `-p:RogueTraderShared="…\Mods.RogueTrader.Shared"` (defined in `Mods.RogueTrader.Shared/RogueTrader.Game.props`).

> **Template version note:** the cloned GitHub `RTModificationTemplate` is the open-source reference and its last GitHub push was 2023-03-27. The game ships a version-matched `Modding\WhRtModificationTemplate.tar` (the Weapon Pack README references the newer "v1.7" template setup). For a real project, prefer the template that matches the installed game build, and use the GitHub clone for source reference/history.

---

## Pinned source revisions

All clones are shallow (`--depth 1`) checkouts of each repo's default branch tip as of 2026-12-30.

| Repo (in `src/`) | Branch | Commit | Commit date | License |
|---|---|---|---|---|
| `RTModificationTemplate` | `main` | `f6fbbe0855ad6c1ea6db4e81c746c9c8e958ff50` | 2023-03-27 | Apache-2.0 |
| `MicroPatches` | `master` | `c9e60bbef9efc5c5010d1cf65f91b441a1898ca3` | 2026-09-08 | BSD-3-Clause |
| `Mods.RogueTrader.Shared` | `main` | `108cd136369ea758ef9aa37306e9ee86e24a8dae` | 2026-12-19 | none in repo (doc: free to adapt) |
| `PlayableX` | `master` | `91dd5f96582bb2818c3c79a0740fd5fe17395f6f` | 2026-12-27 | MIT |
| `ToyBox-RogueTrader` | `main` | `f0beb42760d086d038f0daee0d9f7225050965f7` | 2026-12-23 | MIT |
| `RT_Formation_Fixer` | `master` | `76512b407c6cb683ec64946017490b9e1c639dc5` | 2025-12-28 | none in repo (doc: open-source GitHub) |
| `RT_Weapon_Asset_Pack` | `master` | `2bf924e42086b8364c5b0872555b465aa03edb9e` | 2026-12-09 | none in repo (external-reference terms) |
| `RTTransmog` | `master` | `8670e2a9295f1938e6180029324bb010229f80e3` | 2026-12-09 | MIT |
| `ReDress-WH40K-Rogue-Trader` | `master` | `eba05bed4904561bf7b06575134143b83c62b897` | 2026-12-28 | MIT |

To fetch full history for any clone: `git -C dependencies/src/<Repo> fetch --unshallow`.

---

## Release artifacts (`releases/`)

Hashes live in [`checksums.sha256`](checksums.sha256) and verify with `sha256sum -c checksums.sha256` from this folder.

| File | Upstream version | Purpose |
|---|---|---|
| `MicroPatches-Mod-1.21.1.zip` | v1.21.1 | Runtime patcher mod (UMM `Info.json` + Owlcat manifest + `MicroPatches.dll`). |
| `MicroPatches-Editor-Installer-v1.20.exe` | editor installer v1.20 | **Windows-only** tool that patches the Unity mod template (latest editor installer published; mod itself is v1.21.1). |
| `DPWeaponAssetPack_Template_Folder-1.1.0.zip` | 1.1.0 | Authoring `DPWeaponAssetPack/` Unity folder to place under the template's `Assets/Modifications/`. Reference only — do not ship inside RTFrontier. |
| `DPWeaponLascannonVFX_Example_VFX_Assets-1.1.0.zip` | 1.1.0 | Optional example custom-VFX mod project (lascannon beam). |
| `PlayableX-1.2.2.zip` | v1.2.2 | Packaged Playable X mod (reference / optional install). |
| `ToyBox-2.0.38.zip` | v2.0.38 | Packaged ToyBox (reference / optional install). |
| `RTTransmog-0.8.5.zip` | v0.8.5 | Packaged Equipment Transmog (reference / optional install). |
| `ReDress-1.4.8.zip` | v1.4.8 | Packaged ReDress (reference / optional install). |

---

## Reuse & bundling red lines

Summary of the doc's licensing constraints (not legal advice — read each upstream LICENSE/Nexus page before release):

1. **Weapon Asset Pack (#428):** external blueprint references only. Never copy its prefabs/icons into the RTFrontier archive; end users install the pack separately; do not monetize its files via Nexus DP.
2. **Expanse Asset Pack (#884):** no reuse until OdinThePine grants permission (Nexus permissions blank).
3. **Restricted mods #400 / #355 / #227:** no file reuse; mechanical/documentation reference only without explicit permission.
4. **Transmog (#135) and ReDress (#104):** credit ADDB; ReDress additionally asks that you ask before publishing forks.
5. **MIT / Apache-2.0 / BSD code** (PlayableX, ToyBox, RTTransmog, ReDress, RTModificationTemplate, MicroPatches): retain copyright, license, and (for Apache-2.0) NOTICE attributions; document modifications.
6. **No-license GitHub repos** (`Mods.RogueTrader.Shared`, `RT_Formation_Fixer`, `RT_Weapon_Asset_Pack`): public visibility is not the same as an OSS license. The design doc records intended permissions, but confirm with mindattic / DarthParametric before redistributing their code or assets.
