# Terraria Quality of Life

Terraria Quality of Life collects six interface and client options into one tModLoader mod: a fading cursor with a held item icon, tile grid opacity, particle effect suppression, fog removal, Resource Packs search and a server PvP lock. The client options share one config with a section per feature, and each can be turned off.

![A brighter tile grid shows exactly where each block will go.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/lead-build.png)

## Cursor and held item

Set the cursor to Opaque, Translucent (60%, the default), Near-transparent (25%) or Custom from 5% to 100%. Opaque in menus and UI keeps the cursor fully visible while the inventory, map, chat or other menus are open. Show held item draws the selected hotbar item icon beside the cursor, with its own size from 50% to 150% and opacity from 20% to 100%; it hides in menus and while other UI is open. Press `]` to cycle cursor opacity modes and see the new value in chat. Turn Enable cursor options off to leave the cursor and held item icon vanilla.

![The cursor set to Near-transparent fades to 25%, so the scene shows through it, with the held Gold Broadsword icon beside it.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/cursor.png)

![The same view with the cursor set to Opaque: the vanilla cursor hides what is under it.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/cursor-opaque.png)

## Tile grid

Set the tile grid from 0% to 300% in steps of 5, with 50% by default; 100% matches vanilla, values above 100% draw it brighter than vanilla and 0% hides the grid while leaving the vanilla Tile Grid setting on. Fade while moving sets how strongly the grid fades while walking from 100% (vanilla) to 0% (keep the chosen opacity while moving). Hide during boss fights turns the grid off while a boss is alive and is off by default. `[` hides and restores the grid with a chat line, and holding `\` shows it at 100% or your configured opacity if higher, even while hidden. Rebind both under Controls > Mod Keybinds, or turn Enable tile grid options off to leave the grid vanilla.

![The tile grid at the default 50% around the tile the player is about to build on.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/tile-grid.png)

![The same tile with the grid at 100%, the vanilla strength.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/tile-grid-full.png)

## Particle effects

Suppress dust, Particle Orchestrator effects such as weapon trails and gore chunks on your own screen to cut clutter and lag. Suppress effects is the master switch and is on by default; Disable dust, Disable particle effects and Disable gore can each be turned off separately. Only during boss fights limits suppression to fights, and Also during events extends that to invasions, Blood Moon, Solar Eclipse, Frost Moon, Pumpkin Moon and Slime Rain. Press `F7` to toggle suppression with a chat line, or turn Suppress effects off to restore vanilla effects.

![Killing zombies with particle suppression off fills the air with dust and gore.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/particles-visible.png)

![The same kills with Suppress effects on leave a clean screen.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/particles-suppressed.png)

## Fog

Remove the surface fog overlay: the rain mist and graveyard fog. Remove fog is on by default with both sliders at 0%, so the overlay is gone as soon as the mod is enabled. Rain mist opacity and Graveyard fog opacity scale each layer from 0% to 100%, where 100% is the vanilla look. Press `F8` to toggle fog removal with a short chat line, or turn Remove fog off to restore vanilla fog. Clouds, rain particles, lighting, weather and the rest of the background keep working.

![A graveyard with Remove fog on, so the view stays clear.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/fog.png)

![The same graveyard with the vanilla fog, for comparison.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/fog-vanilla.png)

## Resource Packs search

Adds a search field above the Available Packs and Enabled Packs lists on the Resource Packs screen. Filter both lists by pack name, author, description and file or folder name as you type; list titles show matched and total counts while a filter is active. Use `name:`, `author:`, `desc:` or `file:` for one field, quotes for a phrase and a leading `-` to exclude a word. Accents are ignored by default so `cafe` finds `Café`. Remember last search keeps your query while the game runs, and the settings choose which lists filter and whether accents match. Enabling, disabling, reordering and going back still apply to hidden packs. Turn Enable pack search off to remove the field.

![Typing forest filters both pack lists and shows the match counts.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/resource-packs.png)

## PvP lock

The PvP Lock page is a server-side setting. Set PvP Lock to Unlocked (the default), Always On or Always Off. Always On makes every player hostile and blocks turning PvP off; Always Off keeps nobody hostile and blocks turning PvP on. The server enforces the lock every tick and drops PvP toggle requests, so a modified client cannot keep its own value and other players do not see false PvP messages. Lock Messages is on by default and explains why a toggle was undone.

Use `/pvp` or `/pvp status` to show the lock, `/pvp on`, `/pvp off` and `/pvp unlocked` to change it, and `/pvp help` for usage. Only the host or server console can change it, and a change applies to every player on the same tick. Teams are untouched and the mod stores no world data.

![With PvP locked on, a notice in chat tells the player the server keeps PvP on.](https://raw.githubusercontent.com/cjber/terraria-qol/main/docs/screenshots/pvp-lock.png)

## Compatibility

Requires tModLoader for Terraria 1.4.4. The mod uses `side = Both` because the PvP lock is a server option: in multiplayer install it on the server and on every client. The client options change only your own screen and leave world data, drops, movement and gameplay untouched.

Source, issues and changelog: https://github.com/cjber/terraria-qol
