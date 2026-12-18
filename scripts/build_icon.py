#!/usr/bin/env python3
"""Draw the Terraria Quality of Life icon as hand-placed pixel art and export loader and store sizes."""
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
BACKGROUND = (41, 57, 91, 255)
COLORS = {
    "O": (24, 20, 30, 255),
    "W": (255, 255, 255, 255),
    "L": (178, 190, 214, 255),
}

# Terraria's mouse cursor, the one control the mod fades. Each map is a real sprite grid that is scaled by a whole number.
LARGE = (
    20,
    (4, 1),
    [
        "O..........",
        "OO.........",
        "OWO........",
        "OWWO.......",
        "OWWWO......",
        "OWWWWO.....",
        "OWWWWWO....",
        "OWWWWWWO...",
        "OWWWWWWWO..",
        "OWWWWWWWWO.",
        "OWWWWWOOOOO",
        "OWWOWWO....",
        "OWO.OWWO...",
        "OO..OWWO...",
        "O....OWWO..",
        ".....OWWO..",
        "......OO...",
    ],
)
SMALL = (
    15,
    (3, 1),
    [
        "O.......",
        "OO......",
        "OWO.....",
        "OWWO....",
        "OWWWO...",
        "OWWWWO..",
        "OWWWWWO.",
        "OWWWOOOO",
        "OWOWWO..",
        "OO.OWWO.",
        "O..OWWO.",
        "....OO..",
    ],
)


def build(grid: int, origin: tuple[int, int], rows: list[str]) -> Image.Image:
    image = Image.new("RGBA", (grid, grid), BACKGROUND)
    pixels = image.load()
    for y, row in enumerate(rows):
        for x, value in enumerate(row):
            if value == ".":
                continue
            # The last fill pixel before the right edge is shaded to give the arrow a little depth.
            shaded = value == "W" and x + 1 < len(row) and row[x + 1] == "O"
            pixels[origin[0] + x, origin[1] + y] = COLORS["L" if shaded else value]
    return image


def main() -> None:
    mod_dir = ROOT / "TerrariaQoL"
    large = build(LARGE[0], LARGE[1], LARGE[2])
    large.resize((80, 80), Image.NEAREST).save(mod_dir / "icon.png")
    large.resize((400, 400), Image.NEAREST).save(ROOT / "media" / "icon-400.png")
    build(SMALL[0], SMALL[1], SMALL[2]).resize((30, 30), Image.NEAREST).save(mod_dir / "icon_small.png")
    print("built icon.png (80), icon_small.png (30) and media/icon-400.png (400)")


if __name__ == "__main__":
    main()
