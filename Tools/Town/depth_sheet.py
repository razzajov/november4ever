"""Lays out TownDepthShots pictures: one row per shot, one column per depth mode, plus crops of the same corner.

    python Tools/Town/depth_sheet.py Logs/depth [out.jpg]
"""
import sys
from pathlib import Path
from PIL import Image, ImageDraw

MODES = ["off", "normals", "offset", "occlusion"]
LABELS = {"off": "before: flat", "normals": "normal maps", "offset": "+ one-step parallax", "occlusion": "+ parallax occlusion"}


def main():
    src = Path(sys.argv[1] if len(sys.argv) > 1 else "Logs/depth")
    out = Path(sys.argv[2]) if len(sys.argv) > 2 else src / "depth_sheet.jpg"
    shots = sorted({p.stem.rsplit("_", 1)[0] for p in src.glob("*_off.png")})
    w, h = 640, 360
    sheet = Image.new("RGB", (len(MODES) * (w + 6) + 6, len(shots) * (h + 6) + 34), (24, 24, 24))
    d = ImageDraw.Draw(sheet)
    for j, m in enumerate(MODES):
        d.text((6 + j * (w + 6) + 6, 10), LABELS[m], fill=(235, 220, 90))
    for i, s in enumerate(shots):
        for j, m in enumerate(MODES):
            p = src / f"{s}_{m}.png"
            if not p.exists():
                continue
            t = Image.open(p).convert("RGB").resize((w, h), Image.LANCZOS)
            sheet.paste(t, (6 + j * (w + 6), 34 + i * (h + 6)))
        d.text((12, 34 + i * (h + 6) + 6), s, fill=(255, 255, 255))
    sheet.save(out, quality=88)
    print("wrote", out)


if __name__ == "__main__":
    main()
