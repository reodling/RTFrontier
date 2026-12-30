# Third-Party Notices

## RTModificationTemplate (imported Unity tooling)

Portions under `Assets/Editor/`, `Assets/AssetBundleTool/`, `Assets/NeXt.Vdf/`,
`Assets/Owlcat.SharedTypes/`, `Packages/`, `ProjectSettings/`, and the stub
scene/lighting files are imported from **OwlcatOpenSource/RTModificationTemplate**
at commit `f6fbbe0855ad6c1ea6db4e81c746c9c8e958ff50` (default branch `main`,
snapshot 2023-03-27), licensed **Apache-2.0**.

- Upstream: https://github.com/OwlcatOpenSource/RTModificationTemplate
- License text: [RTModificationTemplate-Apache-2.0.txt](RTModificationTemplate-Apache-2.0.txt)

The imported template's example modification (`Assets/Modifications/VladModification`)
and its generated root `*.sln`/`*.csproj` were intentionally not copied; the
RTFrontier mod content under `Assets/Modifications/RTFrontier/` and the code-first
project under `src/` are original work.

## Build & release pipeline references

- `.github/workflows/release.yml` and the `RTPlayerLog` game-path detection in
  `Directory.Build.props` are adapted from **xADDBx/PlayableX** (and the
  community `xADDBx/BuildOwlcatMod@v2` workflow pattern shared with
  `xADDBx/RTTransmog` / `xADDBx/ToyBox-RogueTrader`), licensed **MIT**,
  copyright (c) 2024 ADDB. Upstream: https://github.com/xADDBx/PlayableX
- `tools/package_mod.py` and the `PackageOwlcatMod` MSBuild target are original
  implementations of Owlcat mod loader requirements (mandatory `Bundles/`
  directory, `BundlesLayout.m_Bundles`, `BundleDependencies.m_List`, and string
  `m_Flags` in component patches). No source from
  `mindattic/Mods.RogueTrader.Shared` (which carries no LICENSE file) was
  copied; see `AGENTS.md` licensing red lines.

## Other dependencies

Other referenced mods/frameworks are **not** vendored into this repository; see
[`../../dependencies/README.md`](../../dependencies/README.md) for sources,
versions, licenses and reuse constraints.
