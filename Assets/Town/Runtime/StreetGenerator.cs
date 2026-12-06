using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace NovemberForever.Town
{
    /// <summary>
    /// Turns a TownLayout into a walkable street under one root: ground, buildings, street furniture,
    /// named anchors and a NavMesh. Everything is positioned in the root's local space.
    /// Same layout and seed always give the same street.
    /// </summary>
    public sealed class StreetGenerator
    {
        static readonly string[] FillerSigns =
        {
            "FOR LEASE", "PAWN", "TV REPAIR", "FOR LEASE", "BARBER", "TAX SERVICE", "DISCOUNT", "CHECKS CASHED", "FOR LEASE", "SHOE REPAIR", "CLOSED",
        };
        static readonly string[] SignMats = { "sign_white", "sign_white", "sign_red", "sign_green" };

        readonly TownLayout _l;
        readonly Transform _root;
        readonly TownKit _kit;
        readonly TownPalette _pal;
        readonly System.Random _rng;
        readonly float _rh, _sw, _curb, _hl, _ext;
        readonly MeshBuilder _backdrop = new MeshBuilder(), _lots = new MeshBuilder(), _wires = new MeshBuilder();
        readonly Dictionary<Color, Material> _signMats = new Dictionary<Color, Material>();
        readonly List<Vector2> _curbUsed = new List<Vector2>();   // x, side sign
        Transform _hubs, _facades, _props, _anchors, _blockers;
        Font _font;

        StreetGenerator(TownLayout layout, Transform root, TownKit kit)
        {
            _l = layout; _root = root; _kit = kit;
            _pal = new TownPalette(kit);
            _rng = new System.Random(layout.Seed);
            _rh = layout.Street.RoadHalfWidth; _sw = layout.Street.SidewalkWidth; _curb = layout.Street.CurbHeight;
            _hl = layout.HalfLength; _ext = Mathf.Max(0, layout.Street.Overrun);
        }

        /// <summary>Builds the street under root, replacing whatever was generated before. Returns the anchors root.</summary>
        public static TownAnchors Build(TownLayout layout, Transform root, TownKit kit, bool navMesh)
        {
            return new StreetGenerator(layout, root, kit).Run(navMesh);
        }

        public static void Clear(Transform root)
        {
            for (int i = root.childCount - 1; i >= 0; i--)
            {
                var child = root.GetChild(i).gameObject;
                if (child.GetComponent<Light>() != null) continue;      // the atmosphere's sun
                child.transform.SetParent(null, false);
                if (Application.isPlaying) Object.Destroy(child); else Object.DestroyImmediate(child);
            }
        }

        TownAnchors Run(bool navMesh)
        {
            Clear(_root);
            var ground = Container("Ground", false);
            var lots = Container("Lots", true);
            _hubs = Container("Hubs", false);
            _facades = Container("Facades", true);
            _blockers = Container("Blockers", true);
            _props = Container("Props", true);
            var backdrop = Container("Backdrop", true);
            _anchors = Container("TownAnchors", false);
            var anchors = _anchors.gameObject.AddComponent<TownAnchors>();

            Ground(ground);
            Frontage("north");
            Frontage("south");
            Spots();
            Furniture();
            Ends();
            DataAnchors();

            _lots.ToObject("LotGround", lots, _pal, true);
            _backdrop.ToObject("FarBuildings", backdrop, _pal, false);
            _wires.ToObject("Wires", backdrop, _pal, false);

            if (navMesh)
            {
                var surface = _root.GetComponent<NavMeshSurface>();
                if (surface == null) surface = _root.gameObject.AddComponent<NavMeshSurface>();
                surface.collectObjects = CollectObjects.Children;
                surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
                surface.layerMask = ~0;
                Physics.SyncTransforms();
                surface.BuildNavMesh();
            }
            return anchors;
        }

        Transform Container(string name, bool notWalkable)
        {
            var go = new GameObject(name);
            go.transform.SetParent(_root, false);
            if (notWalkable)
            {
                var mod = go.AddComponent<NavMeshModifier>();
                mod.overrideArea = true;
                mod.area = 1;                       // built-in "Not Walkable"
                mod.applyToChildren = true;
            }
            return go.transform;
        }

        // ---- Ground ----

        void Ground(Transform parent)
        {
            float far = _hl + _ext;
            var street = new MeshBuilder();
            var paint = new MeshBuilder();
            foreach (var mb in new[] { street, _lots })
            {
                bool near = mb == street;
                var spans = near ? new[] { new Vector2(-_hl, _hl) } : new[] { new Vector2(-far, -_hl), new Vector2(_hl, far) };
                foreach (var span in spans)
                {
                    if (span.y - span.x < 0.01f) continue;
                    mb.Box("asphalt", new Vector3(span.x, -0.5f, -_rh), new Vector3(span.y, 0, _rh));
                    foreach (float s in new[] { 1f, -1f })
                    {
                        mb.Box("curb", new Vector3(span.x, -0.5f, s * _rh), new Vector3(span.y, _curb, s * (_rh + 0.2f)));
                        mb.Box("concrete", new Vector3(span.x, -0.5f, s * (_rh + 0.2f)), new Vector3(span.y, _curb, s * (_rh + _sw)));
                    }
                }
            }
            // Lot ground behind the sidewalks. It is left out under rooms you can enter, so their
            // floors are the only surface there and bake as walkable.
            foreach (string side in new[] { "north", "south" })
            {
                float s = _l.SideSign(side), front = _rh + _sw, back = front + 70f, x = -far;
                var rooms = new List<PlaceSpec>();
                foreach (var p in _l.Places) if (p.Kind != "spot" && p.Enterable && p.Side == side) rooms.Add(p);
                rooms.Sort((a, b) => a.X.CompareTo(b.X));
                foreach (var p in rooms)
                {
                    float x0 = p.X - p.Width * 0.5f, x1 = p.X + p.Width * 0.5f;
                    _lots.Box("ground", new Vector3(x, -0.5f, s * front), new Vector3(x0, _curb - 0.03f, s * back));
                    _lots.Box("ground", new Vector3(x0, -0.5f, s * (front + p.Depth)), new Vector3(x1, _curb - 0.03f, s * back));
                    x = x1;
                }
                _lots.Box("ground", new Vector3(x, -0.5f, s * front), new Vector3(far, _curb - 0.03f, s * back));
            }

            // Centre dashes, and one crosswalk at the middle of the street.
            for (float x = -far; x < far; x += 9f)
            {
                if (x > -6f && x < 3f) continue;
                Flat(paint, x, x + 3f, -0.06f, 0.06f);
            }
            for (float z = -_rh + 0.35f; z + 0.45f < _rh; z += 0.9f) Flat(paint, -1.5f, 1.5f, z, z + 0.45f);

            GroundDetail(paint);
            street.ToObject("Street", parent, _pal, true);
            paint.ToObject("RoadPaint", parent, _pal, false);
        }

        /// <summary>Flat detail on the walkable stretch: road repairs, manholes, drains and fallen leaves.</summary>
        void GroundDetail(MeshBuilder mb)
        {
            var rng = new System.Random(_l.Seed * 7 + 3);
            for (float x = -_hl + 6f; x < _hl - 8f; x += 11f + (float)rng.NextDouble() * 16f)
            {
                float w = 1.5f + (float)rng.NextDouble() * 4f, d = 0.8f + (float)rng.NextDouble() * 1.8f;
                float z = ((float)rng.NextDouble() - 0.5f) * (_rh * 2f - d - 0.6f);
                Flat(mb, x, x + w, z - d * 0.5f, z + d * 0.5f, "asphalt_patch", 0.006f);
            }
            for (float x = -_hl + 19f; x < _hl; x += 47f)
                mb.Prism("metal_dark", new Vector3(x, 0.002f, (rng.Next(2) == 0 ? -1 : 1) * 1.6f), 0.42f, 0.008f, 10);
            for (float x = -_hl + 12f; x < _hl; x += 38f)
                foreach (float s in new[] { 1f, -1f })
                    Flat(mb, x, x + 0.7f, s * (_rh - 0.42f) - 0.2f, s * (_rh - 0.42f) + 0.2f, "metal_dark", 0.008f);

            // Leaves gather in the gutters and along the foot of the buildings.
            for (int i = 0; i < 900; i++)
            {
                float x = ((float)rng.NextDouble() * 2f - 1f) * _hl;
                float side = rng.Next(2) == 0 ? -1f : 1f;
                double where = rng.NextDouble();
                float y, z;
                if (where < 0.45) { z = side * (_rh - 0.05f - Mathf.Pow((float)rng.NextDouble(), 2f) * 0.9f); y = 0.014f; }
                else if (where < 0.85) { z = side * (_rh + _sw - 0.05f - Mathf.Pow((float)rng.NextDouble(), 2f) * 1.0f); y = _curb + 0.006f; }
                else { z = side * (_rh + 0.25f + (float)rng.NextDouble() * (_sw - 0.3f)); y = _curb + 0.006f; }
                float size = 0.05f + (float)rng.NextDouble() * 0.06f, a = (float)rng.NextDouble() * Mathf.PI;
                var u = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * size;
                var w2 = new Vector3(-u.z, 0, u.x) * 0.7f;
                var c = new Vector3(x, y, z);
                mb.QuadFacing(rng.Next(3) == 0 ? "leaf_dark" : "leaf", c - u - w2, c - u + w2, c + u + w2, c + u - w2, Vector3.up);
            }
        }

        static void Flat(MeshBuilder mb, float x0, float x1, float z0, float z1, string mat = "road_line", float y = 0.012f)
        {
            mb.Quad(mat, new Vector3(x0, y, z0), new Vector3(x0, y, z1), new Vector3(x1, y, z1), new Vector3(x1, y, z0));
        }

        // ---- Buildings ----

        void Frontage(string side)
        {
            float far = _hl + _ext;
            var places = new List<PlaceSpec>();
            foreach (var p in _l.Places) if (p.Kind != "spot" && p.Side == side) places.Add(p);
            places.Sort((a, b) => (a.X - a.Width * 0.5f).CompareTo(b.X - b.Width * 0.5f));

            float cursor = -far;
            foreach (var p in places)
            {
                float x0 = p.X - p.Width * 0.5f, x1 = p.X + p.Width * 0.5f;
                if (x0 < cursor - 0.01f)
                {
                    Debug.LogWarning("Town: place '" + p.Id + "' overlaps its neighbour on the " + side + " side and was skipped.");
                    continue;
                }
                Fill(side, cursor, x0);
                Place(p);
                cursor = x1;
            }
            Fill(side, cursor, far);
        }

        void Place(PlaceSpec p)
        {
            float sign = _l.SideSign(p.Side);
            var plan = new BuildingPlan
            {
                Id = p.Id, Width = p.Width, Depth = p.Depth, Height = p.Height, Style = p.Style ?? "shop",
                Enterable = p.Enterable, Interior = p.Interior ?? "empty", Awning = p.Awning, Curb = _curb,
                Wall = !string.IsNullOrEmpty(p.Wall) ? p.Wall : PickWall(p.Style == "house"),
                SignMat = SignMats[Mathf.Abs(StableHash(p.Id)) % SignMats.Length],
            };
            if (p.Sign == "auto") plan.Sign = (p.Name ?? p.Id ?? "").ToUpperInvariant();
            else if (!string.IsNullOrEmpty(p.Sign)) plan.Sign = p.Sign;
            // Doors are given east-positive in the file. A north-side building is turned round, so flip them.
            plan.Doors.Add((_l.DoorX(p) - p.X) * -sign);
            plan.DoorAnchors.Add(p.Id + "_door");
            foreach (var d in p.Doors)
            {
                plan.Doors.Add(d.Offset * -sign);
                plan.DoorAnchors.Add(d.Anchor);
            }
            Building(plan, p.X, p.Side, true, true);
        }

        void Fill(string side, float g0, float g1)
        {
            float sign = _l.SideSign(side), front = _l.FrontZ(side);
            var f = _l.Fill;
            float x = g0;
            while (g1 - x > 0.05f)
            {
                float rem = g1 - x;
                bool near = x < _hl + 14f && x + f.MaxLot > -_hl - 14f;
                if (!f.Enabled || rem < f.MinLot) { Fence(x, g1, front, sign); break; }
                double roll = _rng.NextDouble();
                if (roll < f.AlleyChance && rem > f.MinLot + 4f)
                {
                    float w = 2.4f + (float)_rng.NextDouble() * 1.6f;
                    Fence(x, x + w, front, sign);
                    x += w;
                    continue;
                }
                if (roll < f.AlleyChance + f.VacantChance && rem > f.MinLot + 12f)
                {
                    float w = 9f + (float)_rng.NextDouble() * 4f;
                    Fence(x, x + w, front, sign);
                    Prop("tree", new Vector3(x + w * 0.5f, _curb - 0.03f, front + sign * (3f + (float)_rng.NextDouble() * 4f)), (float)_rng.NextDouble() * 360f, null, false);
                    x += w;
                    continue;
                }
                float lot = Mathf.Lerp(f.MinLot, f.MaxLot, (float)_rng.NextDouble());
                if (rem - lot < f.MinLot) lot = rem <= f.MaxLot + 3f ? rem : rem * 0.5f;
                bool inside = Mathf.Abs(x + lot * 0.5f) < _hl;
                bool house = _rng.NextDouble() < (inside ? f.HouseShare : 0.8f);
                var plan = new BuildingPlan { Curb = _curb, Style = house ? "house" : "shop", Wall = PickWall(house) };
                if (house)
                {
                    float yard = lot > 9f ? 1.1f : 0f;
                    plan.Width = lot - yard * 2f;
                    plan.Depth = 9f + (float)_rng.NextDouble() * 3f;
                    plan.Height = 5.4f + (float)_rng.NextDouble() * 1.0f;
                    plan.Doors.Add((_rng.Next(2) == 0 ? -1 : 1) * plan.Width * 0.22f);
                    if (yard > 0) { Fence(x, x + yard, front, sign); Fence(x + lot - yard, x + lot, front, sign); }
                }
                else
                {
                    int storeys = _rng.NextDouble() < 0.18 ? 1 : (_rng.NextDouble() < 0.6 ? 2 : 3);
                    plan.Width = lot;
                    plan.Depth = 9f + (float)_rng.NextDouble() * 4f;
                    plan.Height = storeys * 3.1f + 0.4f + (float)_rng.NextDouble() * 0.6f;
                    plan.Doors.Add(((float)_rng.NextDouble() - 0.5f) * lot * 0.6f);
                    if (_rng.NextDouble() < 0.35) plan.Awning = TownPalette.Awnings[_rng.Next(TownPalette.Awnings.Length)];
                    if (_rng.NextDouble() < 0.6)
                    {
                        plan.Sign = FillerSigns[_rng.Next(FillerSigns.Length)];
                        plan.SignMat = SignMats[_rng.Next(SignMats.Length)];
                        plan.Vacant = plan.Sign == "FOR LEASE" || plan.Sign == "CLOSED";
                    }
                }
                Building(plan, x + lot * 0.5f, side, near, false);
                x += lot;
            }
        }

        string PickWall(bool house)
        {
            var set = house ? TownPalette.SidingWalls : TownPalette.BrickWalls;
            return set[_rng.Next(set.Length)];
        }

        /// <summary>Closes a stretch of frontage so nobody wanders behind the buildings.</summary>
        void Fence(float x0, float x1, float front, float sign)
        {
            if (x1 - x0 < 0.05f) return;
            float z = front + sign * 0.6f;
            _lots.Box("fence", new Vector3(x0, _curb - 0.03f, z - 0.04f), new Vector3(x1, _curb + 1.8f, z + 0.04f));
        }

        void Building(BuildingPlan plan, float x, string side, bool near, bool named)
        {
            float sign = _l.SideSign(side);
            var pos = new Vector3(x, _curb, _l.FrontZ(side));
            var rot = Quaternion.Euler(0, sign > 0 ? 180f : 0f, 0);
            var anchors = new List<LocalAnchor>();
            var signs = new List<SignLabel>();
            string name = named ? "Place_" + plan.Id : "Lot_" + side[0] + Mathf.RoundToInt(x);

            var prefab = named && _kit != null ? _kit.Piece("place:" + plan.Id) : null;
            if (prefab != null)
            {
                var made = Object.Instantiate(prefab, _hubs);
                made.name = name;
                made.transform.localPosition = pos;
                made.transform.localRotation = rot;
                foreach (var t in made.GetComponentsInChildren<Transform>())
                {
                    if (t.name == "anchor") Anchor(plan.Id, _root.InverseTransformPoint(t.position), Quaternion.Inverse(_root.rotation) * t.rotation);
                    else if (t.name.StartsWith("anchor_")) Anchor(plan.Id + "_" + t.name.Substring(7), _root.InverseTransformPoint(t.position), Quaternion.Inverse(_root.rotation) * t.rotation);
                }
                return;
            }

            if (!near)
            {
                _backdrop.Matrix = Matrix4x4.TRS(pos, rot, Vector3.one);
                BuildingBuilder.Build(_backdrop, plan, _rng, anchors, signs);
                _backdrop.Matrix = Matrix4x4.identity;
                return;
            }

            var mb = new MeshBuilder();
            BuildingBuilder.Build(mb, plan, _rng, anchors, signs);
            var go = mb.ToObject(name, plan.Enterable ? _hubs : _facades, _pal, plan.Enterable);
            go.transform.localPosition = pos;
            go.transform.localRotation = rot;
            if (!plan.Enterable)
            {
                var box = go.AddComponent<BoxCollider>();
                box.center = new Vector3(0, plan.Height * 0.5f, -plan.Depth * 0.5f);
                box.size = new Vector3(plan.Width, plan.Height, plan.Depth);
            }
            else
            {
                // A solid cap over the room, so the roof never bakes as a walkable island.
                float groundH = plan.Height / (1.13f + (Mathf.Max(1, Mathf.RoundToInt(plan.Height / 3.1f)) - 1)) * 1.13f;
                var cap = new GameObject(name + "_Cap");
                cap.transform.SetParent(_blockers, false);
                cap.transform.localPosition = pos;
                cap.transform.localRotation = rot;
                var box = cap.AddComponent<BoxCollider>();
                float top = plan.Height + 1.5f;
                box.center = new Vector3(0, (groundH + top) * 0.5f, -plan.Depth * 0.5f);
                box.size = new Vector3(plan.Width + 0.8f, top - groundH, plan.Depth + 0.8f);
            }
            foreach (var s in signs) Sign(go.transform, s);
            foreach (var a in anchors) Anchor(a.Name, pos + rot * a.Position, rot * Quaternion.Euler(0, a.Yaw, 0));
        }

        void Sign(Transform parent, SignLabel label)
        {
            if (_font == null) _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_font == null) return;
            Material mat;
            if (!_signMats.TryGetValue(label.Color, out mat))
            {
                if (_kit != null && _kit.SignTextMaterial != null) mat = new Material(_kit.SignTextMaterial);
                else
                {
                    var shader = Shader.Find("Town/SignText");
                    mat = shader != null ? new Material(shader) : new Material(_font.material);
                }
                mat.hideFlags = HideFlags.DontSave;
                mat.mainTexture = _font.material.mainTexture;
                mat.color = label.Color;
                _signMats[label.Color] = mat;
            }
            var go = new GameObject("Sign");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = label.Position;
            go.transform.localRotation = Quaternion.Euler(0, 180f, 0);
            var text = go.AddComponent<TextMesh>();
            text.font = _font;
            text.fontSize = 64;
            text.fontStyle = FontStyle.Bold;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.text = label.Text;
            float size = label.Height / 6.4f * 1.25f;
            float estimate = label.Text.Length * label.Height * 0.72f;
            if (estimate > label.MaxWidth) size *= label.MaxWidth / estimate;
            text.characterSize = size;
            go.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        // ---- Sidewalk places ----

        void Spots()
        {
            foreach (var p in _l.Places)
            {
                if (p.Kind != "spot") continue;
                float sign = _l.SideSign(p.Side);
                var facing = Quaternion.Euler(0, sign > 0 ? 180f : 0f, 0);      // toward the road
                if (p.Prop == "bench")
                {
                    Prop("bench", new Vector3(p.X, _curb, _l.FrontZ(p.Side) - sign * 0.32f), sign > 0 ? 180f : 0f, null, true);
                    Anchor(p.Id, new Vector3(p.X, _curb, _l.FrontZ(p.Side) - sign * 1.1f), facing);
                }
                else if (p.Prop == "bus_shelter")
                {
                    float z = sign * (_rh + 0.2f + 0.85f);
                    Prop("bus_shelter", new Vector3(p.X, _curb, z), sign > 0 ? 0f : 180f, null, true);
                    Anchor(p.Id, new Vector3(p.X, _curb, z + sign * 1.5f), facing);
                    _curbUsed.Add(new Vector2(p.X, sign));
                    _curbUsed.Add(new Vector2(p.X - 1.5f, sign));
                    _curbUsed.Add(new Vector2(p.X + 1.5f, sign));
                }
                else Anchor(p.Id, _l.DoorPoint(p), facing);
            }
        }

        // ---- Street furniture ----

        void Furniture()
        {
            float far = _hl + _ext;
            var f = _l.Fill;
            float north = _l.FrontZ("north");

            if (f.Poles)
            {
                float z = _l.CurbZ("south");
                Vector3? last = null;
                for (float x = -far + 12f; x < far; x += 34f)
                {
                    var at = new Vector3(x, _curb, z);
                    Prop("pole", at, 0, null, Mathf.Abs(x) < _hl + 2f);
                    _curbUsed.Add(new Vector2(x, -1));
                    if (last.HasValue)
                    {
                        Wire(last.Value + new Vector3(0, 8.05f, -1.0f), at + new Vector3(0, 8.05f, -1.0f), 0.8f);
                        Wire(last.Value + new Vector3(0, 8.05f, 1.0f), at + new Vector3(0, 8.05f, 1.0f), 0.8f);
                        Wire(last.Value + new Vector3(0, 7.0f, 0.1f), at + new Vector3(0, 7.0f, 0.1f), 1.0f);
                    }
                    if (_rng.NextDouble() < 0.55)
                        Wire(at + new Vector3(0, 7.0f, 0.1f), new Vector3(x + ((float)_rng.NextDouble() - 0.5f) * 14f, 4.4f + (float)_rng.NextDouble(), north), 0.5f);
                    last = at;
                }
            }
            if (f.Streetlights)
            {
                for (float x = -far + 27f; x < far; x += 44f)
                {
                    Prop("streetlight", new Vector3(x, _curb, _l.CurbZ("north")), 180f, null, Mathf.Abs(x) < _hl + 2f);
                    _curbUsed.Add(new Vector2(x, 1));
                }
            }

            // Parked cars. Kept off the crosswalk and away from bus stops.
            if (f.Cars > 0)
            {
                float mean = 100f / f.Cars;
                foreach (float sign in new[] { 1f, -1f })
                {
                    float x = -_hl - 45f + (float)_rng.NextDouble() * mean;
                    while (x < _hl + 45f)
                    {
                        bool blocked = Mathf.Abs(x) < 6.5f;
                        foreach (var p in _l.Places)
                            if (p.Kind == "spot" && p.Prop == "bus_shelter" && _l.SideSign(p.Side) == sign && Mathf.Abs(p.X - x) < 9f) blocked = true;
                        if (!blocked)
                            Prop("car", new Vector3(x, 0, sign * (_rh - 1.02f)), (sign > 0 ? 180f : 0f) + ((float)_rng.NextDouble() - 0.5f) * 3f, null, Mathf.Abs(x) < _hl + 3f);
                        x += 6.2f + (float)_rng.NextDouble() * Mathf.Max(1f, mean * 2f - 12.4f);
                    }
                }
            }

            if (f.Clutter)
            {
                for (float x = -_hl + 9f; x < _hl; x += 27f)
                {
                    CurbProp("sign_post", x, 1f);
                    CurbProp("sign_post", x + 13f, -1f);
                }
                for (float x = -_hl + 31f; x < _hl; x += 73f) CurbProp("hydrant", x, x > 0 ? 1f : -1f);
                foreach (var p in _l.Places)
                {
                    if (p.Kind == "spot") continue;
                    float sign = _l.SideSign(p.Side);
                    if (p.Enterable || _rng.NextDouble() < 0.4) CurbProp("bin", _l.DoorX(p) + 1.8f, sign);
                    if (p.Style == "civic") CurbProp("mailbox", _l.DoorX(p) - 2.6f, sign);
                }
            }

            foreach (var p in _l.Props)
            {
                float sign = _l.SideSign(p.Side);
                if (p.Kind == "car") Prop("car", new Vector3(p.X, 0, sign * (_rh - 1.02f)), sign > 0 ? 180f : 0f, p.Color, true);
                else CurbProp(p.Kind, p.X, sign);
            }
        }

        void CurbProp(string kind, float x, float sign)
        {
            foreach (var used in _curbUsed)
                if (used.y == sign && Mathf.Abs(used.x - x) < 1.3f) return;
            _curbUsed.Add(new Vector2(x, sign));
            Prop(kind, new Vector3(x, _curb, sign * (_rh + 0.5f)), sign > 0 ? 180f : 0f, null, true);
        }

        GameObject Prop(string kind, Vector3 pos, float yaw, string color, bool collide)
        {
            GameObject go;
            var prefab = _kit != null ? _kit.Piece(kind) : null;
            if (prefab != null)
            {
                go = Object.Instantiate(prefab, _props);
                go.name = kind;
            }
            else
            {
                var mb = new MeshBuilder();
                if (!PropBuilder.Build(mb, kind, _rng, color))
                {
                    Debug.LogWarning("Town: unknown prop kind '" + kind + "'.");
                    return null;
                }
                bool meshCollider = collide && kind == "bus_shelter";
                go = mb.ToObject(kind, _props, _pal, meshCollider);
                if (collide && !meshCollider)
                {
                    var bounds = go.GetComponent<MeshFilter>().sharedMesh.bounds;
                    if (PropBuilder.IsThin(kind))
                    {
                        var capsule = go.AddComponent<CapsuleCollider>();
                        capsule.radius = 0.17f;
                        capsule.height = Mathf.Min(bounds.size.y, 4f);
                        capsule.center = new Vector3(0, capsule.height * 0.5f, 0);
                    }
                    else
                    {
                        var box = go.AddComponent<BoxCollider>();
                        box.center = bounds.center;
                        box.size = bounds.size;
                    }
                }
            }
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            return go;
        }

        void Wire(Vector3 a, Vector3 b, float sag)
        {
            const int steps = 6;
            var prev = a;
            for (int i = 1; i <= steps; i++)
            {
                float t = i / (float)steps;
                var p = Vector3.Lerp(a, b, t);
                p.y -= sag * 4f * t * (1f - t);
                _wires.Beam("wire", prev, p, 0.035f);
                prev = p;
            }
        }

        // ---- Ends and anchors ----

        void Ends()
        {
            if (!_l.Street.ClosedEnds) return;
            float halfWidth = _rh + _sw + 1.5f;
            foreach (float s in new[] { 1f, -1f })
            {
                var wall = new GameObject("EndWall");
                wall.transform.SetParent(_blockers, false);
                wall.transform.localPosition = new Vector3(s * (_hl + 0.25f), 2.5f, 0);
                wall.AddComponent<BoxCollider>().size = new Vector3(0.5f, 6f, halfWidth * 2f);
                if (_ext <= 3f) continue;
                float x = s * (_hl + 1.6f);
                foreach (float z in new[] { -2.6f, 0f, 2.6f }) Prop("barricade", new Vector3(x, 0, z), 90f, null, false);
                foreach (float side in new[] { 1f, -1f }) Prop("barricade", new Vector3(x, _curb, side * (_rh + _sw * 0.5f)), 90f, null, false);
            }
        }

        void DataAnchors()
        {
            foreach (var a in _l.Anchors)
            {
                if (string.IsNullOrEmpty(a.Id)) continue;
                var basePoint = new Vector3(0, _curb, 0);
                var place = string.IsNullOrEmpty(a.Place) ? null : _l.Place(a.Place);
                if (place != null) basePoint = _l.DoorPoint(place);
                Anchor(a.Id, basePoint + new Vector3(a.X, 0, a.Z), Quaternion.Euler(0, a.Facing, 0), true);
            }
        }

        void Anchor(string name, Vector3 localPos, Quaternion localRot, bool replace = false)
        {
            if (string.IsNullOrEmpty(name)) return;
            var existing = _anchors.Find(name);
            if (existing != null)
            {
                if (!replace) return;
                existing.localPosition = localPos;
                existing.localRotation = localRot;
                return;
            }
            var go = new GameObject(name);
            go.transform.SetParent(_anchors, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = localRot;
        }

        static int StableHash(string s)
        {
            unchecked
            {
                int h = 23;
                if (s != null) foreach (char c in s) h = h * 31 + c;
                return h;
            }
        }
    }
}
