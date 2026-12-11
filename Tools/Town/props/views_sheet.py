"""Contact sheet of the five views of each prop: python views_sheet.py <prefix> <out.jpg> names..."""
import sys
from PIL import Image, ImageDraw
import props as P
pre, out, names = sys.argv[1], sys.argv[2], sys.argv[3:]
c = 300; s = Image.new("RGB", (c * 5, c * len(names)), (120, 120, 120)); d = ImageDraw.Draw(s)
for j, n in enumerate(names):
    for i, v in enumerate(("front", "left", "back", "right", "top")):
        f = P.OUT / n / "views" / (pre + v + ".png")
        if not f.exists(): continue
        im = Image.open(f).convert("RGBA").resize((c, c)); s.paste(im, (i * c, j * c), im)
    d.text((4, j * c + 4), n, fill=(255, 255, 0))
s.save(out, quality=88)
