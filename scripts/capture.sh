#!/usr/bin/env bash
# Rebuilds docs/screenshots from a fresh fixed-seed world with the mod and the test-only
# capture helper loaded. Runs the tModLoader client on its own Xvfb display, never the user's.
set -euo pipefail
# Steam needs a D-Bus session bus. When the caller has none and dbus-daemon is
# available, start and own a private no-fork session daemon, export its address,
# and stop and reap it from cleanup. The daemon PID is $!, never parsed text.
private_bus_pid=
private_bus_address=
bus_address_file=
cleanup_private_bus() {
  if [[ ${private_bus_pid:-} =~ ^[0-9]+$ ]]; then
    kill -TERM "$private_bus_pid" 2>/dev/null || true
    wait "$private_bus_pid" 2>/dev/null || true
  fi
  private_bus_pid=
  if [[ -n ${bus_address_file:-} ]]; then
    rm -f "$bus_address_file"
    bus_address_file=
  fi
}
if [[ -z ${DBUS_SESSION_BUS_ADDRESS:-} ]] && command -v dbus-daemon >/dev/null 2>&1; then
  private_bus_pending=
  request_private_bus_stop() {
    private_bus_pending=$1
    if [[ ${private_bus_pid:-} =~ ^[0-9]+$ ]]; then
      kill -TERM "$private_bus_pid" 2>/dev/null || true
    fi
  }
  trap cleanup_private_bus EXIT
  trap 'request_private_bus_stop 130' INT
  trap 'request_private_bus_stop 143' TERM
  bus_address_file=$(mktemp "${TMPDIR:-/tmp}/capture-dbus-address.XXXXXX")
  dbus-daemon --session --nofork --print-address=1 > "$bus_address_file" 2>/dev/null &
  private_bus_pid=$!
  trap 'cleanup_private_bus; exit 130' INT
  trap 'cleanup_private_bus; exit 143' TERM
  if [[ -n ${private_bus_pending:-} ]]; then
    cleanup_private_bus
    exit "$private_bus_pending"
  fi
  set +e
  for _ in {1..200}; do
    [[ -s $bus_address_file ]] && break
    kill -0 "$private_bus_pid" 2>/dev/null || break
    sleep 0.05
  done
  if [[ -s $bus_address_file ]]; then
    if ! IFS= read -r private_bus_address < "$bus_address_file"; then
      private_bus_address=
    fi
  fi
  set -e
  rm -f "$bus_address_file"
  bus_address_file=
  if [[ -z ${private_bus_address:-} || ! ${private_bus_pid:-} =~ ^[0-9]+$ ]]; then
    cleanup_private_bus
    echo "could not start private D-Bus session" >&2
    exit 1
  fi
  export DBUS_SESSION_BUS_ADDRESS="$private_bus_address"
fi
cd "$(dirname "$0")/.."

export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"
export PATH="$DOTNET_ROOT:$PATH"
tml=${TML_DIR:-$HOME/.local/share/Steam/steamapps/common/tModLoader}
if [[ ! -f $tml/tModLoader.dll || ! -f $tml/tMLMod.targets ]]; then
  echo "tModLoader not found at $tml (set TML_DIR to your tModLoader install)" >&2
  exit 1
fi
if [[ ! -f dist/terraria-qol.tmod || -n $(find TerrariaQoL -type f -newer dist/terraria-qol.tmod -not -path '*/obj/*' -not -path '*/bin/*' -print -quit) ]]; then
  bash scripts/gate.sh
fi

save=$PWD/.tml-save/capture
scratch=${SCRATCH_DIR:-$HOME/.cache/agent-scratch/terraria-qol-capture}
out=$scratch/out
build_dir=$PWD/.build/TerrariaQoLCapture
world=TerrariaQoLCapture
rm -rf "$save" "$scratch" "$build_dir"
mkdir -p "$save/Mods" "$save/Worlds" "$save/home/.steam" "$out"

# Isolate tModLoader's logs and runtime directory under the scratch folder.
run_tml=$scratch/tml
mkdir -p "$run_tml/tModLoader-Logs"
for entry in "$tml"/*; do
  base=$(basename "$entry")
  if [[ $base == tModLoader-Logs || $base == tModLoader.dll ]]; then
    continue
  fi
  ln -s "$entry" "$run_tml/$base"
done
cp "$tml/tModLoader.dll" "$run_tml/tModLoader.dll"

# Build the test-only capture helper mod into the capture save; it is never part of dist/.
mkdir -p "$build_dir"
cp tests/capture/TerrariaQoLCapture/TerrariaQoLCapture.csproj \
  tests/capture/TerrariaQoLCapture/TerrariaQoLCapture.cs \
  tests/capture/TerrariaQoLCapture/CaptureSystem.cs \
  tests/capture/TerrariaQoLCapture/build.txt "$build_dir/"
cp TerrariaQoL/icon.png TerrariaQoL/icon_small.png "$build_dir/"
dotnet build "$build_dir/TerrariaQoLCapture.csproj" -c Debug -p:TmlDir="$tml" \
  "-p:ExtraBuildModFlags=-tmlsavedirectory $save" > "$scratch/helper-build.log" 2>&1 || {
  tail -n 40 "$scratch/helper-build.log" >&2
  exit 1
}
if [[ ! -f "$save/Mods/TerrariaQoLCapture.tmod" ]]; then
  echo "capture helper did not build into $save/Mods" >&2
  exit 1
fi

cp dist/terraria-qol.tmod "$save/Mods/TerrariaQoL.tmod"
printf '[\n  "TerrariaQoL",\n  "TerrariaQoLCapture"\n]\n' > "$save/Mods/enabled.json"
ln -sfn "$HOME/.local/share/Steam/linux64" "$save/home/.steam/sdk64"

# Create believable resource packs in the repo-local profile for the Resource Packs capture.
python3 - "$save/ResourcePacks" <<'PY'
import json
import sys
from pathlib import Path
from PIL import Image

root = Path(sys.argv[1])
root.mkdir(parents=True, exist_ok=True)
packs = {
    "ForestHD": {
        "Name": "Forest HD",
        "Author": "Pixel Grove",
        "Description": "Lush green trees and warm lighting",
        "colors": ((26, 62, 44), (46, 104, 58), (72, 142, 72), (114, 78, 45), (88, 156, 214)),
    },
    "DesertOasis": {
        "Name": "Desert Oasis",
        "Author": "Sunstone Studio",
        "Description": "Warm sand dunes and palm shadows",
        "colors": ((122, 86, 44), (198, 154, 82), (228, 196, 118), (62, 118, 74), (120, 190, 232)),
    },
    "OceanDepths": {
        "Name": "Ocean Depths",
        "Author": "Coral Echo",
        "Description": "Deep blue water and sea life",
        "colors": ((18, 50, 92), (30, 92, 150), (52, 140, 190), (220, 120, 96), (86, 196, 204)),
    },
    "CafeUI": {
        "Name": "Cafe UI",
        "Author": "Maple Leaf",
        "Description": "Warm cafe styled menus and icons",
        "colors": ((72, 46, 34), (132, 88, 54), (220, 188, 142), (248, 236, 214), (168, 62, 52)),
    },
    "GlowingMushroom": {
        "Name": "Glowing Mushroom",
        "Author": "Mossy Lantern",
        "Description": "Glowing cave biome",
        "colors": ((20, 26, 58), (44, 58, 110), (92, 112, 190), (148, 196, 240), (120, 84, 160)),
    },
    "ForestHDRedrawn": {
        "Name": "Forest HD Redrawn",
        "Author": "Pixel Grove",
        "Description": "Lush green trees redrawn",
        "colors": ((28, 72, 48), (52, 118, 62), (84, 162, 78), (126, 88, 50), (108, 178, 232)),
    },
    "StarryNight": {
        "Name": "Starry Night",
        "Author": "Nova Ink",
        "Description": "Night sky interface",
        "colors": ((12, 16, 42), (22, 30, 72), (40, 54, 112), (224, 220, 180), (126, 146, 220)),
    },
}

def make_icon(colors):
    dark, base, light, accent, sky = colors
    im = Image.new("RGBA", (32, 32), dark + (255,))
    pixels = im.load()
    for y in range(32):
        for x in range(32):
            if y < 14:
                pixels[x, y] = sky + (255,)
            else:
                pixels[x, y] = base + (255,)
    # Tree or subject silhouette with hard pixels.
    for y in range(5, 18):
        half = 1 + (y - 5) // 2
        for x in range(16 - half, 16 + half + 1):
            if 0 <= x < 32:
                pixels[x, y] = light + (255,)
    for y in range(17, 26):
        for x in range(14, 18):
            pixels[x, y] = accent + (255,)
    for x in range(7, 25):
        pixels[x, 27] = dark + (255,)
        pixels[x, 28] = dark + (255,)
    for y in range(14, 27):
        pixels[6, y] = dark + (255,)
        pixels[25, y] = dark + (255,)
    return im

for folder, info in packs.items():
    pack = root / folder
    pack.mkdir(parents=True, exist_ok=True)
    manifest = {
        "Name": info["Name"],
        "Author": info["Author"],
        "Description": info["Description"],
        "Version": {"major": 1, "minor": 0},
    }
    (pack / "pack.json").write_text(json.dumps(manifest, indent=2) + "\n")
    make_icon(info["colors"]).save(pack / "icon.png")
PY

tml_version=$(sed -n 's/^tml_version=//p' scripts/tml-version.txt)
if [[ -z $tml_version ]]; then
  echo "tml_version is missing from scripts/tml-version.txt" >&2
  exit 1
fi
cat > "$save/config.json" <<JSON
{
  "Language": "en-US",
  "Fullscreen": false,
  "WindowMaximized": false,
  "WindowBorderless": true,
  "DisplayWidth": 1600,
  "DisplayHeight": 900,
  "UIScale": 1.0,
  "Zoom": 1.0,
  "MapEnabled": false,
  "AutoSave": false,
  "QuickLaunch": true,
  "ThrottleWhenInactive": false,
  "ShowItemText": true,
  "SeenFirstLaunchModderWelcomeMessage": true,
  "ShowFirstLaunchWelcomeMessage": false,
  "BetaUpgradeWelcomed144": true,
  "LastLaunchedTModLoaderVersion": "$tml_version",
  "ResourcePacks": [
    {"FileName": "GlowingMushroom", "Enabled": true, "SortingOrder": 0},
    {"FileName": "ForestHDRedrawn", "Enabled": true, "SortingOrder": 1},
    {"FileName": "StarryNight", "Enabled": true, "SortingOrder": 2}
  ]
}
JSON

export LD_LIBRARY_PATH="$run_tml/Libraries/Native/Linux${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
export SDL_AUDIODRIVER=dummy ALSOFT_DRIVERS=null

steam_display=
steam_xvfb_pid=
started_steam=0
gen_pid=
client_pid=
cleanup() {
  set +e
  trap '' INT TERM
  trap - EXIT
  if [[ -n ${gen_pid:-} ]] && kill -0 "$gen_pid" 2>/dev/null; then
    printf 'exit\n' >&3 2>/dev/null
    sleep 1
    kill "$gen_pid" 2>/dev/null
    wait "$gen_pid" 2>/dev/null
  fi
  exec 3>&- 2>/dev/null || true
  rm -f "$scratch/gen.stdin"
  if [[ -n ${client_pid:-} ]]; then
    kill -- -"$client_pid" 2>/dev/null
    kill "$client_pid" 2>/dev/null
    wait "$client_pid" 2>/dev/null
  fi
  if (( started_steam )); then
    DISPLAY=":$steam_display" steam -shutdown >/dev/null 2>&1 || true
    sleep 4
    # Only the Steam on this script's own display: one opened elsewhere meanwhile stays up.
    mapfile -t ours < <(for pid in $(ps -eo pid=,comm= | awk '$2 == "steam" || $2 == "steamwebhelper" { print $1 }'); do
      tr '\0' '\n' < "/proc/$pid/environ" 2>/dev/null | grep -qx "DISPLAY=:$steam_display" && echo "$pid"
    done)
    if (( ${#ours[@]} )); then
      kill "${ours[@]}" 2>/dev/null
      sleep 2
      kill -9 "${ours[@]}" 2>/dev/null
    fi
    if [[ -n ${steam_xvfb_pid:-} ]] && kill -0 "$steam_xvfb_pid" 2>/dev/null; then
      kill "$steam_xvfb_pid" 2>/dev/null || true
      wait "$steam_xvfb_pid" 2>/dev/null || true
    fi
  fi
  cleanup_private_bus
}
trap cleanup EXIT
trap 'exit 130' INT
trap 'exit 143' TERM

# tModLoader's client needs a running Steam client. Start a temporary headless one on its own
# Xvfb display when none is running, and stop only the processes started here.
if ! ps -eo comm= | grep -qx steamwebhelper; then
  started_steam=1
  for n in $(seq 120 199); do
    if [[ ! -e /tmp/.X11-unix/X$n ]]; then
      steam_display=$n
      break
    fi
  done
  if [[ -z $steam_display ]]; then
    echo "no free X display for Steam" >&2
    exit 1
  fi
  Xvfb ":$steam_display" -screen 0 1024x768x24 -nolisten tcp > "$scratch/steam-xvfb.log" 2>&1 &
  steam_xvfb_pid=$!
  sleep 1
  setsid env DISPLAY=":$steam_display" SDL_AUDIODRIVER=dummy ALSOFT_DRIVERS=null \
    steam -silent -nobrowser -noreactlogin -nobootstrapupdate -skipinitialbootstrap \
    > "$scratch/steam.log" 2>&1 &
  deadline=$(($(date +%s) + 60))
  while (( $(date +%s) < deadline )); do
    if ps -eo comm= | grep -qx steamwebhelper; then
      sleep 15
      break
    fi
    sleep 1
  done
  if ! ps -eo comm= | grep -qx steamwebhelper; then
    echo "temporary Steam did not start" >&2
    tail -n 40 "$scratch/steam.log" >&2 || true
    exit 1
  fi
fi

# Generate a fresh small world on a dedicated server so the client opens the same fixed scene.
genlog=$scratch/gen.log
fifo=$scratch/gen.stdin
mkfifo "$fifo"
exec 3<>"$fifo"
port=$((20000 + (RANDOM % 20000)))
( cd "$run_tml" && exec env -u TERRARIA_QOL_CAPTURE -u TERRARIA_QOL_CAPTURE_DIR \
    dotnet "$run_tml/tModLoader.dll" -server -nosteam -tmlsavedirectory "$save" -modpath "$save/Mods" \
    -world "$save/Worlds/$world.wld" -autocreate 1 -seed terraria-qol-capture -worldname "$world" -port "$port" ) \
  <&3 > "$genlog" 2>&1 &
gen_pid=$!
deadline=$(($(date +%s) + 180))
ready=0
while (( $(date +%s) < deadline )); do
  if ! kill -0 "$gen_pid" 2>/dev/null; then
    echo "world generation server exited early" >&2
    tail -n 60 "$genlog" >&2 || true
    exit 1
  fi
  if grep -q 'Server started' "$genlog" 2>/dev/null; then
    ready=1
    break
  fi
  sleep 1
done
if (( ! ready )); then
  echo "timed out generating the capture world" >&2
  tail -n 80 "$genlog" >&2 || true
  exit 1
fi
printf 'exit\n' >&3
wait "$gen_pid" || true
gen_pid=
exec 3>&-
rm -f "$fifo"
sleep 2

run_client() {
  local logfile=$1
  local log=$save/"$(basename "$logfile")"
  export CAPTURE_SAVE="$save" CAPTURE_TML="$run_tml" CAPTURE_WORLD="$world"
  setsid xvfb-run -n $((300 + RANDOM % 600)) -a -s "-screen 0 1600x900x24 -nolisten tcp" bash -c '
    export HOME="$CAPTURE_SAVE/home"
    export XDG_DATA_HOME="$CAPTURE_SAVE/home/.local/share"
    export XDG_CONFIG_HOME="$CAPTURE_SAVE/home/.config"
    export XDG_CACHE_HOME="$CAPTURE_SAVE/home/.cache"
    export LD_LIBRARY_PATH="$CAPTURE_TML/Libraries/Native/Linux${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
    export SDL_AUDIODRIVER=disk SDL_DISKAUDIOFILE=/dev/null SDL_VIDEODRIVER=x11 GDK_BACKEND=x11 XDG_SESSION_TYPE=x11
    export ALSOFT_DRIVERS=null
    export TERRARIA_QOL_CAPTURE=1
    export TERRARIA_QOL_CAPTURE_DIR="'"$out"'"
    unset WAYLAND_DISPLAY
    cd "$CAPTURE_TML"
    exec dotnet "$CAPTURE_TML/tModLoader.dll" -nosteam \
      -tmlsavedirectory "$CAPTURE_SAVE" -modpath "$CAPTURE_SAVE/Mods" \
      -skipselect "Capture:$CAPTURE_WORLD"
  ' > "$log" 2>&1 &
  client_pid=$!
  local deadline=$(($(date +%s) + 600))
  local captured=0
  while (( $(date +%s) < deadline )); do
    if grep -q 'TERRARIA_QOL_CAPTURE DONE' "$log" 2>/dev/null; then
      captured=1
      break
    fi
    if grep -q 'TERRARIA_QOL_CAPTURE FAIL' "$log" 2>/dev/null; then
      break
    fi
    if grep -q 'Please ensure Steam is logged in and running\|Fatal Error\|An error occurred while loading' "$log" 2>/dev/null; then
      break
    fi
    if grep -q 'Video Diver: offscreen\|Invalid MIT-MAGIC-COOKIE\|Failed to create graphics device' "$log" 2>/dev/null; then
      echo "the client got no 1600x900 X display (offscreen or display error)" >&2
      break
    fi
    if ! kill -0 "$client_pid" 2>/dev/null; then
      break
    fi
    sleep 1
  done
  if grep -q 'TERRARIA_QOL_CAPTURE FAIL' "$log" 2>/dev/null; then
    echo "capture mode reported a failure" >&2
    grep 'TERRARIA_QOL_CAPTURE' "$log" >&2 || true
    kill -- -"$client_pid" 2>/dev/null || true
    wait "$client_pid" 2>/dev/null || true
    client_pid=
    exit 1
  fi
  if (( ! captured )); then
    echo "timed out waiting for the capture run" >&2
    tail -n 100 "$log" >&2 || true
    kill -- -"$client_pid" 2>/dev/null || true
    wait "$client_pid" 2>/dev/null || true
    client_pid=
    exit 1
  fi
  for _ in 1 2 3 4 5; do
    if ! kill -0 "$client_pid" 2>/dev/null; then break; fi
    sleep 1
  done
  kill -- -"$client_pid" 2>/dev/null || true
  wait "$client_pid" 2>/dev/null || true
  client_pid=
}

run_client "$scratch/client-world.log"

python3 - "$out" <<'PY'
import os
import shutil
import sys
from pathlib import Path
from PIL import Image, ImageStat

out = Path(sys.argv[1])
dest = Path("docs/screenshots")
names = [
    "cursor.png",
    "cursor-opaque.png",
    "tile-grid.png",
    "tile-grid-full.png",
    "particles-visible.png",
    "particles-suppressed.png",
    "fog-vanilla.png",
    "fog.png",
    "pvp-lock.png",
    "lead-build.png",
    "lead-flags.png",
    "flag-colours.png",
    "flag-map.png",
    "compass.png",
    "resource-packs.png",
]
# Daylight scenes must not be dark; the Resource Packs menu is a dark panel on a dark background.
max_dark = {"resource-packs.png": 0.5}
failed = set()
# Passing shots are copied even when others fail; CAPTURE_SHOTS=a,b judges and copies only those.
only = os.environ.get("CAPTURE_SHOTS", "").replace(",", " ").split()
if only:
    unknown = set(only) - {name[:-4] for name in names}
    if unknown:
        sys.exit(f"unknown CAPTURE_SHOTS: {', '.join(sorted(unknown))}")
    names = [name for name in names if name[:-4] in only]
for name in names:
    path = out / name
    if not path.is_file():
        print(f"missing capture {path}", file=sys.stderr)
        failed.add(name)
        continue
    im = Image.open(path).convert("RGB")
    w, h = im.size
    stat = ImageStat.Stat(im)
    mean = sum(stat.mean) / 3.0
    std = sum(stat.stddev) / 3.0
    pixels = list(im.resize((160, 90)).getdata())
    dark = sum(1 for r, g, b in pixels if (r + g + b) / 3.0 < 20) / len(pixels)
    print(f"{name}: {w}x{h} mean={mean:.1f} std={std:.1f} dark={dark:.2f}")
    quadrants = [im.crop((x, y, x + w // 2, y + h // 2)) for x in (0, w // 2) for y in (0, h // 2)]
    for q in quadrants:
        qp = list(q.resize((80, 45)).getdata())
        if sum(1 for r, g, b in qp if r + g + b < 15) / len(qp) > 0.6 and name != "resource-packs.png":
            print("  rejected: a quadrant is mostly pure black", file=sys.stderr)
            failed.add(name)
            break
    if w < 1600 or h < 900:
        print(f"  rejected: too small", file=sys.stderr)
        failed.add(name)
    if mean < 20.0 or std < 8.0:
        print(f"  rejected: dark or blank", file=sys.stderr)
        failed.add(name)
    limit = max_dark.get(name, 0.15)
    if dark > limit:
        print(f"  rejected: too many dark pixels ({dark:.2f} over {limit})", file=sys.stderr)
        failed.add(name)
import numpy as np
pairs = [
    ("cursor.png", "cursor-opaque.png", 30),
    ("tile-grid.png", "tile-grid-full.png", 400),
    ("particles-visible.png", "particles-suppressed.png", 3000),
    ("fog-vanilla.png", "fog.png", 50000),
]
for first, second, minimum in pairs:
    if first not in names and second not in names:
        continue
    if {first, second} & failed or not (out / first).is_file() or not (out / second).is_file():
        print(f"  rejected: {first} and {second} are a pair and one of them failed", file=sys.stderr)
        failed.update((first, second))
        continue
    a = np.asarray(Image.open(out / first).convert("RGB"), dtype=int)
    b = np.asarray(Image.open(out / second).convert("RGB"), dtype=int)
    changed = int((np.abs(a - b).sum(axis=2) > 40).sum())
    if first == "tile-grid.png":
        # The grid sits in the sky above the house; only the grid differs between these frames there.
        changed = int((np.abs(a[:330] - b[:330]).sum(axis=2) > 40).sum())
    print(f"{first} vs {second}: {changed} changed pixels")
    if changed < minimum:
        print(f"  rejected: the pair looks the same ({changed} < {minimum})", file=sys.stderr)
        failed.update((first, second))
dest.mkdir(parents=True, exist_ok=True)
passed = [name for name in names if name not in failed]
for name in passed:
    shutil.copyfile(out / name, dest / name)
print("captured docs/screenshots/" + ", ".join(passed))
rejected = [name[:-4] for name in names if name in failed]
if rejected:
    sys.exit(f"rejected: {', '.join(rejected)}; redo with CAPTURE_SHOTS={','.join(rejected)}")
PY
