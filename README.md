# RTFrontier

Standalone Act-length side campaign mod for Warhammer 40,000: Rogue Trader.

## Quickstart

- **Design & dependencies:** [`Rogue_Trader_Side_Campaign_Design_Doc-v2.pdf`](Rogue_Trader_Side_Campaign_Design_Doc-v2.pdf) (§4 = dependency pipeline), [`dependencies/README.md`](dependencies/README.md), [`AGENTS.md`](AGENTS.md).
- **Gather dependencies:** `cd dependencies && ./fetch-dependencies.sh` (two Nexus-only packs remain manual).
- **Compile check (no game install):** `dotnet build RTFrontier.sln -c Release` — auto-selects the in-repo reference stubs; produces a compile-check DLL only.
- **Release build:** set `RT_GAME_DIR` / `RT_MANAGED_DIR` to a real Rogue Trader install and pass `-p:RTUseStubs=false`.
- **Validate & package:** `python3 tools/validate_structure.py` and `python3 tools/package_mod.py --self-test`; real-mode Release builds also produce a deployable zip via `PackageOwlcatMod`, or run `python3 tools/package_mod.py`.
- **Unity authoring:** open repo root in Unity 2021.3.3f1, run *Modification Tools → Setup project with Steam*.

See [`AGENTS.md`](AGENTS.md) for repo layout, dependency/licensing rules, build modes, and the six-companion roster.
