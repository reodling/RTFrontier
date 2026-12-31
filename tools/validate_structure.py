#!/usr/bin/env python3
"""Cross-platform structure and manifest validator for RTFrontier.

Run from anywhere:  python3 tools/validate_structure.py
Exits 0 on success, 1 on any failed check. Uses only the Python standard library.
"""

import json
import os
import re
import sys
import xml.etree.ElementTree as ET

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
failures = []
passes = 0


def check(condition, message):
    global passes
    if condition:
        passes += 1
    else:
        failures.append(message)


def read(path):
    with open(os.path.join(ROOT, path), "r", encoding="utf-8-sig") as f:
        return f.read()


def load_json(path):
    try:
        return json.loads(read(path))
    except Exception as exc:
        failures.append(f"{path}: invalid JSON ({exc})")
        return None


def required_files():
    paths = [
        "RTFrontier.sln",
        "Directory.Build.props",
        "Repository.json",
        "AGENTS.md",
        ".github/workflows/build.yml",
        ".github/workflows/release.yml",
        "tools/package_mod.py",
        "dependencies/README.md",
        "docs/licenses/NOTICES.md",
        "docs/licenses/RTModificationTemplate-Apache-2.0.txt",
        "docs/Rogue_Trader_Side_Campaign_Design_Doc-v3.md",
        "docs/Mechanics_Balance_and_Feasibility_Review.md",
        "Rogue_Trader_Side_Campaign_Design_Doc-v3.pdf",
        "src/RTFrontier/RTFrontier.csproj",
        "src/RTFrontier/Main.cs",
        "src/RTFrontier/Info.json",
        "src/RTFrontier/OwlcatModificationManifest.json",
        "src/RTFrontier/Core/RTFrontierLog.cs",
        "src/RTFrontier/Core/RTFrontierMod.cs",
        "src/RTFrontier/Campaign/RTFrontierCampaignIds.cs",
        "src/RTFrontier/Campaign/RTFrontierCampaign.cs",
        "src/RTFrontier/Campaign/RTFrontierCampaignBootstrap.cs",
        "src/RTFrontier/Campaign/RTFrontierBackgrounds.cs",
        "src/RTFrontier/Campaign/RTFrontierCompanions.cs",
        "src/RTFrontier/Mechanics/Talents.cs",
        "stubs/RTFrontier.GameStubs/RTFrontier.GameStubs.csproj",
        "stubs/RTFrontier.GameStubs/GameStubs.cs",
        "Assets/Editor/Modification.cs.meta",
        "Assets/Modifications/RTFrontier.meta",
        "Assets/Modifications/RTFrontier/RTFrontier.asset",
        "Assets/Modifications/RTFrontier/RTFrontier.asset.meta",
        "Assets/Modifications/RTFrontier/Blueprints.meta",
        "Assets/Modifications/RTFrontier/Blueprints/RTFrontierCampaign.jbp",
        "Assets/Modifications/RTFrontier/Blueprints/RTFrontierCampaign.jbp.meta",
        "Assets/Modifications/RTFrontier/Content.meta",
        "Assets/Modifications/RTFrontier/Localization.meta",
        "Assets/Modifications/RTFrontier/Localization/enGB.json",
        "Assets/Modifications/RTFrontier/Scripts.meta",
        "Assets/Modifications/RTFrontier/Scripts/RTFrontier.Scripts.asmdef",
        "Assets/Modifications/RTFrontier/Scripts/RTFrontier.Scripts.asmdef.meta",
    ]
    for p in paths:
        check(os.path.isfile(os.path.join(ROOT, p)), f"missing required file: {p}")


def validate_json_and_manifests():
    info = load_json("src/RTFrontier/Info.json")
    owl = load_json("src/RTFrontier/OwlcatModificationManifest.json")
    repo = load_json("Repository.json")
    loc = load_json("Assets/Modifications/RTFrontier/Localization/enGB.json")
    asmdef = load_json("Assets/Modifications/RTFrontier/Scripts/RTFrontier.Scripts.asmdef")
    jbp = load_json("Assets/Modifications/RTFrontier/Blueprints/RTFrontierCampaign.jbp")
    if not all(x is not None for x in (info, owl, repo, loc, asmdef, jbp)):
        return

    check(info.get("Id") == "RTFrontier", "Info.json Id must be RTFrontier")
    check(info.get("AssemblyName") == "RTFrontier.dll", "Info.json AssemblyName must be RTFrontier.dll")
    check(info.get("EntryMethod") == "RTFrontier.Main.Load", "Info.json EntryMethod must be RTFrontier.Main.Load")
    check("MicroPatches" in info.get("Requirements", []),
          "Info.json Requirements must include MicroPatches (UMM dependency)")
    check("DPWeaponAssetPack" not in info.get("Requirements", []),
          "Info.json is UMM-level; DPWeaponAssetPack is an Owlmod, not a UMM mod")

    deps = {d.get("Name") for d in owl.get("Dependencies", []) if isinstance(d, dict)}
    check("MicroPatches" in deps, "Owlcat manifest Dependencies must include MicroPatches (#203)")
    check("DPWeaponAssetPack" in deps, "Owlcat manifest Dependencies must include DPWeaponAssetPack (#428)")

    versions = {
        "Info.json": info.get("Version"),
        "OwlcatModificationManifest.json": owl.get("Version"),
        "Repository.json": (repo.get("Releases") or [{}])[0].get("Version"),
    }
    asset = read("Assets/Modifications/RTFrontier/RTFrontier.asset")
    m = re.search(r"^\s*Version:\s*(\S+)", asset, re.MULTILINE)
    versions["RTFrontier.asset"] = m.group(1) if m else None
    check(len(set(versions.values())) == 1 and None not in versions.values(),
          f"mod versions are inconsistent: {versions}")

    check(asmdef.get("name") == "RTFrontier.Scripts", "asmdef name mismatch")
    check(isinstance(loc.get("strings"), list) and len(loc["strings"]) >= 2,
          "enGB.json must define localization strings")
    loc_strings = loc.get("strings") or []
    loc_values = {item.get("Key"): item.get("Value", "") for item in loc_strings if isinstance(item, dict)}
    required_loc_keys = [
        "RTF_Campaign_Description",
        "RTF_Campaign_PlayerRole",
        "RTF_Campaign_Setting",
        "RTF_Background_VoidMaster_Name",
        "RTF_Background_Seneschal_Name",
        "RTF_Background_ArchMilitant_Name",
        "RTF_Background_AstropathTranscendent_Name",
        "RTF_Background_Navigator_Name",
        "RTF_Background_Explorator_Name",
        "RTF_Background_Missionary_Name",
        "RTF_Background_MinorScion_Name",
        "RTF_Companion_Fireblade_Name",
        "RTF_Companion_Kommando_Name",
        "RTF_Companion_SquatProspector_Name",
        "RTF_Companion_TransubstantialInitiate_Name",
        "RTF_Companion_VoxOperator_Name",
        "RTF_Companion_NavyBreacher_Name",
    ]
    for key in required_loc_keys:
        check(key in loc_values, f"enGB.json missing localization key: {key}")
    campaign_desc = loc_values.get("RTF_Campaign_Description", "")
    check("agent of a Rogue Trader dynasty" in campaign_desc and "frontier world" in campaign_desc,
          "campaign description must state the player is an agent of a Rogue Trader dynasty on a frontier world")

    ids = read("src/RTFrontier/Campaign/RTFrontierCampaignIds.cs")
    asset_guid = re.search(r'CampaignAssetId\s*=\s*"([0-9a-f]{32})"', ids)
    type_id = re.search(r'CampaignTypeId\s*=\s*"([0-9a-f]{32})"', ids)
    check(asset_guid is not None and jbp.get("AssetId") == asset_guid.group(1),
          "BlueprintCampaign.jbp AssetId must match RTFrontierCampaignIds.CampaignAssetId")
    jbp_type = (jbp.get("Data") or {}).get("$type", "").split(",")[0].strip()
    check(type_id is not None and jbp_type == type_id.group(1),
          "BlueprintCampaign.jbp $type must use the BlueprintCampaign TypeId")


def validate_xml_and_code():
    for path in (
        "Directory.Build.props",
        "src/RTFrontier/RTFrontier.csproj",
        "stubs/RTFrontier.GameStubs/RTFrontier.GameStubs.csproj",
    ):
        try:
            ET.parse(os.path.join(ROOT, path))
            check(True, path)
        except Exception as exc:
            failures.append(f"{path}: invalid XML ({exc})")

    csproj = read("src/RTFrontier/RTFrontier.csproj")
    check("<TargetFramework>net48</TargetFramework>" in csproj, "src csproj must target net48")
    check("Microsoft.NETFramework.ReferenceAssemblies" in csproj,
          "src csproj must reference Microsoft.NETFramework.ReferenceAssemblies for stub builds")

    props = read("Directory.Build.props")
    for token in ("RT_GAME_DIR", "RT_MANAGED_DIR", "RT_USE_STUBS", "RTUseStubs",
                  "RogueTraderInstallDir", "RTPlayerLog"):
        check(token in props, f"Directory.Build.props must support {token}")

    csproj = read("src/RTFrontier/RTFrontier.csproj")
    check("PackageOwlcatMod" in csproj,
          "src csproj must include the real-mode Owlcat/UMM packaging target")

    release_wf = read(".github/workflows/release.yml")
    check("xADDBx/BuildOwlcatMod@v2" in release_wf,
          "release workflow must use the community BuildOwlcatMod pipeline")
    check("GAME_NAME: RogueTrader" in release_wf and "packages: read" in release_wf,
          "release workflow must target RogueTrader with packages: read")

    main = read("src/RTFrontier/Main.cs")
    check("[OwlcatModificationEnterPoint]" in main, "Main.cs must provide the Owlcat entry attribute")
    check("public static bool Load(UnityModManager.ModEntry" in main, "Main.cs must provide UMM Load entry")

    backgrounds = read("src/RTFrontier/Campaign/RTFrontierBackgrounds.cs")
    for name in (
        "Void-Master", "Seneschal", "Arch-Militant", "Astropath Transcendent",
        "Navigator", "Explorator", "Missionary", "Minor Scion",
    ):
        check(name in backgrounds, f"RTFrontierBackgrounds.cs missing background: {name}")

    companions = read("src/RTFrontier/Campaign/RTFrontierCompanions.cs")
    check(companions.count("RTFrontierCompanionStatus.Locked,") == 2,
          "RTFrontierCompanions.cs must lock exactly Fireblade and Kommando")
    check(companions.count("RTFrontierCompanionStatus.Provisional,") == 4,
          "RTFrontierCompanions.cs must mark the other four companions provisional")
    for name in (
        "T'au Fireblade", "Ork Kommando", "Ironhead Squat Prospector",
        "Transubstantial Initiate", "Ex-Militarum Vox-Operator", "Imperial Navy Breacher",
    ):
        check(name in companions, f"RTFrontierCompanions.cs missing companion: {name}")


def validate_unity_metas():
    assets_dir = os.path.join(ROOT, "Assets")
    guids = {}
    for dirpath, _, filenames in os.walk(assets_dir):
        for name in filenames:
            if not name.endswith(".meta"):
                continue
            full = os.path.join(dirpath, name)
            text = open(full, "r", encoding="utf-8-sig").read()
            m = re.search(r"^guid:\s*([0-9a-f]{32})\s*$", text, re.MULTILINE)
            rel = os.path.relpath(full, ROOT)
            if not m:
                failures.append(f"{rel}: missing or malformed guid")
                continue
            g = m.group(1)
            if g in guids:
                failures.append(f"duplicate Unity meta guid {g}: {guids[g]} and {rel}")
            guids[g] = rel
    check(len(guids) > 0, "no Unity .meta GUIDs found")

    editor_meta = read("Assets/Editor/Modification.cs.meta")
    script_guid = re.search(r"^guid:\s*([0-9a-f]{32})", editor_meta, re.MULTILINE)
    asset = read("Assets/Modifications/RTFrontier/RTFrontier.asset")
    ref_guid = re.search(r"m_Script:.*guid:\s*([0-9a-f]{32})", asset)
    check(script_guid and ref_guid and script_guid.group(1) == ref_guid.group(1),
          "RTFrontier.asset m_Script GUID must resolve to Assets/Editor/Modification.cs.meta")


def validate_packaging():
    sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
    try:
        import package_mod
        package_mod.self_test()
        check(True, "packaging pipeline self-test")
    except Exception as exc:
        failures.append(f"packaging pipeline self-test failed: {exc}")


def main():
    required_files()
    validate_json_and_manifests()
    validate_xml_and_code()
    validate_unity_metas()
    validate_packaging()

    print(f"RTFrontier structure validation: {passes} checks passed, {len(failures)} failed")
    for f in failures:
        print(f"  [FAIL] {f}")
    if failures:
        return 1
    print("  [PASS] layout, manifests, dependencies, BlueprintCampaign skeleton, XML and Unity metas")
    return 0


if __name__ == "__main__":
    sys.exit(main())
