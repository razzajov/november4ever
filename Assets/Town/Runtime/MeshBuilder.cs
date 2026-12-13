using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace NovemberForever.Town
{
    /// <summary>
    /// Collects flat-shaded quads into one mesh with a submesh per palette key.
    /// UVs are world metres on the dominant plane, so textures tile at true scale everywhere.
    /// </summary>
    public sealed class MeshBuilder
    {
        readonly List<Vector3> _verts = new List<Vector3>();
        readonly List<Vector3> _normals = new List<Vector3>();
        readonly List<Vector2> _uvs = new List<Vector2>();
        readonly Dictionary<string, List<int>> _subs = new Dictionary<string, List<int>>();
        readonly List<string> _order = new List<string>();

        /// <summary>Applied to every point added after it is set.</summary>
        public Matrix4x4 Matrix = Matrix4x4.identity;

        /// <summary>Bends every point before Matrix: a sagging ridge, a leaning wall. Null for none.</summary>
        public System.Func<Vector3, Vector3> Warp;

        Vector3 T(Vector3 p) { return Matrix.MultiplyPoint3x4(Warp != null ? Warp(p) : p); }

        public int VertexCount { get { return _verts.Count; } }
        public bool IsEmpty { get { return _verts.Count == 0; } }

        List<int> Sub(string mat)
        {
            List<int> list;
            if (!_subs.TryGetValue(mat, out list))
            {
                list = new List<int>();
                _subs[mat] = list;
                _order.Add(mat);
            }
            return list;
        }

        static Vector2 PlanarUv(Vector3 p, Vector3 n)
        {
            float ax = Mathf.Abs(n.x), ay = Mathf.Abs(n.y), az = Mathf.Abs(n.z);
            if (ay >= ax && ay >= az) return new Vector2(p.x, p.z);
            if (ax >= az) return new Vector2(p.z, p.y);
            return new Vector2(p.x, p.y);
        }

        /// <summary>Corners clockwise as seen from the front.</summary>
        public void Quad(string mat, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            a = T(a); b = T(b); c = T(c); d = T(d);
            var n = Vector3.Cross(b - a, c - a);
            if (n.sqrMagnitude < 1e-12f) n = Vector3.Cross(c - a, d - a);
            n.Normalize();
            int i = _verts.Count;
            _verts.Add(a); _verts.Add(b); _verts.Add(c); _verts.Add(d);
            for (int k = 0; k < 4; k++) _normals.Add(n);
            _uvs.Add(PlanarUv(a, n)); _uvs.Add(PlanarUv(b, n)); _uvs.Add(PlanarUv(c, n)); _uvs.Add(PlanarUv(d, n));
            var t = Sub(mat);
            t.Add(i); t.Add(i + 1); t.Add(i + 2);
            t.Add(i); t.Add(i + 2); t.Add(i + 3);
        }

        /// <summary>A quad whose front is turned to face the given direction, whatever the corner order.</summary>
        public void QuadFacing(string mat, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward)
        {
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), outward) >= 0) Quad(mat, a, b, c, d);
            else Quad(mat, d, c, b, a);
        }

        public void TriFacing(string mat, Vector3 a, Vector3 b, Vector3 c, Vector3 outward)
        {
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), outward) < 0) { var s = b; b = c; c = s; }
            a = T(a); b = T(b); c = T(c);
            var n = Vector3.Cross(b - a, c - a).normalized;
            int i = _verts.Count;
            _verts.Add(a); _verts.Add(b); _verts.Add(c);
            for (int k = 0; k < 3; k++) _normals.Add(n);
            _uvs.Add(PlanarUv(a, n)); _uvs.Add(PlanarUv(b, n)); _uvs.Add(PlanarUv(c, n));
            var t = Sub(mat);
            t.Add(i); t.Add(i + 1); t.Add(i + 2);
        }

        /// <summary>An axis-aligned box in the builder's current space. Zero-size boxes are skipped.</summary>
        public void Box(string mat, Vector3 min, Vector3 max)
        {
            float x0 = Mathf.Min(min.x, max.x), x1 = Mathf.Max(min.x, max.x);
            float y0 = Mathf.Min(min.y, max.y), y1 = Mathf.Max(min.y, max.y);
            float z0 = Mathf.Min(min.z, max.z), z1 = Mathf.Max(min.z, max.z);
            if (x1 - x0 < 1e-4f || y1 - y0 < 1e-4f || z1 - z0 < 1e-4f) return;
            Quad(mat, new Vector3(x0, y1, z0), new Vector3(x0, y1, z1), new Vector3(x1, y1, z1), new Vector3(x1, y1, z0)); // top
            Quad(mat, new Vector3(x0, y0, z0), new Vector3(x1, y0, z0), new Vector3(x1, y0, z1), new Vector3(x0, y0, z1)); // bottom
            Quad(mat, new Vector3(x1, y0, z0), new Vector3(x1, y1, z0), new Vector3(x1, y1, z1), new Vector3(x1, y0, z1)); // +x
            Quad(mat, new Vector3(x0, y0, z1), new Vector3(x0, y1, z1), new Vector3(x0, y1, z0), new Vector3(x0, y0, z0)); // -x
            Quad(mat, new Vector3(x1, y0, z1), new Vector3(x1, y1, z1), new Vector3(x0, y1, z1), new Vector3(x0, y0, z1)); // +z
            Quad(mat, new Vector3(x0, y0, z0), new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), new Vector3(x1, y0, z0)); // -z
        }

        /// <summary>
        /// A quad that carries the whole of a texture once, for doors, windows and posters. Corners as the viewer
        /// sees them: bottom left, bottom right, top right, top left. uMax and vMax above 1 repeat the picture.
        /// </summary>
        public void Panel(string mat, Vector3 bl, Vector3 br, Vector3 tr, Vector3 tl, float uMax = 1f, float vMax = 1f)
        {
            bl = T(bl); br = T(br); tr = T(tr); tl = T(tl);
            var n = Vector3.Cross(tl - bl, tr - bl).normalized;
            int i = _verts.Count;
            _verts.Add(bl); _verts.Add(tl); _verts.Add(tr); _verts.Add(br);
            for (int k = 0; k < 4; k++) _normals.Add(n);
            _uvs.Add(new Vector2(0, 0)); _uvs.Add(new Vector2(0, vMax)); _uvs.Add(new Vector2(uMax, vMax)); _uvs.Add(new Vector2(uMax, 0));
            var t = Sub(mat);
            t.Add(i); t.Add(i + 1); t.Add(i + 2);
            t.Add(i); t.Add(i + 2); t.Add(i + 3);
        }

        /// <summary>A panel on a plane of constant z, facing +Z (toward the street in building space).</summary>
        public void PanelFront(string mat, float x0, float x1, float y0, float y1, float z, float uMax = 1f, float vMax = 1f)
        {
            Panel(mat, new Vector3(x1, y0, z), new Vector3(x0, y0, z), new Vector3(x0, y1, z), new Vector3(x1, y1, z), uMax, vMax);
        }

        /// <summary>A panel on a plane of constant z, facing -Z (into a room from its front wall, or a back wall's outside).</summary>
        public void PanelBack(string mat, float x0, float x1, float y0, float y1, float z, float uMax = 1f, float vMax = 1f)
        {
            Panel(mat, new Vector3(x0, y0, z), new Vector3(x1, y0, z), new Vector3(x1, y1, z), new Vector3(x0, y1, z), uMax, vMax);
        }

        /// <summary>
        /// PanelBack with the picture mirrored left to right: the back of something you see through, like a neon sign
        /// in a window, which reads backwards from inside.
        /// </summary>
        public void PanelBackMirrored(string mat, float x0, float x1, float y0, float y1, float z)
        {
            int i = _uvs.Count;
            PanelBack(mat, x0, x1, y0, y1, z);
            for (int k = 0; k < 4; k++) _uvs[i + k] = new Vector2(1f - _uvs[i + k].x, _uvs[i + k].y);
        }

        /// <summary>A panel on a plane of constant x. facingPlusX picks which way it looks.</summary>
        public void PanelSide(string mat, float x, float z0, float z1, float y0, float y1, bool facingPlusX, float uMax = 1f, float vMax = 1f)
        {
            if (facingPlusX) Panel(mat, new Vector3(x, y0, z0), new Vector3(x, y0, z1), new Vector3(x, y1, z1), new Vector3(x, y1, z0), uMax, vMax);
            else Panel(mat, new Vector3(x, y0, z1), new Vector3(x, y0, z0), new Vector3(x, y1, z0), new Vector3(x, y1, z1), uMax, vMax);
        }

        /// <summary>A box given by centre x, base y, centre z and its size.</summary>
        public void BoxAt(string mat, float cx, float baseY, float cz, float sx, float sy, float sz)
        {
            Box(mat, new Vector3(cx - sx * 0.5f, baseY, cz - sz * 0.5f), new Vector3(cx + sx * 0.5f, baseY + sy, cz + sz * 0.5f));
        }

        /// <summary>An upright prism, the grey-box stand-in for anything round.</summary>
        public void Prism(string mat, Vector3 baseCentre, float radius, float height, int sides = 6, float topRadius = -1)
        {
            if (topRadius < 0) topRadius = radius;
            var top = baseCentre + Vector3.up * height;
            for (int i = 0; i < sides; i++)
            {
                float a0 = i * Mathf.PI * 2f / sides, a1 = (i + 1) * Mathf.PI * 2f / sides;
                var d0 = new Vector3(Mathf.Cos(a0), 0, Mathf.Sin(a0));
                var d1 = new Vector3(Mathf.Cos(a1), 0, Mathf.Sin(a1));
                QuadFacing(mat, baseCentre + d0 * radius, top + d0 * topRadius, top + d1 * topRadius, baseCentre + d1 * radius, d0 + d1);
                TriFacing(mat, top, top + d0 * topRadius, top + d1 * topRadius, Vector3.up);
            }
        }

        /// <summary>A round pipe between two points, open-ended, for ducts and flues that do not run straight up.</summary>
        public void Pipe(string mat, Vector3 from, Vector3 to, float radius, int sides = 8)
        {
            var dir = to - from;
            if (dir.sqrMagnitude < 1e-8f) return;
            dir.Normalize();
            var up = Mathf.Abs(dir.y) > 0.9f ? Vector3.right : Vector3.up;
            var side = Vector3.Cross(up, dir).normalized;
            up = Vector3.Cross(dir, side).normalized;
            for (int i = 0; i < sides; i++)
            {
                float a0 = i * Mathf.PI * 2f / sides, a1 = (i + 1) * Mathf.PI * 2f / sides;
                var d0 = side * Mathf.Cos(a0) + up * Mathf.Sin(a0);
                var d1 = side * Mathf.Cos(a1) + up * Mathf.Sin(a1);
                QuadFacing(mat, from + d0 * radius, to + d0 * radius, to + d1 * radius, from + d1 * radius, d0 + d1);
            }
        }

        /// <summary>A square bar between two points, for arms, wires and branches.</summary>
        public void Beam(string mat, Vector3 from, Vector3 to, float thickness, float endThickness = -1)
        {
            if (endThickness < 0) endThickness = thickness;
            var dir = to - from;
            if (dir.sqrMagnitude < 1e-8f) return;
            dir.Normalize();
            var up = Mathf.Abs(dir.y) > 0.9f ? Vector3.right : Vector3.up;
            var side = Vector3.Cross(up, dir).normalized;
            up = Vector3.Cross(dir, side).normalized;
            float h0 = thickness * 0.5f, h1 = endThickness * 0.5f;
            Vector3 a0 = from - side * h0 - up * h0, a1 = from + side * h0 - up * h0, a2 = from + side * h0 + up * h0, a3 = from - side * h0 + up * h0;
            Vector3 b0 = to - side * h1 - up * h1, b1 = to + side * h1 - up * h1, b2 = to + side * h1 + up * h1, b3 = to - side * h1 + up * h1;
            QuadFacing(mat, a0, a1, b1, b0, -up);
            QuadFacing(mat, a2, a3, b3, b2, up);
            QuadFacing(mat, a1, a2, b2, b1, side);
            QuadFacing(mat, a3, a0, b0, b3, -side);
            QuadFacing(mat, a0, a1, a2, a3, -dir);
            QuadFacing(mat, b0, b1, b2, b3, dir);
        }

        /// <summary>World-space ground and what lies on it: at build time it is cut fine and laid over the terrain.</summary>
        public bool Ground;

        /// <summary>Every material so far gets the suffix: a whole piece moved onto its far-landmark variants.</summary>
        public void Suffix(string suffix)
        {
            for (int i = 0; i < _order.Count; i++)
            {
                var key = _order[i];
                if (key.EndsWith(suffix)) continue;
                var tris = _subs[key];
                _subs.Remove(key);
                var to = key + suffix;
                if (_subs.ContainsKey(to)) { _subs[to].AddRange(tris); _order.RemoveAt(i); i--; continue; }
                _subs[to] = tris;
                _order[i] = to;
            }
        }
        /// <summary>Longest edge left in ground meshes, so a slope bends smoothly under them.</summary>
        const float GroundEdge = 14f;

        /// <summary>Splits long triangles and lifts every corner to the terrain. Vertical faces shear, which suits fences and kerbs.</summary>
        void LayOnTerrain()
        {
            if (TownTerrain.Flat) return;
            float limit = GroundEdge * GroundEdge;
            foreach (var key in _order)
            {
                var tris = _subs[key];
                for (int t = 0; t < tris.Count; t += 3)
                {
                    // Split the longest edge (measured on the plan) until none is too long. The new triangle goes on the end.
                    while (true)
                    {
                        int a = tris[t], b = tris[t + 1], c = tris[t + 2];
                        Vector3 pa = _verts[a], pb = _verts[b], pc = _verts[c];
                        float ab = Flat2(pa, pb), bc = Flat2(pb, pc), ca = Flat2(pc, pa);
                        float longest = Mathf.Max(ab, Mathf.Max(bc, ca));
                        if (longest <= limit) break;
                        int i0, i1, i2;                 // the long edge is i0 to i1
                        if (ab >= bc && ab >= ca) { i0 = a; i1 = b; i2 = c; }
                        else if (bc >= ca) { i0 = b; i1 = c; i2 = a; }
                        else { i0 = c; i1 = a; i2 = b; }
                        int m = _verts.Count;
                        _verts.Add((_verts[i0] + _verts[i1]) * 0.5f);
                        _normals.Add(_normals[i0]);
                        _uvs.Add((_uvs[i0] + _uvs[i1]) * 0.5f);
                        tris[t] = i0; tris[t + 1] = m; tris[t + 2] = i2;
                        tris.Add(m); tris.Add(i1); tris.Add(i2);
                    }
                }
            }
            for (int i = 0; i < _verts.Count; i++)
            {
                var v = _verts[i];
                v.y += TownTerrain.Height(v.x, v.z);
                _verts[i] = v;
            }
        }

        static float Flat2(Vector3 a, Vector3 b) { float dx = a.x - b.x, dz = a.z - b.z; return dx * dx + dz * dz; }

        /// <summary>
        /// Tangents that follow the planar UVs, for the normal and height maps of Town/Surface: U runs along the
        /// tangent and V along the bitangent, on whichever plane PlanarUv picked for the face.
        /// </summary>
        List<Vector4> Tangents()
        {
            var tangents = new List<Vector4>(_normals.Count);
            for (int i = 0; i < _normals.Count; i++)
            {
                var n = _normals[i];
                float ax = Mathf.Abs(n.x), ay = Mathf.Abs(n.y), az = Mathf.Abs(n.z);
                Vector3 u, v;
                if (ay >= ax && ay >= az) { u = Vector3.right; v = Vector3.forward; }
                else if (ax >= az) { u = Vector3.forward; v = Vector3.up; }
                else { u = Vector3.right; v = Vector3.up; }
                var t = (u - n * Vector3.Dot(n, u)).normalized;
                float w = Vector3.Dot(Vector3.Cross(n, t), v) < 0f ? -1f : 1f;
                tangents.Add(new Vector4(t.x, t.y, t.z, w));
            }
            return tangents;
        }

        public Mesh Build(string name, out string[] materials)
        {
            if (Ground) LayOnTerrain();
            var mesh = new Mesh { name = name };
            if (_verts.Count > 65000) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(_verts);
            mesh.SetNormals(_normals);
            mesh.SetUVs(0, _uvs);
            mesh.SetTangents(Tangents());
            mesh.subMeshCount = _order.Count;
            for (int i = 0; i < _order.Count; i++) mesh.SetTriangles(_subs[_order[i]], i, false);
            mesh.RecalculateBounds();
            materials = _order.ToArray();
            return mesh;
        }

        /// <summary>Makes a child object carrying the mesh, with one material per submesh.</summary>
        public GameObject ToObject(string name, Transform parent, TownPalette palette, bool collider)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            if (IsEmpty) return go;
            string[] mats;
            var mesh = Build(name, out mats);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            var shared = new Material[mats.Length];
            for (int i = 0; i < mats.Length; i++) shared[i] = palette.Get(mats[i]);
            renderer.sharedMaterials = shared;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            if (collider) go.AddComponent<MeshCollider>().sharedMesh = mesh;
            return go;
        }
    }
}
