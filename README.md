# RTFrontier

Standalone Act-length side campaign mod for Warhammer 40,000: Rogue Trader.

Play as an **agent of a Rogue Trader dynasty** — not the dynasty's Rogue Trader or heir — on a single **frontier world**.
Player backgrounds follow the tabletop Rogue Trader options (Void-Master, Seneschal, Arch-Militant, Astropath Transcendent, Navigator, Explorator, Missionary) plus the custom **Minor Scion** (a minor cousin or by-blow).
Companions locked in scope: the **T'au Fireblade** and **Ork Kommando**; the other four roster slots are provisional candidates that may shift.

## Quickstart

- **Design & dependencies:** [`Rogue_Trader_Side_Campaign_Design_Doc-v3.pdf`](Rogue_Trader_Side_Campaign_Design_Doc-v3.pdf) (§4 = dependency pipeline), [`dependencies/README.md`](dependencies/README.md), [`AGENTS.md`](AGENTS.md).
- **Mechanics review:** [`docs/Mechanics_Balance_and_Feasibility_Review.md`](docs/Mechanics_Balance_and_Feasibility_Review.md) — balance and implementation-feasibility assessment for the Fireblade, Kommando, provisional companions, backgrounds, and frontier-world scope.
- **Gather dependencies:** `cd dependencies && ./fetch-dependencies.sh` (two Nexus-only packs remain manual).
- **Compile check (no game install):** `dotnet build RTFrontier.sln -c Release` — auto-selects the in-repo reference stubs; produces a compile-check DLL only.
- **Release build:** set `RT_GAME_DIR` / `RT_MANAGED_DIR` to a real Rogue Trader install and pass `-p:RTUseStubs=false`.
- **Validate & package:** `python3 tools/validate_structure.py` and `python3 tools/package_mod.py --self-test`; real-mode Release builds also produce a deployable zip via `PackageOwlcatMod`, or run `python3 tools/package_mod.py`.
- **Unity authoring:** open repo root in Unity 2021.3.3f1, run *Modification Tools → Setup project with Steam*.

See [`AGENTS.md`](AGENTS.md) for repo layout, dependency/licensing rules, build modes, the player-background list, the 2 locked + provisional companion roster, and the frontier-world setting.
