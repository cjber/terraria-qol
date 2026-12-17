#!/usr/bin/env python3
"""Draw the Terraria Quality of Life icon as hand-placed pixel art and export loader and store sizes."""
import math
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
BACKGROUND = (41, 57, 91, 255)
OUTLINE = (24, 20, 30, 255)
CURSOR_OUTLINE = (170, 170, 170, 255)
CURSOR_LIGHT = (220, 220, 220, 255)
CURSOR_WHITE = (255, 255, 255, 255)
BRASS = (176, 132, 62, 255)
BRASS_LIGHT = (232, 190, 96, 255)
BRASS_SHADE = (116, 82, 44, 255)

# Terraria's own 7 by 7 block cursor (drawn at its native 2 by 2 pixel blocks).
CURSOR_MASK = [
    "G......",
    ".GG....",
    ".GLGGG.",
    "..GWLGG",
    "..GLG..",
    "..GG...",
    "...G...",
]

CANVAS = 40
COG_CENTER = (16.0, 16.0)
CURSOR_ORIGIN = (24, 23)


def build_icon() -> Image.Image:
    image = Image.new("RGBA", (CANVAS, CANVAS), BACKGROUND)
    pixels = image.load()

    cog_mask = set()
    hole_mask = set()
    for y in range(CANVAS):
        for x in range(CANVAS):
            dx = x + 0.5 - COG_CENTER[0]
            dy = y + 0.5 - COG_CENTER[1]
            radius = math.hypot(dx, dy)
            if radius <= 3.6:
                hole_mask.add((x, y))
                continue
            if radius <= 9.8:
                cog_mask.add((x, y))
                continue
            if radius <= 14.2:
                angle = math.atan2(dy, dx)
                sector = math.remainder(angle, math.pi / 4.0)
                if abs(sector) <= 0.27:
                    cog_mask.add((x, y))

    for x, y in cog_mask:
        dx = x + 0.5 - COG_CENTER[0]
        dy = y + 0.5 - COG_CENTER[1]
        radius = math.hypot(dx, dy)
        if radius >= 8.0 and dx + dy < -6.5:
            pixels[x, y] = BRASS_LIGHT
        elif radius >= 8.0 and dx + dy > 8.5:
            pixels[x, y] = BRASS_SHADE
        else:
            pixels[x, y] = BRASS

    for x, y in cog_mask:
        for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nx, ny = x + dx, y + dy
            if 0 <= nx < CANVAS and 0 <= ny < CANVAS and (nx, ny) not in cog_mask and (nx, ny) not in hole_mask:
                pixels[nx, ny] = OUTLINE

    for x, y in hole_mask:
        pixels[x, y] = BACKGROUND
        for dx, dy in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            nx, ny = x + dx, y + dy
            if (nx, ny) in cog_mask:
                pixels[nx, ny] = OUTLINE

    cursor_colors = {
        "G": CURSOR_OUTLINE,
        "L": CURSOR_LIGHT,
        "W": CURSOR_WHITE,
    }
    for row, line in enumerate(CURSOR_MASK):
        for col, value in enumerate(line):
            color = cursor_colors.get(value)
            if color is None:
                continue
            for dx in (0, 1):
                for dy in (0, 1):
                    x = CURSOR_ORIGIN[0] + col * 2 + dx
                    y = CURSOR_ORIGIN[1] + row * 2 + dy
                    if 0 <= x < CANVAS and 0 <= y < CANVAS:
                        pixels[x, y] = color

    return image


def main() -> None:
    icon = build_icon()
    mod_dir = ROOT / "TerrariaQoL"
    icon.resize((80, 80), Image.NEAREST).save(mod_dir / "icon.png")
    icon.resize((30, 30), Image.NEAREST).save(mod_dir / "icon_small.png")
    icon.resize((400, 400), Image.NEAREST).save(ROOT / "media" / "icon-400.png")
    print("built icon.png (80), icon_small.png (30) and media/icon-400.png (400)")


if __name__ == "__main__":
    main()
