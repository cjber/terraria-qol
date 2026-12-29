[![Source on GitHub](https://img.shields.io/badge/source-GitHub-181717?logo=github)](https://github.com/cjber/terraria-qol) [![Discord](https://img.shields.io/badge/help-Discord-5865F2?logo=discord&logoColor=white)](https://discord.gg/FpHugGxRJY)

Surveyor QoL adds map markers to Terraria: plant coloured flags in the world, carry a compass that points to the nearest one and see every flag on your map. It also brings together interface options for the cursor, tile grid, particles, fog, Resource Packs search and a server PvP lock.

![Red, blue, green and gold surveyor's flags on a grassy rise at dusk, with the compass arrow and distance beside the player.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/lead-flags.png)

## Surveyor's flags

Craft Surveyor's Flags at a Work Bench from 3 Wood and 1 Silk, three flags at a time. Place one on any solid ground to mark a spot: it is a tall pole with a pennant, and it stays put in the world and for everyone on the server. Right-click a planted flag to change its colour between red, blue, green and gold, and break it to pick it up again.

![Surveyor's flags in four colours stepping up a hillside at dusk.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/flag-colours.png)

Four flag colours, each with its own pennant shape so they can be told apart without colour.

## Surveyor's Compass

Craft the compass at an Anvil from 6 iron or lead bars (any tier of the same metal group) and 2 Lenses. Keep it anywhere in your inventory and an arrow appears beside your character, pointing at the nearest flag, with the distance in feet above it. It reads Here when you are standing at one. Use the compass to choose what it tracks: all flags, or only red, blue, green or gold.

![The compass arrow pointing at the nearest blue flag with its distance above it.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/compass.png)

The compass set to blue, pointing at the nearest blue flag and ignoring the other colours.

## Flags on the map

Every planted flag is drawn on the fullscreen map and the minimap in its own colour. Hover a flag icon on the fullscreen map to see its colour.

![Four flags marked on the fullscreen map over a hill, with the tooltip Red Surveyor's Flag over the red one.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/flag-map.png)

The fullscreen map with each flag marked in its colour.

## Cursor and held item

Set the cursor to Opaque, Translucent (60%, the default), Near-transparent (25%) or Custom from 5% to 100%. Opaque in menus and UI keeps the cursor fully visible while the inventory, map, chat or other menus are open. Show held item draws the selected hotbar item icon beside the cursor, with its own size from 50% to 150% and opacity from 20% to 100%; it hides in menus and while other UI is open. Press `]` to cycle cursor opacity modes and see the new value in chat. Turn Enable cursor options off to leave the cursor and held item icon vanilla.

![The cursor set to Near-transparent fades to 25%, so the scene shows through it, with the held Gold Broadsword icon beside it.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/cursor.png)

The cursor set to Near-transparent fades to 25%, so the scene shows through it, with the held Gold Broadsword icon beside it.

![The same view with the cursor set to Opaque: the vanilla cursor hides what is under it.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/cursor-opaque.png)

The same view with the cursor set to Opaque: the vanilla cursor hides what is under it.

## Tile grid

Set the tile grid from 0% to 300% in steps of 5, with 50% by default; 100% matches vanilla, values above 100% draw it brighter than vanilla and 0% hides the grid while leaving the vanilla Tile Grid setting on. Fade while moving sets how strongly the grid fades while walking from 100% (vanilla) to 0% (keep the chosen opacity while moving). Hide during boss fights turns the grid off while a boss is alive and is off by default. `[` hides and restores the grid with a chat line, and holding `\` shows it at 100% or your configured opacity if higher, even while hidden. Turn Enable tile grid options off to leave the grid vanilla.

![A brighter tile grid shows exactly where each block will go.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/lead-build.png)

A brighter tile grid shows exactly where each block will go.

![The tile grid at the default 50% around the tile the player is about to build on.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/tile-grid.png)

The tile grid at the default 50% around the tile the player is about to build on.

![The same tile with the grid at 100%, the vanilla strength.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/tile-grid-full.png)

The same tile with the grid at 100%, the vanilla strength.

## Particle effects

Suppress dust, Particle Orchestrator effects such as weapon trails and gore chunks on your own screen to cut clutter and lag. Suppress effects is the master switch and is off by default; Disable dust, Disable particle effects and Disable gore can each be turned off separately. Only during boss fights limits suppression to fights, and Also during events extends that to invasions, Blood Moon, Solar Eclipse, Frost Moon, Pumpkin Moon and Slime Rain. Press `,` to toggle suppression with a chat line, or turn Suppress effects off to restore vanilla effects.

Open Settings > Controls and scroll down to Surveyor QoL. If a shortcut is unbound or still uses F7 or F8, click Reset to Default on that row or assign a key of your choice.

![Killing zombies with particle suppression off fills the air with dust and gore.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/particles-visible.png)

Killing zombies with particle suppression off fills the air with dust and gore.

![The same kills with Suppress effects on leave a clean screen.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/particles-suppressed.png)

The same kills with Suppress effects on leave a clean screen.

## Fog

Remove the surface fog overlay: the rain mist and graveyard fog. Remove fog is on by default with both sliders at 0%, so the overlay is gone as soon as the mod is enabled. Rain mist opacity and Graveyard fog opacity scale each layer from 0% to 100%, where 100% is the vanilla look. Press `.` to toggle fog removal with a short chat line, or turn Remove fog off to restore vanilla fog. Clouds, rain particles, lighting, weather and the rest of the background keep working.

![A graveyard with Remove fog on, so the view stays clear.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/fog.png)

A graveyard with Remove fog on, so the view stays clear.

![The same graveyard with the vanilla fog, for comparison.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/fog-vanilla.png)

The same graveyard with the vanilla fog, for comparison.

## Resource Packs search

Adds a search field above the Available Packs and Enabled Packs lists on the Resource Packs screen. Filter both lists by pack name, author, description and file or folder name as you type; list titles show matched and total counts while a filter is active. Use `name:`, `author:`, `desc:` or `file:` for one field, quotes for a phrase and a leading `-` to exclude a word. Accents are ignored by default so `cafe` finds `Café`. Remember last search keeps your query while the game runs, and the settings choose which lists filter and whether accents match. Enabling, disabling, reordering and going back still apply to hidden packs. Turn Enable pack search off to remove the field.

![Typing forest filters both pack lists and shows the match counts.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/resource-packs.png)

Typing forest filters both pack lists and shows the match counts.

## PvP lock

The PvP Lock page is a server-side setting. Set PvP Lock to Unlocked (the default), Always On or Always Off. Always On makes every player hostile and blocks turning PvP off; Always Off keeps nobody hostile and blocks turning PvP on. The server enforces the lock every tick and drops PvP toggle requests, so a modified client cannot keep its own value and other players do not see false PvP messages. Lock Messages is on by default and explains why a toggle was undone.

Use `/pvp` or `/pvp status` to show the lock, `/pvp on`, `/pvp off` and `/pvp unlocked` to change it, and `/pvp help` for usage. Only the host or server console can change it, and a change applies to every player on the same tick. Teams are untouched and the mod stores no world data.

![With PvP locked on, a notice in chat tells the player the server keeps PvP on.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/pvp-lock.png)

With PvP locked on, a notice in chat tells the player the server keeps PvP on.

## Languages

The mod is available in English, French, German, Italian, Polish, Brazilian Portuguese, Russian, Simplified Chinese and Spanish. All languages except English are machine translated. Corrections are welcome.

## Compatibility

Requires tModLoader for Terraria 1.4.4. The mod uses `side = Both`: the flags are world content and the PvP lock is a server option, so in multiplayer install it on the server and on every client. The interface options change only your own screen. Flags are kept in the world file; removing the mod takes the flags and the compass with it. The compass, map icons and every other option can be switched off in the mod config.

## Support

Free, with nothing locked behind it. If it saves you time, you can [sponsor me on GitHub](https://github.com/sponsors/cjber), which takes no fees, or [buy me a coffee on Ko-fi](https://ko-fi.com/cjber). For help or bug reports, [join me on Discord](https://discord.gg/FpHugGxRJY) or [open an issue](https://github.com/cjber/terraria-qol/issues).

[![Join me on Discord](https://raw.githubusercontent.com/cjber/forever-core/main/docs/discord-button.png)](https://discord.gg/FpHugGxRJY) [![Sponsor me on GitHub](https://raw.githubusercontent.com/cjber/forever-core/main/docs/github-sponsors-button.png)](https://github.com/sponsors/cjber) [![Support me on Ko-fi](https://raw.githubusercontent.com/cjber/forever-core/main/docs/kofi-button.png)](https://ko-fi.com/cjber)

Made by Cillian Berragan · [cillian.dev](https://cillian.dev/) · [GitHub](https://github.com/cjber)
