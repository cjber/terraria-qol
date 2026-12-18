#!/usr/bin/env python3
"""Build the Terraria Quality of Life icon from the mod's own flag sprite and export loader and store sizes."""
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
MOD_DIR = ROOT / "TerrariaQoL"
BACKGROUND = (41, 57, 91, 255)
FLAG = MOD_DIR / "Content" / "Items" / "SurveyorFlag.png"


def on_canvas(size: int) -> Image.Image:
    """The flag sprite at native size, centred on a plain square."""
    flag = Image.open(FLAG).convert("RGBA")
    canvas = Image.new("RGBA", (size, size), BACKGROUND)
    canvas.alpha_composite(flag, ((size - flag.width) // 2, (size - flag.height) // 2))
    return canvas


def main() -> None:
    large = on_canvas(40)
    large.resize((80, 80), Image.NEAREST).save(MOD_DIR / "icon.png")
    large.resize((400, 400), Image.NEAREST).save(ROOT / "media" / "icon-400.png")
    on_canvas(30).save(MOD_DIR / "icon_small.png")
    print("built icon.png (80), icon_small.png (30) and media/icon-400.png (400)")


if __name__ == "__main__":
    main()
