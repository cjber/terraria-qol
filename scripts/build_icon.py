#!/usr/bin/env python3
"""Draw the Terraria Quality of Life icon as hand-placed pixel art and export loader and store sizes."""
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
BACKGROUND = (41, 57, 91, 255)
OUTLINE = (17, 23, 39, 255)
FILL = (247, 241, 222, 255)
SHADE = (196, 203, 216, 255)

# A classic mouse pointer in a 19 by 28 grid, placed by hand on a 40 by 40 canvas.
MASK = [
    "W..................",
    "WW.................",
    "WWW................",
    "WWWW...............",
    "WWWWW..............",
    "WWWWWW.............",
    "WWWWWWW............",
    "WWWWWWWW...........",
    "WWWWWWWWW..........",
    "WWWWWWWWWW.........",
    "WWWWWWWWWWW........",
    "WWWWWWWWWWWW.......",
    "WWWWWWWWWWWWW......",
    "WWWWWWWWWWWWWW.....",
    "WWWWWWWWWWWWWWW....",
    "WWWWWWWWWWWWWWWW...",
    "WWWWWWWWWWWWWWWWW..",
    "WWWWWWWWWWWWWWWWWW.",
    "WWWWWWWWWWWWWWWWWWW",
    "WWWWWWWWWWWWWWWWWWW",
    "WWWWWWWWW...WWWWWWW",
    "WWWWW..WWW....WWWWW",
    "WWWW....WWW....WWWW",
    "WWW......WWW....WWW",
    "WW........WWW....WW",
    "W..........WWW....W",
    "............WWW....",
    ".............WW....",
]

OFFSET_X = 10
OFFSET_Y = 6


def build_icon() -> Image.Image:
    width = 40
    height = 40
    mask = set()
    for row, line in enumerate(MASK):
        for col, value in enumerate(line):
            if value == "W":
                mask.add((OFFSET_X + col, OFFSET_Y + row))

    image = Image.new("RGBA", (width, height), BACKGROUND)
    pixels = image.load()

    for x, y in mask:
        shaded = (x + 1, y) not in mask or (x, y + 1) not in mask
        pixels[x, y] = SHADE if shaded else FILL

    for x, y in mask:
        for dx in (-1, 0, 1):
            for dy in (-1, 0, 1):
                nx = x + dx
                ny = y + dy
                if 0 <= nx < width and 0 <= ny < height and (nx, ny) not in mask:
                    pixels[nx, ny] = OUTLINE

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
