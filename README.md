<p align="center"><img src="media/icon-400.png" width="96" height="96" alt="Terraria Quality of Life icon"></p>
<h1 align="center">Terraria Quality of Life</h1>

Terraria Quality of Life is a tModLoader mod for Terraria 1.4.4 that collects six small interface and client options into one mod: a fading cursor with a held item icon, tile grid opacity, particle effect suppression, fog removal, Resource Packs search and a server PvP lock. The client options live in one config with a section per feature, and each can be switched off.

[![CI](https://github.com/cjber/terraria-qol/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/terraria-qol/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/cjber/terraria-qol)](https://github.com/cjber/terraria-qol/releases)

![The default translucent cursor with the held Gold Broadsword icon in a forest camp](docs/screenshots/cursor.png)

The default Translucent cursor with the held Gold Broadsword icon beside it in a forest camp.

## Install

Requires tModLoader for Terraria 1.4.4 (built against tModLoader 2026.10.3.1).

From a release: download `terraria-qol.tmod` from [Releases](https://github.com/cjber/terraria-qol/releases), copy it into your tModLoader `Mods` folder and enable **Terraria Quality of Life** under Workshop > Manage Mods.

From source (needs the .NET 8 SDK):

1. Clone this repository.
2. If tModLoader is not at the default Linux Steam path, set `TML_DIR` to your tModLoader install.
3. Run `scripts/gate.sh` to build `dist/terraria-qol.tmod`.
4. Copy `dist/terraria-qol.tmod` into your tModLoader `Mods` folder, start tModLoader and enable it under Workshop > Manage Mods.

To build inside tModLoader instead, copy the `TerrariaQoL` folder into `ModSources` and use Workshop > Develop Mods.

## Quickstart

1. Enable **Terraria Quality of Life** and enter a world.
2. Open **Settings > Mod Configuration > Terraria Quality of Life > Settings** for the client options. The page is divided into Cursor, Tile grid, Particle effects, Fog and Resource pack search, each with its own switch.
3. The cursor starts Translucent with the held item icon on, the tile grid starts at 50%, dust, particles and gore are suppressed, fog is removed and the Resource Packs search is on.
4. For a server PvP lock, open **Settings > Mod Configuration > Terraria Quality of Life > PvP Lock** or use the `/pvp` command.

All settings apply straight away and are saved to your config file. The default keybinds are `]` to cycle cursor opacity, `[` to toggle the tile grid, `\` to hold the tile grid at 100%, `F7` to toggle particle suppression and `F8` to toggle fog removal. Rebind them under Controls > Mod Keybinds.

## Cursor and held item

The Cursor section sets how opaque the mouse cursor is: Opaque is the vanilla cursor, Translucent fades it to 60% (the default), Near-transparent leaves it at 25%, and Custom uses the Custom opacity slider from 5% to 100%. The cursor, its thick border and cursor override icons all use the chosen opacity. Opaque in menus and UI keeps the cursor fully visible while the inventory, map, chat or other menus are open, unless you turn it off.

Show held item draws the selected hotbar item icon next to the cursor in a world; Held item size sets it from 50% to 150% and Held item opacity from 20% to 100%. The icon hides in menus and while other UI is open. `]` cycles through the four opacity modes and prints the new value in chat. Turn Enable cursor options off to leave the cursor and held item icon completely vanilla.

## Tile grid

Turn the vanilla tile grid on in Settings > Interface > Tile Grid, then use the Tile grid section. Grid opacity sets how visible it is from 0% to 100% in steps of 5, with 50% as the default; 100% matches vanilla and 0% hides the grid while leaving the vanilla option on. Fade while moving controls how strongly the grid fades while you walk, from 100% (the vanilla fade) down to 0% (keep your chosen opacity while moving).

Hide during boss fights turns the grid off while a boss is alive and is off by default. `[` hides and restores the grid and tells you in chat; holding `\` shows it at 100% even while hidden. Both keys can be rebound. Turn Enable tile grid options off to leave the grid vanilla.

![The tile grid at the default 50% opacity while placing wood blocks in the camp](docs/screenshots/tile-grid.png)

The tile grid at the default 50% opacity while placing wood blocks in the camp.

## Particle effects

The Particle effects section suppresses Terraria dust, Particle Orchestrator effects such as weapon trails and gore chunks on your screen to cut clutter and lag. Suppress effects is the master switch and is on by default; Disable dust, Disable particle effects and Disable gore let you keep one kind while hiding the others. Only during boss fights limits suppression to fights with a live boss, and Also during events extends that to invasions, Blood Moon, Solar Eclipse, Frost Moon, Pumpkin Moon and Slime Rain. `F7` toggles suppression and shows a chat line.

The mod hooks the game's dust, gore and particle calls on the client while suppression is active, clears active effects and still runs the vanilla dust update so its counters reset. Turn Suppress effects off to restore vanilla effects immediately.

![With suppression off, a burst of dust, gore and sparkles renders around the camp](docs/screenshots/particles-visible.png)

With suppression off, a burst of dust, gore and sparks renders normally.

![With suppression on, the same burst leaves no dust, gore or particles](docs/screenshots/particles-suppressed.png)

With suppression on, the same burst leaves no dust, gore or particles.

## Fog

The Fog section removes the surface fog overlay: the rain mist and the graveyard fog. Remove fog is on by default with both sliders at 0%, so the overlay is gone as soon as the mod is enabled. Raise Rain mist opacity or Graveyard fog opacity from 0% to 100% to keep part of a layer, where 100% is the vanilla look. `F8` toggles fog removal from the world and prints a short chat line. The sliders still scale each layer when it is on, and turning Remove fog off restores vanilla fog including changes from other mods.

Only the fog overlay is affected. Clouds, rain particles, lighting, weather and the rest of the background keep working.

![Rain over the graveyard edge of the camp with rain mist and graveyard fog removed](docs/screenshots/fog.png)

Rain over the graveyard edge of the camp with both fog layers removed.

## Resource Packs search

The Resource pack search section adds a text field above the Available Packs and Enabled Packs lists on the Resource Packs screen (Workshop > Use Resource Packs). Click the field and type to filter both lists by pack name, author, description and file or folder name as you type. While a filter is active the titles show counts such as `Available Packs (1 of 4)`. Press Enter or Escape to finish typing, or click the X to clear the field; hover over the field for a reminder of the syntax.

Several words must all match, in any field. Use `name:`, `author:`, `desc:` or `file:` to search one field, put a phrase in quotes such as `"forest lighting"`, and start a word with `-` to exclude it. Accents are ignored by default so `cafe` finds `Café` and `strasse` finds `Straße`. Remember last search keeps your query while the game runs; Ignore accents, Search available packs and Search enabled packs control the matching. Enabling, disabling, reordering and going back still apply to every pack, including packs hidden by the filter. Turn Enable pack search off to remove the field and leave the screen as vanilla.

![The Resource Packs screen filtered by the word forest, with one pack in each list](docs/screenshots/resource-packs.png)

Typing `forest` filters both lists and shows the number of matches out of the total, with the clear button at the right of the field.

## PvP lock

The PvP Lock settings page is server-side. Set PvP Lock to Unlocked (the default), Always On or Always Off. Always On makes every player hostile and blocks turning PvP off; Always Off keeps nobody hostile and blocks turning PvP on. The server enforces the lock every tick and drops PvP toggle requests, so a modified client cannot keep its own value and other players do not see false PvP messages. Lock Messages is on by default and shows a chat notice when a player tries to toggle PvP while it is locked.

On a dedicated server or in multiplayer, the host or the server console can change the lock without restarting: `/pvp` or `/pvp status` shows the current lock, `/pvp on` locks PvP on, `/pvp off` locks it off, `/pvp unlocked` lets players choose, and `/pvp help` shows the usage. Only the host or server console may change it. Changing the lock applies to every player on the same tick. On a dedicated server you can also edit `tModLoader/ModConfigs/TerrariaQoL_PvpLockConfig.json` and restart.

![The chat notice that PvP is locked on while the inventory is open](docs/screenshots/pvp-lock.png)

The chat notice when the player tries to toggle PvP while the server holds it locked on.

## Compatibility

Built for tModLoader 2026.10.3.1 on Terraria 1.4.4. The mod uses `side = Both` because the PvP lock is a server option: in multiplayer install it on the server and on every client. The client options change only your own screen and do not change world data, drops, movement or gameplay; they work in single player and on a multiplayer server with the mod installed. The PvP lock works in single player and multiplayer and leaves teams untouched. The mod has no items, blocks or world data, so adding or removing it leaves worlds loadable.

The Resource Packs search hooks that screen in tModLoader; a future tModLoader update that rewrites the screen may need a mod update. Other mods that draw their own cursor or change dust, gore or fog may compose with these options in load order or bypass them.

## Development

```bash
dotnet run --project tests   # pure rules for all six features, no tModLoader needed
scripts/gate.sh              # format check, tests, mod build and package to dist/
scripts/smoke.sh             # headless server load and mod checks after the gate
scripts/capture.sh           # rebuild docs/screenshots on Xvfb from a fixed-seed world
scripts/build_icon.py        # rebuild the icon files from the pixel art source
```

The build needs a local tModLoader install. Set `TML_DIR` if it is not in the default Steam folder. `scripts/gate.sh` fails when tModLoader is missing instead of skipping the mod build. `scripts/smoke.sh` starts a headless server on a small world, runs the `TERRARIA_QOL_TEST=1` checks and checks the server log. `scripts/capture.sh` builds the test-only capture helper under `tests/capture/` (kept out of `dist/terraria-qol.tmod`), runs the client on its own Xvfb display with a repo-local profile and starts a temporary headless Steam client when none is running.

CI installs the pinned tModLoader from `scripts/tml-version.txt`, runs the gate and the server smoke, and uploads `dist/terraria-qol.tmod`. A signed `vX.Y.Z` tag on `main` matching `TerrariaQoL/build.txt` builds the mod and publishes a GitHub release with the `.tmod` and CHANGELOG notes. Publish to the Steam Workshop from tModLoader's Mod Sources menu.

Store copy lives in [docs/store.md](docs/store.md), and credits are in [THIRD_PARTY.md](THIRD_PARTY.md). See [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md) and [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md). Licensed under [MIT](LICENSE).
