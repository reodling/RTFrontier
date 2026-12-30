#!/usr/bin/env python3
"""Assemble a deployable RTFrontier mod folder and Nexus/Vortex-ready zip.

Combines the Unity/Owlmod content tree (either Unity's Build/RTFrontier output
or the tracked Assets/Modifications/RTFrontier skeleton) with the compiled
RTFrontier.dll from src/RTFrontier/bin/Release, and writes the settings and
Bundles/ directory the Owlcat loader requires.

Usage:
    python3 tools/package_mod.py                     # normal release package
    python3 tools/package_mod.py --unity-build Build/RTFrontier
    python3 tools/package_mod.py --allow-stub         # CI smoke test only
    python3 tools/package_mod.py --self-test          # zero-install pipeline test

A DLL compiled against stubs/RTFrontier.GameStubs is rejected by default: it
is a compile-check artifact, not a shippable assembly.
"""

import argparse
import json
import os
import shutil
import sys
import tempfile
import zipfile

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
MOD_NAME = "RTFrontier"
STUB_MARKER = b"RTFrontier.GameStubs"

SETTINGS_FILENAME = "OwlcatModificationSettings.json"
# The Owlcat loader dereferences these two collections on every scene load;
# omitting either throws a NullReferenceException and hangs the loading screen.
DEFAULT_SETTINGS = {
    "BundlesLayout": {"m_Guids": [], "m_Bundles": []},
    "BundleDependencies": {"m_List": []},
}


def read_json(path):
    with open(path, "r", encoding="utf-8-sig") as f:
        return json.load(f)


def write_json(path, data):
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        json.dump(data, f, indent=2, ensure_ascii=False)
        f.write("\n")


def is_stub_compiled_dll(dll_path):
    with open(dll_path, "rb") as f:
        return STUB_MARKER in f.read()


def check_package_dir(mod_dir):
    """Return a list of defects that would stop the game from loading the mod."""
    errors = []
    required = [
        "Info.json",
        "OwlcatModificationManifest.json",
        SETTINGS_FILENAME,
        "RTFrontier.dll",
        "Bundles",
    ]
    for name in required:
        if not os.path.exists(os.path.join(mod_dir, name)):
            errors.append(f"missing {name}")

    settings_path = os.path.join(mod_dir, SETTINGS_FILENAME)
    if os.path.isfile(settings_path):
        try:
            settings = read_json(settings_path)
            if not isinstance(settings.get("BundlesLayout", {}).get("m_Bundles"), list):
                errors.append(f"{SETTINGS_FILENAME}: BundlesLayout.m_Bundles must be a list")
            if not isinstance(settings.get("BundleDependencies", {}).get("m_List"), list):
                errors.append(f"{SETTINGS_FILENAME}: BundleDependencies.m_List must be a list")
        except Exception as exc:
            errors.append(f"{SETTINGS_FILENAME}: invalid JSON ({exc})")

    bundles_dir = os.path.join(mod_dir, "Bundles")
    if os.path.isdir(bundles_dir) and not os.listdir(bundles_dir):
        errors.append("Bundles/ is empty (file-based mod managers drop empty folders)")

    for jbp_patch in _iter_files(os.path.join(mod_dir, "Blueprints"), ".jbp_patch"):
        text = open(jbp_patch, "r", encoding="utf-8-sig").read()
        # Component patches use a strict enum converter; numeric m_Flags stops the
        # game when the patched blueprint loads. It must be a string, e.g. "0".
        import re
        if re.search(r"m_Flags\"?\s*:\s*\d", text):
            errors.append(f"{os.path.relpath(jbp_patch, mod_dir)}: m_Flags must be a string")

    return errors


def _iter_files(directory, suffix=None):
    if not os.path.isdir(directory):
        return
    for base, _, names in os.walk(directory):
        for name in names:
            if suffix is None or name.endswith(suffix):
                yield os.path.join(base, name)


def package(unity_content, assembly, out_dir, version, allow_stub=False):
    stage_root = tempfile.mkdtemp(prefix="rtfrontier-package-")
    try:
        mod_dir = os.path.join(stage_root, MOD_NAME)
        os.makedirs(mod_dir)

        # Copy tracked / Unity-built content (Blueprints, Localization, Content,
        # .asset, asmdefs, metas). Skip Unity's Build/RTFrontier assembly output
        # duplicates and never bundle third-party dependency files.
        for entry in sorted(os.listdir(unity_content)):
            src = os.path.join(unity_content, entry)
            dst = os.path.join(mod_dir, entry)
            if os.path.isdir(src):
                shutil.copytree(src, dst, ignore=shutil.ignore_patterns(".gitkeep"))
            elif os.path.isfile(src) and not entry.endswith(".meta"):
                shutil.copy2(src, dst)

        # Copy manifests from the code project (authoritative dependencies).
        for name in ("Info.json", "OwlcatModificationManifest.json"):
            shutil.copy2(os.path.join(ROOT, "src", MOD_NAME, name), os.path.join(mod_dir, name))

        # Ship the compiled assembly.
        if not os.path.isfile(assembly):
            raise FileNotFoundError(
                f"{assembly} not found; build with: dotnet build src/RTFrontier/RTFrontier.csproj -c Release"
            )
        if is_stub_compiled_dll(assembly) and not allow_stub:
            raise RuntimeError(
                f"{assembly} was compiled against RTFrontier.GameStubs (compile-check only). "
                "Rebuild in real mode with -p:RTUseStubs=false and real Rogue Trader assemblies, "
                "or pass --allow-stub for a CI smoke test."
            )
        shutil.copy2(assembly, os.path.join(mod_dir, f"{MOD_NAME}.dll"))

        # Guarantee the loader-mandated Bundles folder and settings sections.
        bundles_dir = os.path.join(mod_dir, "Bundles")
        os.makedirs(bundles_dir, exist_ok=True)
        if not os.listdir(bundles_dir):
            with open(os.path.join(bundles_dir, ".keep"), "w", encoding="utf-8") as f:
                f.write("Keeps Bundles/ present so the Owlcat loader does not throw before loading blueprints.\n")
        write_json(os.path.join(mod_dir, SETTINGS_FILENAME), DEFAULT_SETTINGS)

        errors = check_package_dir(mod_dir)
        if errors:
            raise RuntimeError("packaged mod failed validation:\n  " + "\n  ".join(errors))

        os.makedirs(out_dir, exist_ok=True)
        zip_path = os.path.join(out_dir, f"{MOD_NAME}-{version}.zip")
        with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as zf:
            for path in sorted(_iter_files(stage_root)):
                zf.write(path, os.path.relpath(path, stage_root).replace(os.sep, "/"))
        return mod_dir, zip_path
    finally:
        shutil.rmtree(stage_root, ignore_errors=True)


def self_test():
    with tempfile.TemporaryDirectory(prefix="rtfrontier-selftest-") as tmp:
        content = os.path.join(tmp, "content")
        os.makedirs(os.path.join(content, "Blueprints"))
        os.makedirs(os.path.join(content, "Localization"))
        shutil.copy2(
            os.path.join(ROOT, "Assets/Modifications/RTFrontier/Blueprints/RTFrontierCampaign.jbp"),
            os.path.join(content, "Blueprints/RTFrontierCampaign.jbp"),
        )
        shutil.copy2(
            os.path.join(ROOT, "Assets/Modifications/RTFrontier/Localization/enGB.json"),
            os.path.join(content, "Localization/enGB.json"),
        )

        real_dll = os.path.join(tmp, "RTFrontier.dll")
        with open(real_dll, "wb") as f:
            f.write(b"MZ-synthetic-real-assembly")
        out_dir = os.path.join(tmp, "dist")
        _, zip_path = package(content, real_dll, out_dir, "0.1.0")

        with zipfile.ZipFile(zip_path) as zf:
            names = set(zf.namelist())
            expected = {
                "RTFrontier/Info.json",
                "RTFrontier/OwlcatModificationManifest.json",
                "RTFrontier/OwlcatModificationSettings.json",
                "RTFrontier/RTFrontier.dll",
                "RTFrontier/Bundles/.keep",
                "RTFrontier/Blueprints/RTFrontierCampaign.jbp",
                "RTFrontier/Localization/enGB.json",
            }
            missing = expected - names
            assert not missing, f"zip missing entries: {sorted(missing)}"
            settings = json.loads(zf.read("RTFrontier/OwlcatModificationSettings.json"))
            assert settings == DEFAULT_SETTINGS, "unexpected OwlcatModificationSettings.json"

        # Stub-built DLL must be refused unless explicitly allowed.
        stub_dll = os.path.join(tmp, "StubRTFrontier.dll")
        with open(stub_dll, "wb") as f:
            f.write(b"MZ" + STUB_MARKER)
        try:
            package(content, stub_dll, out_dir, "0.1.0")
        except RuntimeError as exc:
            assert "RTFrontier.GameStubs" in str(exc)
        else:
            raise AssertionError("stub-built DLL was not rejected")

        _, allowed_zip = package(content, stub_dll, out_dir, "0.1.0", allow_stub=True)
        assert os.path.isfile(allowed_zip)
        print("package_mod.py self-test: PASS (layout, settings, zip, stub guard)")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--unity-build", default=None,
                        help="Unity Build/RTFrontier output (default: Build/RTFrontier if present, else Assets/Modifications/RTFrontier)")
    parser.add_argument("--assembly", default=os.path.join(ROOT, "src", MOD_NAME, "bin", "Release", f"{MOD_NAME}.dll"))
    parser.add_argument("--out-dir", default=os.path.join(ROOT, "dist"))
    parser.add_argument("--version", default=None)
    parser.add_argument("--allow-stub", action="store_true", help="allow a stub-built DLL (CI smoke test only)")
    parser.add_argument("--self-test", action="store_true", help="run zero-install pipeline test and exit")
    args = parser.parse_args()

    if args.self_test:
        self_test()
        return 0

    unity_default = os.path.join(ROOT, "Build", MOD_NAME)
    unity_content = args.unity_build or (
        unity_default if os.path.isdir(unity_default)
        else os.path.join(ROOT, "Assets", "Modifications", MOD_NAME)
    )
    if not os.path.isdir(unity_content):
        parser.error(f"Unity content directory not found: {unity_content}")

    version = args.version or read_json(
        os.path.join(ROOT, "src", MOD_NAME, "OwlcatModificationManifest.json")
    )["Version"]

    try:
        mod_dir, zip_path = package(unity_content, args.assembly, args.out_dir, version, args.allow_stub)
    except (FileNotFoundError, RuntimeError) as exc:
        print(f"ERROR: {exc}", file=sys.stderr)
        return 1
    print(f"Packaged {len(os.listdir(mod_dir))} entries -> {zip_path}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
