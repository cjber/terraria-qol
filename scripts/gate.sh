#!/usr/bin/env bash
# Runs the pure-logic tests, then builds and packages the mod with tModLoader.
set -euo pipefail
cd "$(dirname "$0")/.."
export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"
export PATH="$DOTNET_ROOT:$PATH"
# Owned sources only: --folder ignores .gitignore and would walk .tml-save, .cache and .build.
dotnet format whitespace . --folder --include TerrariaQoL/ tests/ --verify-no-changes
dotnet run --project tests
tml=${TML_DIR:-$HOME/.local/share/Steam/steamapps/common/tModLoader}
# tModLoader loads FNA3D and SDL2 from its own Native folder, as its launcher does; CI runners have no system SDL2.
export LD_LIBRARY_PATH="$tml/Libraries/Native/Linux${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
if [[ ! -f $tml/tMLMod.targets || ! -f $tml/tModLoader.dll ]]; then
  echo "tModLoader not found at $tml (set TML_DIR to your tModLoader install)" >&2
  exit 1
fi
# Package into a repo-local save directory so the build never writes to your own tModLoader data.
save=$PWD/.tml-save
rm -rf "$PWD/.build"
dotnet build TerrariaQoL/TerrariaQoL.csproj -p:TmlDir="$tml" "-p:ExtraBuildModFlags=-tmlsavedirectory $save"
# The test-only capture helper is built here too, so a compile error shows up before a long capture run.
dotnet build tests/capture/TerrariaQoLCapture/TerrariaQoLCapture.csproj -p:TmlDir="$tml" "-p:ExtraBuildModFlags=-tmlsavedirectory $save"
mkdir -p dist
cp "$save/Mods/TerrariaQoL.tmod" dist/terraria-qol.tmod
echo "packaged dist/terraria-qol.tmod"
