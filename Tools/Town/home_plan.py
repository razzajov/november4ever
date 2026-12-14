"""Draws a home's floor plans from its data file, one picture per level, for checking a layout before Unity.

    python Tools/Town/home_plan.py flats_tyler            # writes Tools/Town/raw/home_<place>.png
    python Tools/Town/home_plan.py flats_tyler --open

Shows the rooms with their names, doorways and doors, the stair with its steps, the front windows and the street
door, every piece of furniture at its real size with its front marked, pictures on the walls, rugs, and where each
person stands. Red marks walkways narrower than a local can get through (1.0 m) between furniture and walls.
Same arithmetic as Assets/Town/Runtime/HomeInteriors.cs: keep them in step.
"""
import json, math, sys
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[2]
DATA = ROOT / "Assets" / "StreamingAssets" / "Data" / "town"
WALL = 0.25
HALF = 0.05
PX = 60          # pixels a metre


def font(size):
    for p in ("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", "C:/Windows/Fonts/arial.ttf"):
        if Path(p).exists():
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()


def town_place(pid):
    town = json.loads((DATA / "harlan_mills.json").read_text())
    for p in town["places"]:
        if p["id"] == pid:
            return p
    raise SystemExit("no place " + pid + " in harlan_mills.json")


def front_holes(place, plan):
    """The outside walls' openings as the town builds them, in the file's terms: (side, kind, from, to, y0, y1).
    Walk-ups and shops: BuildingBuilder.Build and Bay. Houses: HouseShell (windows from the home file or an even set)."""
    w = place.get("frontage", 14); storeys = max(1, place.get("storeys", 2))
    h = place.get("height") or (4.0 if storeys <= 1 else storeys * 3.1 + 0.5)
    door = max(-w / 2 + 1.2, min(w / 2 - 1.2, place.get("door_offset", 0)))      # the generator also flips it by street: close enough
    hw = w / 2
    holes = []
    if place.get("style") == "house":
        storeys = max(1, round(h / 2.9)); fl = 0.5; sh = (h - fl) / storeys
        spec = plan.get("house", {})
        pd = 0 if spec.get("porch") == "stoop" else spec.get("porch_depth", 2.4)
        t = 0.2; iw = w - 2 * t; idp = place.get("depth", 10) - pd - 2 * t
        xi1 = hw - t
        holes.append(("front", "door", xi1 - (door + 0.7), xi1 - (door - 0.7), fl, fl + 2.25))
        wins = spec.get("windows")
        if wins is None:
            wins = []
            bd = idp + 2 * t
            for s in range(storeys):
                n = max(2, min(4, round(w / 3.1)))
                for i in range(n):
                    x = (i + 0.5) * iw / n
                    if s == 0 and abs((xi1 - x) - door) < 1.3:
                        continue
                    wins.append({"side": "front", "along": x, "level": s})
                m = max(1, min(4, round(bd / 3.4)))
                for i in range(m):
                    for side in ("left", "right"):
                        wins.append({"side": side, "along": (i + 0.5) * idp / m, "level": s})
        for wn in wins:
            y0 = fl + min(max(wn.get("level", 0), 0), storeys - 1) * sh
            sill = y0 + wn.get("sill", 0.85); top = min(y0 + sh - 0.3, sill + wn.get("h", 1.35)); ww = wn.get("w", 0.9)
            holes.append((wn.get("side", "front"), "window", wn["along"] - ww / 2, wn["along"] + ww / 2, sill, top))
        return holes, (lambda lv: fl + lv * sh if lv >= 0 else fl + lv * 2.7), iw, idp
    storeys = max(1, round(h / 3.1)); unit = h / (1.13 + storeys - 1); ground = unit * 1.13
    bays = max(2, round(w / 3.4)); bw = w / bays
    civic = place.get("style") == "civic"
    dbay = min(bays - 1, max(0, int((door + hw) // bw)))
    raw = []
    for i in range(bays):
        x0 = -hw + i * bw; x1 = x0 + bw
        if i == dbay:
            cx = max(x0 + 0.9, min(x1 - 0.9, door))
            raw.append(("door", cx - 0.7, cx + 0.7, 0, 2.3))
        else:
            inset = max(0.5, bw * 0.5 - 0.75) if civic else 0.35
            raw.append(("window", x0 + inset, x1 - inset, 0.9, min(2.7, ground - 0.5)))
    for s in range(1, storeys):
        y0 = ground + (s - 1) * unit
        for i in range(bays):
            cx = -hw + (i + 0.5) * bw; half = 0.7 if civic else 0.55
            raw.append(("window", cx - half, cx + half, y0 + 0.95, y0 + min(2.3, unit - 0.4)))
    xi1 = hw - WALL
    holes = [("front", k, xi1 - b, xi1 - a, y0, y1) for (k, a, b, y0, y1) in raw]
    return holes, (lambda lv: lv * 2.7 if lv < 0 else 0 if lv == 0 else ground + (lv - 1) * unit), w - 2 * WALL, place.get("depth", 10) - 2 * WALL


def shared(a, b):
    tol = 0.12
    if a["level"] != b["level"]:
        return None
    ax, az, bx, bz = a["x"], a["z"], b["x"], b["z"]
    if abs(az[1] - bz[0]) < tol or abs(az[0] - bz[1]) < tol:
        front = abs(az[0] - bz[1]) < tol
        f, t = max(ax[0], bx[0]), min(ax[1], bx[1])
        if t - f > 0.5:
            return ("x", f, t, az[0] if front else az[1])
    if abs(ax[1] - bx[0]) < tol or abs(ax[0] - bx[1]) < tol:
        left = abs(ax[0] - bx[1]) < tol
        f, t = max(az[0], bz[0]), min(az[1], bz[1])
        if t - f > 0.5:
            return ("z", f, t, ax[0] if left else ax[1])
    return None


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    if not args:
        raise SystemExit(__doc__)
    pid = args[0]
    plan = json.loads((DATA / "homes" / (pid + ".json")).read_text())
    kit = json.loads((DATA / "homes" / "_kit.json").read_text())
    place = town_place(pid)
    holes, level_y, iw, idp = front_holes(place, plan)
    rooms = {r["id"]: r for r in plan["rooms"]}
    levels = sorted({r.get("level", 0) for r in plan["rooms"]})
    m = 40
    W, H = int(iw * PX) + 2 * m, int(idp * PX) + 2 * m + 30
    pics = []
    f12, f10 = font(13), font(10)

    def P(x, z):
        return (m + x * PX, m + 30 + z * PX)     # the street at the top of the picture

    for lv in levels:
        img = Image.new("RGB", (W, H), (236, 234, 228)); d = ImageDraw.Draw(img)
        d.text((m, 8), "%s  level %d  (street at the top; x from the left as you face the building)" % (pid, lv), font=f12, fill=(30, 30, 30))
        d.rectangle([*P(-WALL, -WALL), *P(iw + WALL, idp + WALL)], outline=(90, 70, 60), width=int(WALL * PX))
        y0, y1 = level_y(lv), level_y(lv + 1)
        for (side, k, a, b, hy0, hy1) in holes:
            if hy1 > y0 and hy0 < y1:
                col = (90, 140, 200) if k == "window" else (210, 140, 40)
                if side == "front": d.rectangle([*P(a, -WALL), *P(b, 0)], fill=col)
                elif side == "left": d.rectangle([*P(-WALL, a), *P(0, b)], fill=col)
                else: d.rectangle([*P(iw, a), *P(iw + WALL, b)], fill=col)
        for r in plan["rooms"]:
            if r.get("level", 0) != lv and not (r.get("stair") and r["stair"].get("to") == lv):
                continue
            x0, x1 = r["x"]; z0, z1 = r["z"]
            below = r.get("level", 0) != lv
            d.rectangle([*P(x0, z0), *P(x1, z1)], fill=(214, 220, 226) if below else (250, 248, 240), outline=(40, 40, 40), width=1 if below else 3)
            for side in r.get("open", []):
                seg = {"front": (x0, z0, x1, z0), "back": (x0, z1, x1, z1), "left": (x0, z0, x0, z1), "right": (x1, z0, x1, z1)}[side]
                d.line([*P(seg[0], seg[1]), *P(seg[2], seg[3])], fill=(250, 248, 240), width=4)
            d.text(P(x0 + 0.1, z0 + 0.08), r["id"] + (" (void over stair)" if below else ""), font=f12, fill=(120, 40, 40))
            st = r.get("stair")
            if st and not below:
                n = max(1, math.ceil((level_y(st.get("to", 1)) - level_y(lv)) / 0.18))
                along = st.get("toward", "back") in ("back", "front")
                length = (z1 - z0) if along else (x1 - x0)
                run = min(0.28, (length - 0.3) / n)
                for i in range(n + 1):
                    t = length - (n - i) * run
                    if st.get("toward", "back") == "back":
                        d.line([*P(x0, z0 + t), *P(x1, z0 + t)], fill=(150, 120, 90))
                    elif st["toward"] == "front":
                        d.line([*P(x0, z1 - t), *P(x1, z1 - t)], fill=(150, 120, 90))
                    elif st["toward"] == "right":
                        d.line([*P(x0 + t, z0), *P(x0 + t, z1)], fill=(150, 120, 90))
                    else:
                        d.line([*P(x1 - t, z0), *P(x1 - t, z1)], fill=(150, 120, 90))
                d.text(P((x0 + x1) / 2 - 0.3, (z0 + z1) / 2), "UP %d" % n, font=f12, fill=(120, 80, 40))
        for o in plan.get("openings", []):
            a, b = rooms.get(o["between"][0]), rooms.get(o["between"][1])
            if not a or not b or a.get("level", 0) != lv:
                continue
            s = shared(a, b)
            if not s:
                d.text(P(a["x"][0], a["z"][0] + 0.5), "!! %s/%s do not touch" % (a["id"], b["id"]), font=f12, fill=(220, 0, 0)); continue
            axis, f, t, line = s
            w = min(o.get("width", 1.4), t - f - 0.1)
            c = f + o["along"] if o.get("along", -1) >= 0 else (f + t) / 2
            c = max(f + w / 2 + 0.05, min(t - w / 2 - 0.05, c))
            col = (40, 140, 60) if o.get("door", "door_flat") not in ("none", "") else (120, 200, 120)
            if axis == "x":
                d.line([*P(c - w / 2, line), *P(c + w / 2, line)], fill=col, width=7)
            else:
                d.line([*P(line, c - w / 2), *P(line, c + w / 2)], fill=col, width=7)
        boxes = []
        for i, t in enumerate(plan.get("things", [])):
            r = rooms.get(t["room"])
            if not r or r.get("level", 0) != lv:
                continue
            kind = t["kind"]; base = kind.rsplit("_", 1)[0] if kind.rsplit("_", 1)[-1].isdigit() else kind
            w, dp = (kit.get(kind) or kit.get(base) or [0.5, 0.5])[:2]
            rw, rd = r["x"][1] - r["x"][0], r["z"][1] - r["z"][0]
            if t.get("wall"):
                turn = t.get("turn", 0)
                back = w if abs(((turn - 90) + 180) % 360 - 180) < 1 or abs(((turn + 90) + 180) % 360 - 180) < 1 else dp
                al = t.get("along", 0); off = t.get("off", 0.04)
                wall = t["wall"]
                if wall == "back": x = al if al >= 0 else rw + al; z = rd - off - back / 2 - HALF; yaw = 0
                elif wall == "front": x = al if al >= 0 else rw + al; z = off + back / 2 + HALF; yaw = 180
                elif wall == "left": z = al if al >= 0 else rd + al; x = off + back / 2 + HALF; yaw = 90
                else: z = al if al >= 0 else rd + al; x = rw - off - back / 2 - HALF; yaw = -90
                yaw += turn
            elif t.get("at"):
                x, z = t["at"]; yaw = t.get("yaw", 0)
            else:
                x, z, yaw = rw / 2, rd / 2, t.get("yaw", 0)
            cx, cz = r["x"][0] + x, r["z"][0] + z
            # yaw in the file's terms: 0 faces the street (up the picture), 90 faces right
            a = math.radians(yaw)
            fwd = (math.sin(a), -math.cos(a)); rt = (math.cos(a), math.sin(a))
            corners = [(cx + rt[0] * sx * w / 2 + fwd[0] * sz * dp / 2, cz + rt[1] * sx * w / 2 + fwd[1] * sz * dp / 2) for sx, sz in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
            high = t.get("y", 0) > 0.3 or base in ("kitchen_wall", "shelf_wall")
            d.polygon([P(*c) for c in corners], fill=(200, 190, 170) if not high else None, outline=(80, 70, 60))
            d.line([P(cx, cz), P(cx + fwd[0] * dp / 2, cz + fwd[1] * dp / 2)], fill=(200, 60, 40), width=2)
            d.text(P(cx - w / 2 + 0.03, cz - 0.08), kind.replace("kitchen_", "k_"), font=f10, fill=(40, 40, 40))
            if not high:
                boxes.append((min(c[0] for c in corners), min(c[1] for c in corners), max(c[0] for c in corners), max(c[1] for c in corners), r["id"]))
        for pn in plan.get("panels", []):
            r = rooms.get(pn["room"])
            if not r or r.get("level", 0) != lv:
                continue
            x0, x1 = r["x"]; z0, z1 = r["z"]; w = pn.get("w", 0.4)
            al = pn.get("along", 0)
            if pn.get("wall") == "floor":
                cx, cz = x0 + pn["at"][0], z0 + pn["at"][1]; hw_, hd = w / 2, pn.get("h", 0.5) / 2
                if abs(pn.get("turn", 0)) == 90: hw_, hd = hd, hw_
                d.rectangle([*P(cx - hw_, cz - hd), *P(cx + hw_, cz + hd)], outline=(170, 90, 130), width=2)
                continue
            col = (60, 100, 200) if not pn["pic"].startswith("door") else (210, 140, 40)
            if pn["wall"] in ("front", "back"):
                a = al if al >= 0 else (x1 - x0) + al; zz = z0 + 0.06 if pn["wall"] == "front" else z1 - 0.06
                d.line([*P(x0 + a - w / 2, zz), *P(x0 + a + w / 2, zz)], fill=col, width=4)
            else:
                a = al if al >= 0 else (z1 - z0) + al; xx = x0 + 0.06 if pn["wall"] == "left" else x1 - 0.06
                d.line([*P(xx, z0 + a - w / 2), *P(xx, z0 + a + w / 2)], fill=col, width=4)
        for who, s in plan.get("spots", {}).items():
            r = rooms.get(s["room"])
            if not r or r.get("level", 0) != lv:
                continue
            cx, cz = r["x"][0] + s["at"][0], r["z"][0] + s["at"][1]
            d.ellipse([*P(cx - 0.25, cz - 0.25), *P(cx + 0.25, cz + 0.25)], fill=(60, 120, 200))
            a = math.radians(s.get("yaw", 0))
            d.line([P(cx, cz), P(cx + math.sin(a) * 0.45, cz - math.cos(a) * 0.45)], fill=(20, 40, 120), width=3)
            d.text(P(cx + 0.28, cz - 0.1), who, font=f12, fill=(20, 40, 120))
        # Pinch points: furniture closer than 1 m to another piece or a wall of its room, along a straight gap.
        for i, (a0, b0, a1, b1, rid) in enumerate(boxes):
            for (c0, e0, c1, e1, rid2) in boxes[i + 1:]:
                if rid2 != rid:
                    continue
                gx = max(c0 - a1, a0 - c1); gz = max(e0 - b1, b0 - e1)
                if 0.05 < gx < 0.95 and gz < -0.3:
                    y = (max(b0, e0) + min(b1, e1)) / 2; xa = a1 if c0 > a1 else c1; xb = c0 if c0 > a1 else a0
                    d.line([*P(xa, y), *P(xb, y)], fill=(230, 30, 30), width=3)
                if 0.05 < gz < 0.95 and gx < -0.3:
                    x = (max(a0, c0) + min(a1, c1)) / 2; za = b1 if e0 > b1 else e1; zb = e0 if e0 > b1 else b0
                    d.line([*P(x, za), *P(x, zb)], fill=(230, 30, 30), width=3)
        out = ROOT / "Tools" / "Town" / "raw" / ("home_%s_L%d.png" % (pid, lv))
        out.parent.mkdir(exist_ok=True)
        img.save(out); pics.append(out)
    print("\n".join(str(p) for p in pics))


if __name__ == "__main__":
    main()
