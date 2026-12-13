"""Straight views for the yard vehicles, from car_guide.py's renders of the generator's own mesh.
    python vehicle_views.py <name>        -> out/<name>/views/view_{front,left,back,right}.png, and _measure.png
For the cars the guides were redrawn with Qwen edit first (car_views.py clean). The yard vehicles keep their own
generated surface: the guides already are clean, framed, straight renders of it, so they go on the black canvases
car_lowpoly.py paints from as they are. _measure.png is the left view with a 50 px grid, to read the wheels off for
car_lowpoly.py's CARS table.
"""
import sys
from pathlib import Path
from PIL import Image, ImageDraw
HERE = Path(__file__).resolve().parent
name = sys.argv[1]
views = HERE / "out" / name / "views"
for v in ("front", "left", "back", "right"):
    g = Image.open(views / f"guide_{v}.png").convert("RGBA")
    c = Image.new("RGB", g.size, (0, 0, 0)); c.paste(g, (0, 0), g)
    c.save(views / f"view_{v}.png")
m = Image.open(views / "view_left.png").convert("RGB")
d = ImageDraw.Draw(m)
for x in range(0, m.width, 50):
    d.line([(x, 0), (x, m.height)], fill=(0, 90, 0) if x % 100 else (0, 170, 0))
    if x % 100 == 0: d.text((x + 2, 2), str(x), fill=(255, 255, 0))
for y in range(0, m.height, 50):
    d.line([(0, y), (m.width, y)], fill=(0, 90, 0) if y % 100 else (0, 170, 0))
    if y % 100 == 0: d.text((2, y + 2), str(y), fill=(255, 255, 0))
m.crop((0, 300, 1024, 820)).save(views / "_measure.png")
print("views and _measure.png for", name)
