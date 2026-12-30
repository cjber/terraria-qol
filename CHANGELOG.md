# Changelog

All notable changes to this project are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

## [Unreleased]

## [1.4.0] - 2026-12-30

### Added

- Machine translations for French, German, Italian, Polish, Brazilian Portuguese, Russian, Simplified Chinese and Spanish.
- In Brazilian Portuguese, the PvP lock appears as JvJ in settings and chat. The command is `/pvp`.

### Fixed

- Surveyor's Flags now rest on the ground instead of floating above it.

## [1.3.0] - 2026-12-23

### Changed

- Particle effect suppression is off by default in new configs. tModLoader only saves settings that differ from their default, so a config that never changed this now has suppression off too: turn Suppress effects on, or press `,`, to hide dust, particle effects and gore.

## [1.2.0] - 2026-12-21

### Changed

- Renamed the mod to Surveyor QoL in the mod list, config pages and store text. The internal mod name, files and config names are unchanged, so existing worlds and configs keep working.
- Changed the default particle suppression keybind to `,` and the fog removal keybind to `.`, replacing `F7` and `F8`. Profiles already saved keep their shortcuts, so assign them in Settings > Controls if needed.

## [1.1.0] - 2026-12-18

### Changed

- Redrew the mod icon as the surveyor's flag.
- Grid opacity now goes up to 300%, so the tile grid can be drawn brighter than vanilla over sky and light walls. Fade while moving stays at 0% to 100%, and holding `\` shows the grid at least at 100%.

### Fixed

- Flags on the fullscreen map now paint in their own colour behind the icon, instead of every flag showing a red block.
- The compass distance now sits just above its arrow at every zoom and interface scale, instead of floating away from it.
- The map tooltip over a flag reads as the flag's name, such as Red Surveyor's Flag.
- The faded cursor and held item icon now turn see-through instead of getting brighter.

### Added

- Surveyor's Flags: a placeable pole and pennant in red, blue, green or gold, crafted at a Work Bench from 3 Wood and 1 Silk. Right-click a planted flag to change its colour. Flags are saved in the world and shared in multiplayer.
- Surveyor's Compass: crafted at an Anvil from 6 iron or lead bars and 2 Lenses. Carried in the inventory, it draws an arrow and a distance in feet to the nearest flag; using it picks which colour to track.
- Flag icons on the fullscreen map and minimap in each flag's colour, with the colour named on hover.
- A Surveyor section in the config with a switch for the compass and map icons.
- Bundled the cursor, tile grid, particle effects, fog, Resource Packs search and PvP lock features into one mod with a client config section per feature and a server-side PvP lock config.

## [1.0.0] - 2026-12-17

### Added

- Cursor section: Opaque, Translucent, Near-transparent and Custom opacity from 5% to 100%, Opaque in menus and UI, a held item icon with size and opacity settings, and a cycle opacity keybind on `]`.
- Tile grid section: Grid opacity from 0% to 100%, Fade while moving, Hide during boss fights, `[` to toggle the grid and `\` to hold it at 100%.
- Particle effects section: master suppression switch, separate dust, particle effect and gore switches, Only during boss fights, Also during events, and an `F7` toggle.
- Fog section: rain mist and graveyard fog opacity sliders, Remove fog toggle and an `F8` toggle.
- Resource pack search section: a search field on the Resource Packs screen with field filters, quoted phrases, exclusions, accent folding, live counts, a clear button and hover help, plus settings for remembering the query and choosing which lists filter.
- PvP Lock section: server-side Unlocked, Always On and Always Off modes, Lock Messages, and `/pvp` commands for the host and server console.
- One switch per client feature to turn it off.
