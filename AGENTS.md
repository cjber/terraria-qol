# Terraria Quality of Life

tModLoader (Terraria) mod that adds surveyor's flags, a compass and map markers and bundles interface and client options into one mod: cursor opacity with held item icon, tile grid opacity, particle effect suppression, fog removal, Resource Packs search and a server-side PvP lock. Mod sources live in `TerrariaQoL/`; pure rules in `TerrariaQoL/Common/` have no Terraria types so `tests/` runs without tModLoader.

## Commands

- Setup: .NET 8 SDK and tModLoader 1.4.4 (pinned version and SHA-256 in `scripts/tml-version.txt`; `TML_DIR` overrides the Steam path).
- Gate: `scripts/gate.sh` (whitespace format check, `dotnet run --project tests`, mod build into `.tml-save/`, package `dist/terraria-qol.tmod`). Fails when tModLoader is missing.
- Tests only: `dotnet run --project tests`.
- Load smoke: `scripts/smoke.sh` after the gate (headless server on a small world, running the `TERRARIA_QOL_TEST=1` checks in `TerrariaQoLTestSystem`).
- Capture: `scripts/capture.sh` after the gate (client on Xvfb in a repo-local profile; `TERRARIA_QOL_CAPTURE=1` stages scenes in a fresh fixed-seed world and writes `docs/screenshots/`). Starts a temporary headless Steam client when none is running.
- Icons: `scripts/build_icon.py` rebuilds `icon.png`, `icon_small.png` and `media/icon-400.png` from the hand-placed pixel art in the script.
- Release: push a signed `vX.Y.Z` tag on `main` matching `TerrariaQoL/build.txt` and a `## [X.Y.Z]` section in `CHANGELOG.md`; `release.yml` builds with the pinned tModLoader and attaches the `.tmod` and CHANGELOG notes to the GitHub release. Publish to the Steam Workshop from tModLoader's Mod Sources menu.

## Conventions

- Keep the mod folder, assembly name, root namespace and `Mod` class named `TerrariaQoL`; the display name is Terraria Quality of Life.
- Keep Terraria-free rules in `TerrariaQoL/Common/` and test them in `tests/Program.cs`.
- Client settings live in `QoLConfig` with a `[Header]` per feature and an enable switch per feature; the server PvP lock lives in `PvpLockConfig`. Every new localization key needs a check in `TerrariaQoLTestSystem`.
- Default keybinds: Cycle cursor opacity `]`, Toggle tile grid `[`, Hold for full tile grid `\` (moved from `]` so it does not clash with the cursor cycle key), Toggle particle suppression `F7`, Toggle fog removal `F8`.
- Localization lives in `TerrariaQoL/Localization/en-US_Mods.TerrariaQoL.hjson`, starting at `Configs:`, `Keybinds:`, `Messages:` and `Command:` because the file name supplies `Mods.TerrariaQoL`.
- `tests/capture/TerrariaQoLCapture/` is a test-only capture helper loaded by `scripts/capture.sh`; it must stay out of the release package.
- `side = Both` is required by the server-side `PvpLockConfig`; the mod build writes to the repo-local `.tml-save/`, never to your own tModLoader data.
- tModLoader has no hook API for the vanilla cursor draws, tile grid draw, static dust, gore and particle spawns, surface fog power or Resource Packs screen; the hooks in `Common/` and `UI/` name why where they are patched.
- Use hyphens, commas or colons; no em or en dashes. Record player-facing changes under `## [Unreleased]` in `CHANGELOG.md`.

## Standards

- `repo-standards`
- `game-mod`
- `terraria-mod`

## Waivers

None.
