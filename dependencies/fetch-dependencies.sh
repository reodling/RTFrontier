#!/usr/bin/env bash
#
# fetch-dependencies.sh — gather the RTFrontier dependencies listed in
# Rogue_Trader_Side_Campaign_Design_Doc-v2.pdf §4 (pages 7-8).
#
# What it does:
#   1. Shallow-clones the open-source GitHub repos into src/ (pinned to the
#      exact commits recorded in dependencies/README.md, best-effort).
#   2. Downloads the published GitHub release packages into releases/.
#   3. Verifies every release artifact against checksums.sha256.
#
# It is safe to re-run: existing clones are left untouched, and release files
# whose SHA-256 already matches checksums.sha256 are not downloaded again.
#
# It does NOT download the two Nexus-only packs (Expanse Asset Pack #884 and
# Archetype Framework #933); those require a logged-in browser session. See
# README.md "Manual Nexus downloads".
#
# Usage:  ./fetch-dependencies.sh
# Requires: bash, git, curl, sha256sum (coreutils).

set -euo pipefail

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$SCRIPT_DIR"

SRC_DIR="src"
REL_DIR="releases"
CHECKSUMS="checksums.sha256"
mkdir -p "$SRC_DIR" "$REL_DIR"

# name | clone url | pinned commit (from README.md)
REPOS="
RTModificationTemplate|https://github.com/OwlcatOpenSource/RTModificationTemplate.git|f6fbbe0855ad6c1ea6db4e81c746c9c8e958ff50
MicroPatches|https://github.com/microsoftenator2022/MicroPatches.git|c9e60bbef9efc5c5010d1cf65f91b441a1898ca3
Mods.RogueTrader.Shared|https://github.com/mindattic/Mods.RogueTrader.Shared.git|108cd136369ea758ef9aa37306e9ee86e24a8dae
PlayableX|https://github.com/xADDBx/PlayableX.git|91dd5f96582bb2818c3c79a0740fd5fe17395f6f
ToyBox-RogueTrader|https://github.com/xADDBx/ToyBox-RogueTrader.git|f0beb42760d086d038f0daee0d9f7225050965f7
RT_Formation_Fixer|https://github.com/DarthParametric/RT_Formation_Fixer.git|76512b407c6cb683ec64946017490b9e1c639dc5
RT_Weapon_Asset_Pack|https://github.com/DarthParametric/RT_Weapon_Asset_Pack.git|2bf924e42086b8364c5b0872555b465aa03edb9e
RTTransmog|https://github.com/xADDBx/RTTransmog.git|8670e2a9295f1938e6180029324bb010229f80e3
ReDress-WH40K-Rogue-Trader|https://github.com/xADDBx/ReDress-WH40K-Rogue-Trader.git|eba05bed4904561bf7b06575134143b83c62b897
"

# url | local filename (must match the paths in checksums.sha256)
ARTIFACTS="
https://github.com/microsoftenator2022/MicroPatches/releases/download/v1.21.1/MicroPatches-Mod-1.21.1.zip|MicroPatches-Mod-1.21.1.zip
https://github.com/microsoftenator2022/MicroPatches/releases/download/v1.20/MicroPatches-Editor-Installer.exe|MicroPatches-Editor-Installer-v1.20.exe
https://github.com/DarthParametric/RT_Weapon_Asset_Pack/releases/download/1.1.0/DPWeaponAssetPack_Template_Folder.zip|DPWeaponAssetPack_Template_Folder-1.1.0.zip
https://github.com/DarthParametric/RT_Weapon_Asset_Pack/releases/download/1.1.0/DPWeaponLascannonVFX_Example_VFX_Assets.zip|DPWeaponLascannonVFX_Example_VFX_Assets-1.1.0.zip
https://github.com/xADDBx/PlayableX/releases/download/v1.2.2/PlayableX-1.2.2.zip|PlayableX-1.2.2.zip
https://github.com/xADDBx/ToyBox-RogueTrader/releases/download/v2.0.38/ToyBox-2.0.38.zip|ToyBox-2.0.38.zip
https://github.com/xADDBx/RTTransmog/releases/download/v0.8.5/RTTransmog-0.8.5.zip|RTTransmog-0.8.5.zip
https://github.com/xADDBx/ReDress-WH40K-Rogue-Trader/releases/download/v1.4.8/ReDress-1.4.8.zip|ReDress-1.4.8.zip
"

expected_hash() { # $1 = filename under releases/
  [ -f "$CHECKSUMS" ] || return 0
  awk -v p="releases/$1" '$2 == p { print $1; exit }' "$CHECKSUMS"
}

gather_repo() {
  local name="$1" url="$2" sha="$3" dest="$SRC_DIR/$name"
  if [ -d "$dest/.git" ]; then
    local head
    head="$(git -C "$dest" rev-parse --short HEAD 2>/dev/null || echo unknown)"
    echo "== clone cached: $name ($head) — leaving untouched"
    return 0
  fi
  echo "== cloning $name"
  git clone --depth 1 --quiet "$url" "$dest"
  if [ -n "$sha" ]; then
    # Best-effort pin to the recorded commit (GitHub allows fetch-by-SHA).
    if git -C "$dest" fetch --depth 1 --quiet origin "$sha" 2>/dev/null \
       && git -C "$dest" checkout --quiet "$sha" 2>/dev/null; then
      echo "   pinned to ${sha:0:12}"
    else
      echo "   using default-branch tip $(git -C "$dest" rev-parse --short HEAD) (pin $sha unavailable)"
    fi
  fi
}

gather_artifact() {
  local url="$1" file="$2" dest="$REL_DIR/$file"
  local exp actual
  exp="$(expected_hash "$file")"
  if [ -f "$dest" ]; then
    actual="$(sha256sum "$dest" | awk '{print $1}')"
    if [ -z "$exp" ] || [ "$actual" = "$exp" ]; then
      echo "== release cached: $file"
      return 0
    fi
    echo "== hash mismatch, re-downloading: $file"
    rm -f "$dest"
  else
    echo "== downloading: $file"
  fi
  local tmp="$dest.part"
  curl -fL --retry 3 --connect-timeout 20 -o "$tmp" "$url"
  if [ -n "$exp" ]; then
    actual="$(sha256sum "$tmp" | awk '{print $1}')"
    if [ "$actual" != "$exp" ]; then
      rm -f "$tmp"
      echo "ERROR: checksum mismatch for $file" >&2
      echo "  expected $exp" >&2
      echo "  got      $actual" >&2
      return 1
    fi
  fi
  mv "$tmp" "$dest"
}

echo "### Source repositories -> $SRC_DIR/"
while IFS='|' read -r name url sha; do
  [ -z "${name// }" ] && continue
  gather_repo "$name" "$url" "$sha"
done <<< "$REPOS"

echo
echo "### Release artifacts -> $REL_DIR/"
while IFS='|' read -r url file; do
  [ -z "${url// }" ] && continue
  gather_artifact "$url" "$file"
done <<< "$ARTIFACTS"

echo
echo "### Verifying checksums"
if [ -f "$CHECKSUMS" ]; then
  if sha256sum -c "$CHECKSUMS" >/dev/null; then
    echo "All release artifacts verified against $CHECKSUMS."
  else
    echo "WARNING: one or more artifacts failed verification. Re-run this script." >&2
    exit 1
  fi
else
  echo "No $CHECKSUMS found; skipped verification."
fi

cat <<'NOTE'

Done. Remaining manual step:
  * Expanse Asset Pack (Nexus #884)  and  Archetype Framework (Nexus #933)
    must be downloaded from Nexus while logged in. See dependencies/README.md.

Next on the Windows modding machine: install Rogue Trader + Unity 2021.3.3f1,
point the template at the game, and run the MicroPatches editor installer.
NOTE
