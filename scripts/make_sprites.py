#!/usr/bin/env python3
"""Hand-placed pixel art for the Surveyor's Flag and Surveyor's Compass, at Terraria's native resolution.

Every sprite is a character grid: edit a grid and rerun. Writes the tile sheet, both item sprites, the four
map icons and the compass arrow under TerrariaQoL/.
"""
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
MOD = ROOT / "TerrariaQoL"

PALETTE = {
    "O": (36, 24, 20), "p": (206, 150, 80), "P": (150, 98, 48), "q": (96, 60, 34),
    "G": (240, 196, 64), "g": (168, 124, 30),
    "S": (132, 134, 142), "s": (176, 178, 190), "t": (84, 86, 98),
    "F": (236, 228, 198), "f": (204, 194, 160), "C": (60, 40, 30), "N": (70, 96, 140),
    "e": (214, 104, 28), "W": (248, 244, 224),
    # Pennant colours: A main, a light, b dark.
    "rA": (200, 48, 48), "ra": (238, 104, 88), "rb": (136, 28, 40),
    "bA": (52, 96, 208), "ba": (104, 156, 244), "bb": (28, 56, 140),
    "nA": (48, 160, 72), "na": (104, 214, 120), "nb": (24, 100, 48),
    "yA": (232, 176, 32), "ya": (252, 232, 96), "yb": (160, 108, 16),
}


def sprite(rows, colour=None):
    width = max(len(row) for row in rows)
    image = Image.new("RGBA", (width, len(rows)), (0, 0, 0, 0))
    px = image.load()
    for y, row in enumerate(rows):
        for x, ch in enumerate(row):
            if ch == ".":
                continue
            key = ch
            if colour and ch in "Aab":
                key = colour + ch
            px[x, y] = PALETTE[key] + (255,)
    return image


# Pole and cairn shared by the four flags, 16 x 48. The pennant is hung from the pole at x 6, y 2.
POLE = (
    ["...OO..........."]
    + ["..OGGO.........."]
    + ["..OgGO.........."]
    + ["..OpPO.........."] * 17
    + ["..OqqO.........."]
    + ["..OpPO.........."] * 15
    + ["..OqqO.........."]
    + [
        "..OpPO..........",
        "..OpPO.........."]
    + [
        ".OOOpPOOO.......",
        "OSssSPSssSO.OO..",
        "OSSsSSSSSSOOSsO.",
        "OtSSSsSSStOSSSO.",
        "OttSSSSSStOtSSO.",
        ".OOtttttOOOOOOO.",
    ]
)

# One distinct pennant per colour, hung from x 6 and y 2.
PENNANTS = {
    "r": [  # triangle
        "OOO.......",
        "OaaOO.....",
        "OaaAAOO...",
        "OaAAAAAOO.",
        "OAAAAAAAAO",
        "ObAAAAAOO.",
        "ObbAAOO...",
        "ObbOO.....",
        "OOO.......",
    ],
    "b": [  # swallowtail
        "OOOOOOOOOO",
        "OaaaaaaaaO",
        "OaAAAAAAOO",
        "OAAAAAAOO.",
        "OAAAAOO...",
        "OAAAAAAOO.",
        "ObAAAAAAOO",
        "ObbbbbbbbO",
        "OOOOOOOOOO",
    ],
    "n": [  # square with a diamond
        "OOOOOOOOO.",
        "OaaaaaaaO.",
        "OaAAAAAAO.",
        "OAAAWAAAO.",
        "OAAWWWAAO.",
        "OAAAWAAAO.",
        "ObAAAAAbO.",
        "ObbbbbbbO.",
        "OOOOOOOOO.",
    ],
    "y": [  # banner with a tail and an ember mark
        "OOOOOOO...",
        "OaaaaaO...",
        "OaAAAAO...",
        "OaAeAAO...",
        "OAAeAAO...",
        "OAeeeAO...",
        "OAAeAAO...",
        "OAAAAbO...",
        "ObAAbbO...",
        "OObAbOO...",
        ".OObOO....",
        "..OOO.....",
    ],
}


def flag_cell(colour):
    cell = sprite(POLE)
    cell.alpha_composite(sprite(PENNANTS[colour], colour), (6, 2))
    return cell


def tile_sheet():
    # Four 16 px wide columns 2 px apart; three 16 px rows 2 px apart.
    sheet = Image.new("RGBA", (16 * 4 + 2 * 3, 16 * 3 + 2 * 2), (0, 0, 0, 0))
    for index, colour in enumerate("rbny"):
        cell = flag_cell(colour)
        for row in range(3):
            sheet.alpha_composite(cell.crop((0, row * 16, 16, row * 16 + 16)), (index * 18, row * 18))
    return sheet


# Inventory sprite: a flag in the red of its default placement, with its own rippled pennant.
ITEM_FLAG = [
    "...OO...........",
    "..OGGO..........",
    "..OpPOOOO.......",
    "..OpPOaaaOO.....",
    "..OpPOAAaaaOO...",
    "..OpPOAAAAAAAOO.",
    "..OpPObAAAAAAAAO",
    "..OpPOObAAAAAOO.",
    "..OpPO.ObbAAOO..",
    "..OpPO...OOOO...",
    "..OqqO..........",
    "..OpPO..........",
    "..OpPO..........",
    "..OpPO..........",
    "..OpPO..........",
    "..OpPO..........",
    "..OpPO..........",
    "..OqqO..........",
    "..OpPO..........",
    "..OpPO..........",
    ".OOpPOO.........",
    "OSssPSsO........",
    "OSSsSSSSO.......",
    "OtSSsSStO.......",
    ".OOtttOO........",
]

# Map icons: a pennant of each colour's shape on a short pole, 11 x 12.
MAP_ICONS = {
    "Red": ("r", [
        ".OO........",
        ".OAOO......",
        ".OAAAOO....",
        ".OAAAAAO...",
        ".OAAAOO....",
        ".OAOO......",
        ".OPO.......",
        ".OPO.......",
        ".OPO.......",
        ".OPO.......",
        "OOPOO......",
        "OOOOO......",
    ]),
    "Blue": ("b", [
        ".OOOOOOO...",
        ".OAAAAAOO..",
        ".OAAAAOO...",
        ".OAAOO.....",
        ".OAAAAOO...",
        ".OAAAAAOO..",
        ".OOOOOOO...",
        ".OPO.......",
        ".OPO.......",
        ".OPO.......",
        "OOPOO......",
        "OOOOO......",
    ]),
    "Green": ("n", [
        ".OOOOOOO...",
        ".OAAAAAO...",
        ".OAAWAAO...",
        ".OAWWWAO...",
        ".OAAWAAO...",
        ".OAAAAAO...",
        ".OOOOOOO...",
        ".OPO.......",
        ".OPO.......",
        ".OPO.......",
        "OOPOO......",
        "OOOOO......",
    ]),
    "Gold": ("y", [
        ".OOOOOO....",
        ".OAAAAO....",
        ".OAeAAO....",
        ".OAeeAO....",
        ".OAAAAO....",
        ".OAAAbO....",
        ".OObbOO....",
        ".OPOOO.....",
        ".OPO.......",
        ".OPO.......",
        "OOPOO......",
        "OOOOO......",
    ]),
}

ARROW = [
    ".......O.......",
    "......OGO......",
    ".....OGGgO.....",
    "....OGGGggO....",
    "...OGGGGgggO...",
    "..OGGGGGggggO..",
    ".OOOOOGGggOOOO.",
    ".....OGGggO....",
    ".....OGGggO....",
    ".....OGGggO....",
    ".....OOOOOO....",
]


def compass():
    size = 22
    image = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    px = image.load()
    centre = (size - 1) / 2
    for y in range(size):
        for x in range(size):
            d = ((x - centre) ** 2 + (y - centre) ** 2) ** 0.5
            if d <= 10.9:
                key = "O" if d > 10.0 else "G" if d > 8.6 else "g" if d > 7.8 else "F" if d <= 7.0 else "f"
                px[x, y] = PALETTE[key] + (255,)
    # The brass case carries a highlight on its upper left and a shadow on its lower right.
    for x, y in [(4, 5), (5, 4), (6, 3), (3, 7), (3, 8), (7, 3), (8, 3)]:
        px[x, y] = PALETTE["W"] + (255,)
    for x, y in [(17, 16), (16, 17), (15, 18), (18, 14), (18, 13)]:
        px[x, y] = PALETTE["g"] + (255,)
    # North and south ticks on the dial, then the needle (red north, steel blue south) and its pin.
    for x, y in [(10, 3), (11, 3), (10, 18), (11, 18), (3, 10), (3, 11), (18, 10), (18, 11)]:
        px[x, y] = PALETTE["C"] + (255,)
    needle_north = [(10, 9), (11, 9), (10, 8), (11, 8), (10, 7), (11, 7), (10, 6), (11, 6), (10, 5), (11, 5), (10, 4), (10, 10), (11, 10)]
    needle_south = [(10, 11), (11, 11), (10, 12), (11, 12), (10, 13), (11, 13), (10, 14), (11, 14), (10, 15), (11, 15), (10, 16)]
    for x, y in needle_north:
        px[x, y] = PALETTE["rA"] + (255,)
    for x, y in needle_south:
        px[x, y] = PALETTE["N"] + (255,)
    px[11, 4] = PALETTE["rb"] + (255,)
    px[11, 16] = PALETTE["N"] + (255,)
    for x, y in [(10, 10), (11, 10), (10, 11), (11, 11)]:
        px[x, y] = PALETTE["C"] + (255,)
    return image


def save(image, path):
    path.parent.mkdir(parents=True, exist_ok=True)
    image.save(path)


def main():
    save(tile_sheet(), MOD / "Content/Tiles/SurveyorFlagTile.png")
    save(sprite(ITEM_FLAG, "r"), MOD / "Content/Items/SurveyorFlag.png")
    save(compass(), MOD / "Content/Items/SurveyorCompass.png")
    for name, (colour, rows) in MAP_ICONS.items():
        save(sprite(rows, colour), MOD / f"Assets/MapFlag{name}.png")
    save(sprite(ARROW), MOD / "Assets/CompassArrow.png")


if __name__ == "__main__":
    main()
