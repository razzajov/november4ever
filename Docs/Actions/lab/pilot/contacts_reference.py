# Counter-sit contacts, solved after the clip's pose: forearms flat on the counter, one foot on the stool ring and the
# other reaching down, the head as the clip (already levelled in the retarget) gives it. Written as plain vector math so
# it ports to BodyHold.Late in the game.
#   blender -b <Name_st_anim.blend> -P contacts.py -- args.json
# args: bones, out, name, mode "pose" | "strip", variant "both" | "one", foot "L" | "R", seat 0.76, counter 1.0,
#       frames (pose mode), views ["3q","side"], seed
import bpy, sys, json, math, os, random
from mathutils import Vector, Matrix, Quaternion

A = json.load(open(sys.argv[sys.argv.index("--") + 1]))
roles = json.load(open(A["bones"]))
out = A["out"]; name = A["name"]; os.makedirs(out, exist_ok=True)
SEAT = A.get("seat", 0.76); COUNTER = A.get("counter", 1.0)
HIP_TO_SEAT = 0.11          # BodyHold.HipToSeat
ARM_R = 0.045               # forearm joint above the counter top: half the forearm's thickness
EDGE = A.get("edge", 0.48)                 # counter front edge in front of the stool centre (the Lamplight: stool at zc + 0.8, counter half depth 0.32)
RING_H, RING_R = 0.30, 0.17 # foot ring on the stool
YAW = math.radians(A.get("yaw", 0.0))
rng = random.Random(A.get("seed", 1))

sc = bpy.context.scene
arm = next(o for o in sc.objects if o.type == "ARMATURE")
pb = lambda r: arm.pose.bones.get(roles.get(r, ""))
upd = lambda: bpy.context.view_layer.update()

def act(n):
    return bpy.data.actions.get(n) or next((x for x in bpy.data.actions if x.name.split("|")[-1] == n), None)
def use(a):
    arm.animation_data.action = a
    if hasattr(arm.animation_data, "action_slot") and getattr(a, "slots", None): arm.animation_data.action_slot = a.slots[0]

W = lambda b: arm.matrix_world @ b.head            # joint position, world

def aim(b, child_head_world, target_world, w=1.0):
    """Turn bone b about its own joint so that the point child_head_world moves onto the line toward target_world."""
    M = arm.matrix_world @ b.matrix
    p = M.translation.copy()
    cur = (child_head_world - p); want = (target_world - p)
    if cur.length < 1e-6 or want.length < 1e-6: return
    q = cur.normalized().rotation_difference(want.normalized())
    if w < 1.0: q = Quaternion().slerp(q, w)
    R = q.to_matrix().to_4x4()
    N = Matrix.Translation(p) @ R @ Matrix.Translation(-p) @ M
    b.matrix = arm.matrix_world.inverted() @ N
    upd()

def two_bone(root, mid, end, target, pole, w=1.0):
    """Hip-knee-ankle or shoulder-elbow-wrist: put end at target (or as close as the bones reach), mid bent toward pole."""
    a = W(root); m = W(mid); e = W(end)
    L1 = (m - a).length; L2 = (e - m).length
    d = target - a; D = max(1e-4, min(d.length, L1 + L2 - 1e-4))
    dn = d.normalized()
    x = (L1 * L1 - L2 * L2 + D * D) / (2 * D)
    h = math.sqrt(max(0.0, L1 * L1 - x * x))
    side = (pole - (pole.dot(dn)) * dn)
    if side.length < 1e-6: side = Vector((0, -1, 0))
    knee = a + dn * x + side.normalized() * h
    aim(root, W(mid), knee, w)
    aim(mid, W(end), a + dn * D, w)
    return (W(end) - target).length

def setup_props():
    for o in list(sc.objects):
        if o.type in ("CAMERA", "LIGHT") or o.name.startswith("prop_"): bpy.data.objects.remove(o, do_unlink=True)
    def box(n, c, s, col):
        bpy.ops.mesh.primitive_cube_add(size=1, location=c); o = bpy.context.object; o.name = "prop_" + n; o.scale = s
        m = bpy.data.materials.new(n); m.diffuse_color = col; o.data.materials.append(m)
    def cyl(n, c, r, d, col):
        bpy.ops.mesh.primitive_cylinder_add(radius=r, depth=d, location=c, vertices=16); o = bpy.context.object; o.name = "prop_" + n
        m = bpy.data.materials.new(n); m.diffuse_color = col; o.data.materials.append(m)
    # the counter, front edge EDGE in front of the stool (the body faces -Y), top at COUNTER
    # the counter's front panel stays where the Lamplight's is (0.48 m from the stool); the top overhangs to EDGE, so knees go under it
    PANEL = max(EDGE, 0.48)
    box("counter", (0, -PANEL - 0.32, (COUNTER - 0.04) / 2), (2.4, 0.64, COUNTER - 0.04), (0.55, 0.16, 0.14, 1))
    top_back = -PANEL - 0.68; top_front = -EDGE
    box("countertop", (0, (top_back + top_front) / 2, COUNTER - 0.02), (2.5, top_front - top_back, 0.04), (0.7, 0.7, 0.72, 1))
    cyl("seat", (0, 0, SEAT - 0.04), 0.19, 0.08, (0.5, 0.1, 0.1, 1))
    cyl("post", (0, 0, (SEAT - 0.08) / 2), 0.03, SEAT - 0.08, (0.6, 0.6, 0.62, 1))
    bpy.ops.mesh.primitive_torus_add(major_radius=RING_R, minor_radius=0.012, location=(0, 0, RING_H)); o = bpy.context.object; o.name = "prop_ring"
    m = bpy.data.materials.new("ring"); m.diffuse_color = (0.6, 0.6, 0.62, 1); o.data.materials.append(m)
    box("floor", (0, -0.5, -0.01), (4, 4, 0.02), (0.45, 0.43, 0.4, 1))

def camera(view):
    cam = sc.camera
    if cam is None:
        cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
    cam.data.type = "ORTHO"; cam.data.ortho_scale = 2.0
    yaw = math.radians({"3q": 40, "side": 90, "front": 0, "back3q": 140}[view])
    cam.location = (math.sin(yaw) * -6, -6 * math.cos(yaw), 1.0)
    cam.rotation_euler = (math.radians(90), 0, -yaw)

sc.render.engine = "BLENDER_WORKBENCH"
sc.display.shading.light = "STUDIO"; sc.display.shading.color_type = "TEXTURE"
sc.render.resolution_x, sc.render.resolution_y = 300, 340
sc.render.film_transparent = False
if sc.world is None: sc.world = bpy.data.worlds.new("lab")
sc.world.use_nodes = False; sc.world.color = (0.62, 0.63, 0.65)
sc.display.shading.background_type = "WORLD"; sc.view_settings.view_transform = "Standard"
setup_props()

# ---- the solve ----
def place_on_seat(hips_xy=(0.0, 0.0), hip_z=None, yaw=YAW):
    """Move the whole armature so the hips joint sits where the seat wants it (BodyHold.Seat does this in the game)."""
    arm.matrix_world = Matrix.Rotation(yaw, 4, "Z")
    upd()
    h = W(pb("Hips"))
    tgt = Vector((hips_xy[0], hips_xy[1], hip_z if hip_z is not None else SEAT + HIP_TO_SEAT))
    arm.matrix_world = Matrix.Translation(tgt - h) @ arm.matrix_world
    upd()

def arm_on_counter(side, w, drift=Vector()):
    """Elbow on the counter plane at upper-arm length from the shoulder, wrist on it at forearm length, turned in."""
    s = "Right" if side > 0 else "Left"
    up, fa, hd = pb(s + "Arm"), pb(s + "ForeArm"), pb(s + "Hand")
    if not (up and fa and hd): return None
    S = W(up); L1 = (W(fa) - S).length; L2 = (W(hd) - W(fa)).length
    zc = COUNTER + ARM_R
    # a shoulder too high above the counter for the upper arm to reach: let the collarbone drop it, up to 20 degrees
    sh = pb(s + "Shoulder")
    if sh and S.z - zc > L1 * 0.97:
        axis = (arm.matrix_world.to_3x3() @ Vector((0, 1, 0))).normalized()
        best = None
        for sign in (1, -1):
            M0 = sh.matrix.copy()
            for k in range(10):
                M = arm.matrix_world @ sh.matrix; p = M.translation.copy()
                N = Matrix.Translation(p) @ Matrix.Rotation(math.radians(2) * sign, 4, axis) @ Matrix.Translation(-p) @ M
                sh.matrix = arm.matrix_world.inverted() @ N; upd()
                if W(up).z - zc <= L1 * 0.97: break
            z = W(up).z
            if best is None or z < best[0]: best = (z, sh.matrix.copy())
            sh.matrix = M0; upd()
        sh.matrix = best[1]; upd()
        S = W(up)
    fwd = Vector((0, -1, 0)); out_ = Vector((1 if side < 0 else -1, 0, 0))   # character's own side: facing -Y, its right is -X
    # turned bodies: the counter stays put; the arms reach for it in its own frame
    drop = S.z - zc
    if drop < L1:
        hlen = math.sqrt(max(0.0, L1 * L1 - drop * drop))
        d = (fwd + out_ * 0.12).normalized()
        E = Vector((S.x, S.y, zc)) + d * hlen
    else:
        E = S + Vector((0, -0.3, -1)).normalized() * L1    # cannot reach the counter: hangs toward it
    if E.y > -EDGE + 0.06:                                  # keep the elbow on the counter or just off its edge
        E.y = min(E.y, -EDGE + 0.06)
    Wt = E + (fwd - out_ * 0.45).normalized() * L2 + drift
    Wt.z = zc
    aim(up, W(fa), E, w); aim(fa, W(hd), Wt, w)
    # the hand lies on along the forearm, a little down
    aim(hd, W(hd) + (W(hd) - W(fa)).normalized() * 0.1, W(hd) + ((W(hd) - W(fa)).normalized() + Vector((0, 0, -0.25))).normalized() * 0.1, w)
    return {"elbow_gap": round(W(fa).z - zc, 3), "wrist_gap": round(W(hd).z - zc, 3), "elbow_behind_edge": round(W(fa).y + EDGE, 3)}

def hand_in_lap(side, w):
    s = "Right" if side > 0 else "Left"
    up, fa, hd = pb(s + "Arm"), pb(s + "ForeArm"), pb(s + "Hand")
    ul = pb(s + "UpLeg"); lg = pb(s + "Leg")
    if not (up and fa and hd and ul and lg): return None
    knee = W(lg); hip = W(ul)
    target = hip.lerp(knee, 0.55) + Vector((0, 0, 0.07))
    pole = Vector((0.0, 0.25, -1))     # elbow down and back
    gap = two_bone(up, fa, hd, target, W(fa) + pole, w)
    return {"lap_gap": round(gap, 3)}

def legs(up_side, w):
    res = {}
    for side, s in ((1, "Right"), (-1, "Left")):
        ul, lg, ft = pb(s + "UpLeg"), pb(s + "Leg"), pb(s + "Foot")
        if not (ul and lg and ft): continue
        out_x = -0.13 if side > 0 else 0.13                      # its right is -X
        if (side > 0) == (up_side == "R"):
            target = Vector((out_x * 0.8, -RING_R + 0.03, RING_H + 0.075))      # ankle just above and behind the ball of the foot on the ring
            kind = "ring"
        else:
            target = Vector((out_x * 1.25, -0.34, 0.09))                         # reaching for the floor
            kind = "floor"
        pole = W(lg) + Vector((out_x * 0.3, -1, 0.2))
        gap = two_bone(ul, lg, ft, target, pole, w)
        toe = pb(s + "ToeBase")
        if toe:
            pitch = -0.35 if kind == "ring" else -0.6
            aim(ft, W(toe), W(ft) + Vector((0, -1, pitch)).normalized() * 0.15, w)
        res[kind + "_gap"] = round(gap, 3)
        if kind == "floor": res["floor_clear"] = round(W(ft).z - 0.09, 3)
    return res

def feet_on_floor(center):
    """Both feet planted on the floor about center (world xy), toes forward: for sitting down and getting up, when the
    chair-height clip would otherwise lift the feet off the floor under a high stool."""
    for side, s in ((1, "Right"), (-1, "Left")):
        ul, lg, ft = pb(s + "UpLeg"), pb(s + "Leg"), pb(s + "Foot")
        if not (ul and lg and ft): continue
        out_x = -0.12 if side > 0 else 0.12
        target = Vector((center.x + out_x, center.y, 0.085))
        two_bone(ul, lg, ft, target, W(lg) + Vector((out_x * 0.3, -1, 0.1)))
        toe = pb(s + "ToeBase")
        if toe: aim(ft, W(toe), W(ft) + Vector((0, -1, -0.45)).normalized() * 0.15)

def living(f, n):
    """A slow look aside and back once in the clip, and a hand that shifts on the counter now and then (peg 07)."""
    t = f / 30.0
    look = 0.0
    if 2.0 < t < 4.4:
        u = (t - 2.0) / 2.4; look = math.sin(u * math.pi) * math.radians(14) * (1 if A.get("seed", 1) % 2 else -1)
    drift = Vector()
    if t > 3.4:
        u = min(1.0, (t - 3.4) / 0.6); u = u * u * (3 - 2 * u); drift = Vector((0.035, -0.03, 0)) * u
    return look, drift

def turn_head(angle):
    h = pb("Head")
    if not h or abs(angle) < 1e-5: return
    M = arm.matrix_world @ h.matrix; p = M.translation.copy()
    N = Matrix.Translation(p) @ Matrix.Rotation(angle, 4, "Z") @ Matrix.Translation(-p) @ M
    h.matrix = arm.matrix_world.inverted() @ N; upd()

def head_pitch():
    h = pb("Head")
    r = (arm.matrix_world.to_3x3() @ h.bone.matrix_local.to_3x3()) @ Vector((0, 1, 0))
    d = (arm.matrix_world.to_3x3() @ h.matrix.to_3x3()) @ Vector((0, 1, 0))
    # pitch in the body's own frame
    yaw = -math.atan2(-d.x, -d.y) if False else 0
    return math.degrees(math.atan2(-d.y, d.z)) - math.degrees(math.atan2(-r.y, r.z))

def spine_bone():
    """The lowest spine joint above the hips (the role names run top-down on these rigs: Spine02 is the lowest)."""
    bs = [pb(r) for r in ("Spine", "Spine01", "Spine02", "Spine0") if pb(r)]
    return min(bs, key=lambda b: W(b).z) if bs else None

def pitch_about_hips(b, angle):
    if not b or abs(angle) < 1e-6: return
    M = arm.matrix_world @ b.matrix; p = M.translation.copy()
    axis = (arm.matrix_world.to_3x3() @ Vector((1, 0, 0))).normalized()   # the body's own left-right axis
    N = Matrix.Translation(p) @ Matrix.Rotation(angle, 4, axis) @ Matrix.Translation(-p) @ M
    b.matrix = arm.matrix_world.inverted() @ N; upd()

def reach_ok(side):
    s = "Right" if side > 0 else "Left"
    up, fa = pb(s + "Arm"), pb(s + "ForeArm")
    S = W(up); L1 = (W(fa) - S).length; drop = S.z - (COUNTER + ARM_R)
    if drop >= L1: return False
    return S.y - math.sqrt(L1 * L1 - drop * drop) <= -EDGE + 0.10   # the elbow on the counter or just off its edge

def lean_to_reach(sides, cap=A.get("lean_cap", 15), w=1.0):
    """Bring the shoulders forward over the counter by bending at the bottom of the spine, as little as will let the
    elbows rest; the head is turned back by the same amount so it stays level. Returns the degrees used."""
    bs = sorted([pb(r) for r in ("Spine", "Spine01", "Spine02", "Spine0") if pb(r)], key=lambda b: W(b).z)[:2]
    h = pb("Head")
    if not bs: return 0
    used = 0
    while used < cap and not all(reach_ok(sd) for sd in sides):
        # a rounded back, not a fold at the hips: the bend shared between the two lowest spine joints
        for b in bs: pitch_about_hips(b, math.radians(2.0 / len(bs)))
        used += 2
    if w < 1.0 and used:                                         # easing in or out of the pose: only part of the bend
        for b in reversed(bs): pitch_about_hips(b, -math.radians(used * (1 - w) / len(bs)))
        used = used * w
    if h and used:
        M = arm.matrix_world @ h.matrix; p = M.translation.copy()
        axis = (arm.matrix_world.to_3x3() @ Vector((1, 0, 0))).normalized()
        N = Matrix.Translation(p) @ Matrix.Rotation(-math.radians(used), 4, axis) @ Matrix.Translation(-p) @ M
        h.matrix = arm.matrix_world.inverted() @ N; upd()
    return used

def solve(frame, n, w_arms=1.0, w_legs=1.0, place=True):
    if place: place_on_seat()
    look, drift = living(frame, n)
    m = {}
    m["lean_deg"] = lean_to_reach((1, -1) if A.get("variant", "both") == "both" else (1,))
    if A.get("variant", "both") == "both":
        m["R"] = arm_on_counter(1, w_arms, drift); m["L"] = arm_on_counter(-1, w_arms)
    else:
        m["R"] = arm_on_counter(1, w_arms, drift); m["L"] = hand_in_lap(-1, w_arms)
    m["legs"] = legs(A.get("foot", "R"), w_legs)
    turn_head(look * w_arms)
    m["head_pitch"] = round(head_pitch(), 1)
    return m

def freeze():
    """Take the evaluated pose off the action: the render would evaluate the action again and undo the solve."""
    basis = {b.name: b.matrix_basis.copy() for b in arm.pose.bones}
    arm.animation_data.action = None
    for b in arm.pose.bones: b.matrix_basis = basis[b.name]
    upd()

def render(path):
    sc.render.filepath = path; bpy.ops.render.render(write_still=True)

if A.get("mode", "pose") == "pose":
    a = act(A["action"]); use(a); f0, f1 = map(int, a.frame_range); n = f1 - f0 + 1
    meas = []
    nf = A.get("frames", 6)
    for i in range(nf):
        f = f0 + round(i * (n - 1) / max(1, nf - 1))
        use(a); sc.frame_set(f); freeze()
        if A.get("solve", True): m = solve(f - f0, n)
        else:
            place_on_seat(); m = {"head_pitch": round(head_pitch(), 1)}
            for sd, nm in ((1, "R"), (-1, "L")):
                fa, hd = pb(("Right" if sd > 0 else "Left") + "ForeArm"), pb(("Right" if sd > 0 else "Left") + "Hand")
                m[nm] = {"elbow_gap": round(W(fa).z - (COUNTER + ARM_R), 3), "wrist_gap": round(W(hd).z - (COUNTER + ARM_R), 3), "elbow_behind_edge": round(W(fa).y + EDGE, 3)}
        meas.append(m)
        for v in A.get("views", ["3q", "side"]):
            camera(v); render(os.path.join(out, f"{name}__{A['tag']}__{v}__{i}.png"))
    json.dump(meas, open(os.path.join(out, f"{name}__{A['tag']}__measure.json"), "w"), indent=1)
    print("CONTACTS done", name)

# ---------------- strip: walk up, turn, sit down, sit at the counter, get up ----------------
def pose_of(an, f, unturn=0.0):
    a = act(an); use(a); sc.frame_set(int(f))
    if unturn:
        # the clip turned round on the spot before sitting: turn the whole pose back about the vertical at the root
        arm.animation_data.action = None
        for r in [b for b in arm.pose.bones if b.parent is None]:
            r.matrix = Matrix.Rotation(unturn, 4, "Z") @ r.matrix
        upd()
    basis = {b.name: b.matrix_basis.copy() for b in arm.pose.bones}
    arm.animation_data.action = None
    return basis

def hips_yaw(an, f):
    a = act(an); use(a); sc.frame_set(int(f))
    lr = W(pb("LeftUpLeg")) - W(pb("RightUpLeg")); arm.animation_data.action = None
    return math.atan2(lr.y, lr.x)

def apply(basis):
    for b in arm.pose.bones: b.matrix_basis = basis[b.name]
    upd()

def blend(p, q, t):
    o = {}
    for k in p:
        a, b = p[k], q[k]
        qa, qb = a.to_quaternion(), b.to_quaternion()
        o[k] = Matrix.Translation(a.translation.lerp(b.translation, t)) @ qa.slerp(qb, t).to_matrix().to_4x4()
    return o

def smooth(t): t = max(0.0, min(1.0, t)); return t * t * (3 - 2 * t)

if A.get("mode") == "strip":
    GET_ON = Vector((0.36, 0.02))            # beside the stool, facing the counter: you slide on from the side
    WALK_FROM = Vector((2.4, 0.02))
    walk_speed = 1.6                         # BodyAnimation.WalkClipSpeed
    seat_z = SEAT + HIP_TO_SEAT
    frames = []                              # (label, basis, hips_xy, hips_z or None, yaw, contact weight)
    stand_z = None
    # A: walk up along the counter, facing -X
    n_walk = int(round((WALK_FROM - GET_ON).length / walk_speed * 30))
    for i in range(n_walk):
        p = pose_of("walk", 26 + (i % 31))
        xy = WALK_FROM.lerp(GET_ON, i / n_walk)
        frames.append(("walk", p, xy, None, -math.pi / 2, 0.0))
    last_walk = frames[-1][1]
    # B: stop and turn to face the counter over 0.4 s
    idle0 = pose_of("idle", 1)
    for i in range(12):
        t = smooth(i / 11)
        frames.append(("turn", blend(last_walk, idle0, smooth(i / 11)), GET_ON, None, -math.pi / 2 * (1 - t), 0.0))
    # C: sit down: sitdown_c with its on-the-spot turn cut (frames 53 on); slide from the get-on point onto the seat
    sd0, sd1 = 53, 86
    arm.matrix_world = Matrix.Identity(4); upd()
    psi = hips_yaw("idle", 1) - hips_yaw("sitdown_c", sd0)          # how far the clip has turned by the cut
    first = pose_of("sitdown_c", sd0, psi)
    for i in range(6):                                 # 0.2 s from the standing pose into the clip's first lowering frame
        frames.append(("blend", blend(idle0, first, smooth(i / 5)), GET_ON, None, 0.0, 0.0))
    # clip hips heights, for remapping a chair-height sit onto the stool
    def clip_z(an, f):
        a = act(an); use(a); sc.frame_set(f); z = (arm.matrix_world @ pb("Hips").head).z; arm.animation_data.action = None; return z
    arm.matrix_world = Matrix.Identity(4); upd()
    zs_top, zs_bot = clip_z("sitdown_c", sd0), clip_z("sitdown_c", sd1)
    for f in range(sd0, sd1 + 1):
        u = (f - sd0) / (sd1 - sd0)
        z_clip = clip_z("sitdown_c", f)
        k = (zs_top - z_clip) / max(1e-4, zs_top - zs_bot)          # 0 standing .. 1 seated
        p = pose_of("sitdown_c", f, psi)
        frames.append(("sitdown", p, GET_ON.lerp(Vector((0, 0)), smooth(k)), None if k < 0.02 else ("lower", k), 0.0, 0.0, ("feet", GET_ON.lerp(Vector((0.0, -0.22)), smooth(k)))))
    seated_end = frames[-1][1]
    # D: settle into the counter pose and hold it
    a = act("turned_b_hl"); f0, f1 = map(int, a.frame_range)
    for i in range(54):
        p = pose_of("turned_b_hl", f0 + i)
        t = smooth(i / 12)
        frames.append(("sit", blend(seated_end, p, t), Vector((0, 0)), seat_z, 0.0, t))
    hold_end = frames[-1][1]
    # E: get up: standup_b from frame 16 (the lean forward begins about 20); slide back off to the get-on point
    su0, su1 = 16, 52
    arm.matrix_world = Matrix.Identity(4); upd()
    zu_bot, zu_top = clip_z("standup_b", su0), clip_z("standup_b", su1)
    firstu = pose_of("standup_b", su0)
    for i in range(8):
        t = smooth(i / 7)
        frames.append(("blend", blend(hold_end, firstu, t), Vector((0, 0)), seat_z, 0.0, 1 - t))
    for f in range(su0, su1 + 1):
        z_clip = clip_z("standup_b", f)
        k = (z_clip - zu_bot) / max(1e-4, zu_top - zu_bot)          # 0 seated .. 1 standing
        frames.append(("standup", pose_of("standup_b", f), Vector((0, 0)).lerp(GET_ON, smooth(k)), ("rise", k), 0.0, 0.0, ("feet", Vector((0.0, -0.22)).lerp(GET_ON, smooth(k)))))
    endu = frames[-1][1]
    for i in range(12):
        frames.append(("idle", blend(endu, idle0, smooth(i / 11)), GET_ON, None, 0.0, 0.0))

    # stand height: hips over the floor in the idle
    arm.matrix_world = Matrix.Identity(4); apply(idle0); stand_hips = W(pb("Hips")).z; foot_floor = min(W(pb("LeftFoot")).z, W(pb("RightFoot")).z)
    stand_z = stand_hips - foot_floor + 0.08                         # the feet's joints stand about 8 cm up on the floor
    rows = []; prev = None
    out_frames = []
    for idx, fr in enumerate(frames):
        label, basis, xy, z, yaw, w = fr[:6]; extra = fr[6] if len(fr) > 6 else None
        apply(basis)
        if z is None: hz = stand_z
        elif isinstance(z, tuple):
            kind, k = z
            hz = stand_z + (seat_z - stand_z) * smooth(k) if kind == "lower" else seat_z + (stand_z - seat_z) * smooth(k)
        else: hz = z
        place_on_seat(hips_xy=(xy.x, xy.y), hip_z=hz, yaw=yaw)
        if extra and extra[0] == "feet":
            feet_on_floor(extra[1])
        if w > 1e-3:
            # solve fully, then mix the solved pose with the clip's pose bone by bone: a part-weighted solve wobbles
            free = {b.name: b.matrix_basis.copy() for b in arm.pose.bones}
            lean_to_reach((1, -1)); arm_on_counter(1, 1.0); arm_on_counter(-1, 1.0); legs(A.get("foot", "R"), 1.0)
            if w < 0.999:
                solved = {b.name: b.matrix_basis.copy() for b in arm.pose.bones}
                apply(blend(free, solved, w))
        # measure: hips travel per frame and the mean change of every bone's world rotation
        rots = {b.name: (arm.matrix_world @ b.matrix).to_quaternion() for b in arm.pose.bones}
        hp = W(pb("Hips"))
        if prev:
            ang = sum(math.degrees(prev[0][k].rotation_difference(rots[k]).angle) for k in rots) / len(rots)
            rows.append({"i": idx, "label": label, "deg": round(ang, 2), "hips_m": round((hp - prev[1]).length, 3), "hips_z": round(hp.z, 3)})
        prev = (rots, hp.copy())
        out_frames.append(label)
        if label in A.get("render_labels", ["sitdown", "standup", "blend"]) or idx % 4 == 0:
            for v in A.get("views", ["side"]):
                camera(v); render(os.path.join(out, f"{name}__strip__{v}__{idx:03d}_{label}.png"))
    json.dump({"rows": rows, "labels": out_frames, "stand_z": stand_z, "seat_z": seat_z}, open(os.path.join(out, f"{name}__strip.json"), "w"), indent=0)
    print("STRIP done", len(frames))
