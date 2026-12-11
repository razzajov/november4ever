"""Sheets from TownLook's pictures.

    python look_sheet.py grid  <out.jpg> <cols> <cell width> <folder> name [name...]     labelled grid of <folder>/<name>.png
    python look_sheet.py pair  <out.jpg> <cell width> <before> <after> name [name...]    before above after (or beside, with --side)
Files are kept under about 390 KB and 1600 px wide, so they can be shown in a chat.
"""
import io, sys
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont


def font(size):
    try: return ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", size)
    except OSError: return ImageFont.load_default()


def tile(path, w, text):
    im = Image.open(path).convert("RGB") if path.exists() else Image.new("RGB", (w, w), (60, 60, 60))
    im = im.resize((w, round(im.height * w / im.width)), Image.LANCZOS)
    d = ImageDraw.Draw(im); f = font(max(12, w // 26)); box = d.textbbox((0, 0), text, font=f)
    d.rectangle([0, 0, box[2] + 10, box[3] + 7], fill=(20, 20, 20)); d.text((5, 3), text, font=f, fill=(255, 220, 90))
    return im


def grid(tiles, cols):
    w = tiles[0].width; h = max(t.height for t in tiles); rows = -(-len(tiles) // cols)
    s = Image.new("RGB", (cols * (w + 4) - 4, rows * (h + 4) - 4), (30, 30, 30))
    for i, t in enumerate(tiles): s.paste(t, (i % cols * (w + 4), i // cols * (h + 4)))
    return s


def save(im, out):
    if im.width > 1600: im = im.resize((1600, round(im.height * 1600 / im.width)), Image.LANCZOS)
    for q in range(90, 30, -4):
        b = io.BytesIO(); im.save(b, "JPEG", quality=q, optimize=True)
        if b.tell() < 390_000: break
    Path(out).parent.mkdir(parents=True, exist_ok=True); Path(out).write_bytes(b.getvalue()); print(out, im.size, b.tell() // 1000, "KB q", q)


if __name__ == "__main__":
    a = [x for x in sys.argv[1:] if x != "--side"]; side = "--side" in sys.argv
    if a[0] == "grid":
        save(grid([tile(Path(a[4]) / (n + ".png"), int(a[3]), n.split("/")[-1].replace("__", " ").replace("_", " ")) for n in a[5:]], int(a[2])), a[1])
    else:
        w, b, c, names = int(a[2]), Path(a[3]), Path(a[4]), a[5:]
        cells = [[tile(d / (n + ".png"), w, n.split("/")[-1].replace("_", " ") + tag) for d, tag in ((b, " - before"), (c, " - after"))] for n in names]
        if side: save(grid([t for p in cells for t in p], 2), a[1])
        else:
            cols = max(1, 1600 // (w + 4)); out = []
            for i in range(0, len(cells), cols):
                row = cells[i:i + cols]; pad = [Image.new("RGB", row[0][0].size, (30, 30, 30))] * (cols - len(row)) if len(cells) > cols else []
                out += [p[0] for p in row] + pad + [p[1] for p in row] + pad
            save(grid(out, min(cols, len(cells))), a[1])
