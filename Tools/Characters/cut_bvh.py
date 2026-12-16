"""cutbvh.py src dst first last anchor : keep BVH frames first..last (0-based), turn the hips so the first kept frame
faces the way frame 0 faced, and put the hips over the origin at the anchor frame ("first" or "last")."""
import sys, math
import numpy as np
src, dst, f0, f1, anchor = sys.argv[1], sys.argv[2], int(sys.argv[3]), int(sys.argv[4]), sys.argv[5]
lines = open(src).read().split("\n")
m = lines.index("MOTION")
head = lines[:m]
frames = [list(map(float, l.split())) for l in lines[m + 3:] if l.strip()]
# channel offsets: Root has 6, Hips next 6
H = 6
def R(a, axis):
    c, s = math.cos(a), math.sin(a)
    if axis == "x": return np.array([[1,0,0],[0,c,-s],[0,s,c]])
    if axis == "y": return np.array([[c,0,s],[0,1,0],[-s,0,c]])
    return np.array([[c,-s,0],[s,c,0],[0,0,1]])
def rot(fr):
    z, y, x = (math.radians(v) for v in fr[H+3:H+6])
    return R(z,"z") @ R(y,"y") @ R(x,"x")
def fwd_yaw(M):
    v = M @ np.array([0,0,1.0]); return math.atan2(v[0], v[2])
psi = fwd_yaw(rot(frames[0])) - fwd_yaw(rot(frames[f0]))
print("turn back by", round(math.degrees(psi), 1))
Ry = R(psi, "y")
out = []
for fr in frames[f0:f1 + 1]:
    fr = fr[:]
    M = Ry @ rot(fr)
    b = math.asin(max(-1, min(1, -M[2,0]))); a = math.atan2(M[1,0], M[0,0]); c = math.atan2(M[2,1], M[2,2])
    fr[H+3:H+6] = [math.degrees(a), math.degrees(b), math.degrees(c)]
    p = Ry @ np.array(fr[H:H+3]); fr[H:H+3] = list(p)
    out.append(fr)
ref = out[0] if anchor == "first" else out[-1]
cx, cz = ref[H], ref[H+2]
for fr in out: fr[H] -= cx; fr[H+2] -= cz
# check the decomposition round-trips
err = max(np.abs(rot(o) - Ry @ rot(f)).max() for o, f in zip(out, frames[f0:f1+1]))
print("frames", len(out), "max rotation error", err)
with open(dst, "w") as fh:
    fh.write("\n".join(head) + "\nMOTION\nFrames: %d\n%s\n" % (len(out), lines[m + 2]))
    for fr in out: fh.write(" ".join("%.6f" % v for v in fr) + "\n")
