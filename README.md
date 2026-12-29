<p align="center"><img src="media/icon-400.png" width="96" height="96" alt="Surveyor QoL icon"></p>
<h1 align="center">Surveyor QoL</h1>

Surveyor QoL is a tModLoader mod for Terraria 1.4.4 that adds map markers: surveyor's flags you plant in the world, a compass that points to the nearest one and flag icons on the map. It also collects interface and client options into one mod: a fading cursor with a held item icon, tile grid opacity, particle effect suppression, fog removal, Resource Packs search and a server PvP lock. The client options live in one config with a section per feature, and each can be switched off.

[![CI](https://github.com/cjber/terraria-qol/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/terraria-qol/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/cjber/terraria-qol)](https://github.com/cjber/terraria-qol/releases)

![Red, blue, green and gold surveyor's flags on a grassy rise at dusk, with the compass arrow and distance beside the player.](docs/screenshots/lead-flags.png)

Red, blue, green and gold surveyor's flags on a grassy rise at dusk, with the compass arrow and distance beside the player.

## Install

Requires tModLoader for Terraria 1.4.4 (built against tModLoader 2026.10.3.1).

From a release: download `terraria-qol.tmod` from [Releases](https://github.com/cjber/terraria-qol/releases), copy it into your tModLoader `Mods` folder and enable **Surveyor QoL** under Workshop > Manage Mods.

From source (needs the .NET 8 SDK):

1. Clone this repository.
2. If tModLoader is not at the default Linux Steam path, set `TML_DIR` to your tModLoader install.
3. Run `scripts/gate.sh` to build `dist/terraria-qol.tmod`.
4. Copy `dist/terraria-qol.tmod` into your tModLoader `Mods` folder, start tModLoader and enable it under Workshop > Manage Mods.

To build inside tModLoader instead, copy the `TerrariaQoL` folder into `ModSources` and use Workshop > Develop Mods.

## Quickstart

1. Enable **Surveyor QoL** and enter a world.
2. Open **Settings > Mod Configuration > Surveyor QoL > Settings** for the client options. The page is divided into Surveyor, Cursor, Tile grid, Particle effects, Fog and Resource pack search, each with its own switch.
3. The Surveyor's flags, compass and map icons are on. The cursor starts Translucent with the held item icon on, the tile grid starts at 50%, particle suppression is off, fog is removed and the Resource Packs search is on.
4. For a server PvP lock, open **Settings > Mod Configuration > Surveyor QoL > PvP Lock** or use the `/pvp` command.

All settings apply straight away and are saved to your config file. The default keybinds are `]` to cycle cursor opacity, `[` to toggle the tile grid, `\` to hold the tile grid at least 100%, `,` to toggle particle suppression and `.` to toggle fog removal. Open Settings > Controls and scroll down to Surveyor QoL. If a shortcut is unbound or still uses F7 or F8, click Reset to Default on that row or assign a key of your choice.

## Surveyor's flags

Craft Surveyor's Flags at a Work Bench from 3 Wood and 1 Silk, three flags at a time. Place one on any solid ground to mark a spot: it is a tall pole with a pennant, and it stays put in the world and for everyone on the server. Right-click a planted flag to change its colour between red, blue, green and gold, and break it to pick it up again.

![Surveyor's flags in four colours stepping up a hillside at dusk.](docs/screenshots/flag-colours.png)

Surveyor's flags in four colours stepping up a hillside at dusk.

Four flag colours, each with its own pennant shape so they can be told apart without colour.

## Surveyor's Compass

Craft the compass at an Anvil from 6 iron or lead bars (any tier of the same metal group) and 2 Lenses. Keep it anywhere in your inventory and an arrow appears beside your character, pointing at the nearest flag, with the distance in feet above it. It reads Here when you are standing at one. Use the compass to choose what it tracks: all flags, or only red, blue, green or gold.

![The compass arrow pointing at the nearest blue flag with its distance above it.](docs/screenshots/compass.png)

The compass arrow pointing at the nearest blue flag with its distance above it.

The compass set to blue, pointing at the nearest blue flag and ignoring the other colours.

## Flags on the map

Every planted flag is drawn on the fullscreen map and the minimap in its own colour. Hover a flag icon on the fullscreen map to see its colour.

![Four flags marked on the fullscreen map over a hill, with the tooltip Red Surveyor's Flag over the red one.](docs/screenshots/flag-map.png)

Four flags marked on the fullscreen map over a hill, with the tooltip Red Surveyor's Flag over the red one.

The fullscreen map with each flag marked in its colour.

## Cursor and held item

The Cursor section sets how opaque the mouse cursor is: Opaque is the vanilla cursor, Translucent fades it to 60% (the default), Near-transparent leaves it at 25%, and Custom uses the Custom opacity slider from 5% to 100%. The cursor, its thick border and cursor override icons all use the chosen opacity. Opaque in menus and UI keeps the cursor fully visible while the inventory, map, chat or other menus are open, unless you turn it off.

Show held item draws the selected hotbar item icon next to the cursor in a world; Held item size sets it from 50% to 150% and Held item opacity from 20% to 100%. The icon hides in menus and while other UI is open. `]` cycles through the four opacity modes and prints the new value in chat. Turn Enable cursor options off to leave the cursor and held item icon completely vanilla.

![The cursor set to Near-transparent fades to 25%, so the scene shows through it, with the held Gold Broadsword icon beside it.](docs/screenshots/cursor.png)

The cursor set to Near-transparent fades to 25%, so the scene shows through it, with the held Gold Broadsword icon beside it.

![The same view with the cursor set to Opaque: the vanilla cursor hides what is under it.](docs/screenshots/cursor-opaque.png)

The same view with the cursor set to Opaque: the vanilla cursor hides what is under it.

## Tile grid

Turn the vanilla tile grid on in Settings > Interface > Tile Grid, then use the Tile grid section. Grid opacity sets how visible it is from 0% to 300% in steps of 5, with 50% as the default; 100% matches vanilla, values above 100% draw it brighter than vanilla and 0% hides the grid while leaving the vanilla option on. Fade while moving controls how strongly the grid fades while you walk, from 100% (the vanilla fade) down to 0% (keep your chosen opacity while moving).

Hide during boss fights turns the grid off while a boss is alive and is off by default. `[` hides and restores the grid and tells you in chat; holding `\` shows it at 100% or your configured opacity if higher, even while hidden. Both keys can be rebound. Turn Enable tile grid options off to leave the grid vanilla.

![A brighter tile grid shows exactly where each block will go.](docs/screenshots/lead-build.png)

A brighter tile grid shows exactly where each block will go.

![The tile grid at the default 50% around the tile the player is about to build on.](docs/screenshots/tile-grid.png)

The tile grid at the default 50% around the tile the player is about to build on.

![The same tile with the grid at 100%, the vanilla strength.](docs/screenshots/tile-grid-full.png)

The same tile with the grid at 100%, the vanilla strength.

## Particle effects

The Particle effects section suppresses Terraria dust, Particle Orchestrator effects such as weapon trails and gore chunks on your screen to cut clutter and lag. Suppress effects is the master switch and is off by default; Disable dust, Disable particle effects and Disable gore let you keep one kind while hiding the others. Only during boss fights limits suppression to fights with a live boss, and Also during events extends that to invasions, Blood Moon, Solar Eclipse, Frost Moon, Pumpkin Moon and Slime Rain. `,` toggles suppression and shows a chat line.

The mod hooks the game's dust, gore and particle calls on the client while suppression is active, clears active effects and still runs the vanilla dust update so its counters reset. Turn Suppress effects off to restore vanilla effects immediately.

![Killing zombies with particle suppression off fills the air with dust and gore.](docs/screenshots/particles-visible.png)

Killing zombies with particle suppression off fills the air with dust and gore.

![The same kills with Suppress effects on leave a clean screen.](docs/screenshots/particles-suppressed.png)

The same kills with Suppress effects on leave a clean screen.

## Fog

The Fog section removes the surface fog overlay: the rain mist and the graveyard fog. Remove fog is on by default with both sliders at 0%, so the overlay is gone as soon as the mod is enabled. Raise Rain mist opacity or Graveyard fog opacity from 0% to 100% to keep part of a layer, where 100% is the vanilla look. `.` toggles fog removal from the world and prints a short chat line. The sliders still scale each layer when it is on, and turning Remove fog off restores vanilla fog including changes from other mods.

Only the fog overlay is affected. Clouds, rain particles, lighting, weather and the rest of the background keep working.

![A graveyard with Remove fog on, so the view stays clear.](docs/screenshots/fog.png)

A graveyard with Remove fog on, so the view stays clear.

![The same graveyard with the vanilla fog, for comparison.](docs/screenshots/fog-vanilla.png)

The same graveyard with the vanilla fog, for comparison.

## Resource Packs search

The Resource pack search section adds a text field above the Available Packs and Enabled Packs lists on the Resource Packs screen (Workshop > Use Resource Packs). Click the field and type to filter both lists by pack name, author, description and file or folder name as you type. While a filter is active the titles show counts such as `Available Packs (1 of 4)`. Press Enter or Escape to finish typing, or click the X to clear the field; hover over the field for a reminder of the syntax.

Several words must all match, in any field. Use `name:`, `author:`, `desc:` or `file:` to search one field, put a phrase in quotes such as `"forest lighting"`, and start a word with `-` to exclude it. Accents are ignored by default so `cafe` finds `Café` and `strasse` finds `Straße`. Remember last search keeps your query while the game runs; Ignore accents, Search available packs and Search enabled packs control the matching. Enabling, disabling, reordering and going back still apply to every pack, including packs hidden by the filter. Turn Enable pack search off to remove the field and leave the screen as vanilla.

![Typing forest filters both pack lists and shows the match counts.](docs/screenshots/resource-packs.png)

Typing forest filters both pack lists and shows the match counts.

## PvP lock

The PvP Lock settings page is server-side. Set PvP Lock to Unlocked (the default), Always On or Always Off. Always On makes every player hostile and blocks turning PvP off; Always Off keeps nobody hostile and blocks turning PvP on. The server enforces the lock every tick and drops PvP toggle requests, so a modified client cannot keep its own value and other players do not see false PvP messages. Lock Messages is on by default and shows a chat notice when a player tries to toggle PvP while it is locked.

On a dedicated server or in multiplayer, the host or the server console can change the lock without restarting: `/pvp` or `/pvp status` shows the current lock, `/pvp on` locks PvP on, `/pvp off` locks it off, `/pvp unlocked` lets players choose, and `/pvp help` shows the usage. In the dedicated server console, type the same commands without the slash, such as `pvp on`. Only the host or server console may change it. Changing the lock applies to every player on the same tick. On a dedicated server you can also edit `tModLoader/ModConfigs/TerrariaQoL_PvpLockConfig.json` and restart.

![With PvP locked on, a notice in chat tells the player the server keeps PvP on.](docs/screenshots/pvp-lock.png)

With PvP locked on, a notice in chat tells the player the server keeps PvP on.

## Languages

The mod is available in English, French, German, Italian, Polish, Brazilian Portuguese, Russian, Simplified Chinese and Spanish. All languages except English are machine translated. Corrections are welcome.

## Compatibility

Built for tModLoader 2026.10.3.1 on Terraria 1.4.4. The mod uses `side = Both` because the PvP lock is a server option: in multiplayer install it on the server and on every client. The client options change only your own screen and do not change world data, drops, movement or gameplay; they work in single player and on a multiplayer server with the mod installed. The PvP lock works in single player and multiplayer and leaves teams untouched. The mod adds two items and one block: flags stay in the world file, so a world that held flags keeps them only while the mod is installed.

The Resource Packs search hooks that screen in tModLoader; a future tModLoader update that rewrites the screen may need a mod update. Other mods that draw their own cursor or change dust, gore or fog may compose with these options in load order or bypass them.

## Development

```bash
dotnet run --project tests   # pure rules for every feature, no tModLoader needed
scripts/gate.sh              # format check, tests, mod build and package to dist/
scripts/smoke.sh             # headless server load and mod checks after the gate
scripts/capture.sh           # rebuild docs/screenshots on Xvfb from a fixed-seed world
scripts/make_sprites.py      # redraw the flag, compass and map sprites
scripts/build_icon.py        # rebuild the icon from the flag sprite
```

The build needs a local tModLoader install. Set `TML_DIR` if it is not in the default Steam folder. `scripts/gate.sh` fails when tModLoader is missing instead of skipping the mod build. `scripts/smoke.sh` starts a headless server on a small world, runs the `TERRARIA_QOL_TEST=1` checks and checks the server log. `scripts/capture.sh` builds the test-only capture helper under `tests/capture/` (kept out of `dist/terraria-qol.tmod`), runs the client on its own Xvfb display with a repo-local profile and starts a temporary headless Steam client when none is running.

CI installs the pinned tModLoader from `scripts/tml-version.txt`, runs the gate and the server smoke, and uploads `dist/terraria-qol.tmod`. A signed `vX.Y.Z` tag on `main` matching `TerrariaQoL/build.txt` builds the mod and publishes a GitHub release with the `.tmod` and CHANGELOG notes. Publish to the Steam Workshop from tModLoader's Mod Sources menu.

Store copy lives in [docs/store.md](docs/store.md), and credits are in [THIRD_PARTY.md](THIRD_PARTY.md). See [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md) and [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md). Licensed under [MIT](LICENSE).

## Support

Free, with nothing locked behind it. If it saves you time, you can [sponsor me on GitHub](https://github.com/sponsors/cjber), which takes no fees, or [buy me a coffee on Ko-fi](https://ko-fi.com/cjber). For help or bug reports, [join me on Discord](https://discord.gg/FpHugGxRJY) or [open an issue](https://github.com/cjber/terraria-qol/issues).

[![Join me on Discord](https://raw.githubusercontent.com/cjber/forever-core/main/docs/discord-button.png)](https://discord.gg/FpHugGxRJY) [![Sponsor me on GitHub](https://raw.githubusercontent.com/cjber/forever-core/main/docs/github-sponsors-button.png)](https://github.com/sponsors/cjber) [![Support me on Ko-fi](https://raw.githubusercontent.com/cjber/forever-core/main/docs/kofi-button.png)](https://ko-fi.com/cjber)

Made by Cillian Berragan · [cillian.dev](https://cillian.dev/) · [GitHub](https://github.com/cjber)
