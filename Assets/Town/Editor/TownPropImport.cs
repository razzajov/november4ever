using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace NovemberForever.Town.Editor
{
    /// <summary>
    /// Turns the generated prop models in Assets/Town/Props (name.fbx + name.png, written by
    /// Tools/Town/props/finish_props.py) into prefabs and lists them in the town kit, so the generator
    /// uses them in place of its hand-built boxes. car_1 ... car_6 all become the piece "car".
    ///   Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.TownPropImport.ImportAll
    /// </summary>
    public static class TownPropImport
    {
        const string Folder = "Assets/Town/Props";
        const string KitPath = "Assets/Town/Resources/TownKit.asset";
        static readonly HashSet<string> Thin = new HashSet<string> { "tree", "payphone" };

        [MenuItem("November Forever/Town/Import Props")]
        public static void ImportAll()
        {
            int code = 1;
            try
            {
                int made = Run();
                Debug.Log("Town props: " + made + " prefabs in the kit.");
                code = 0;
            }
            catch (Exception e) { Debug.LogError("Town props: import failed. " + e); }
            if (Application.isBatchMode) EditorApplication.Exit(code);
        }

        /// <summary>A soft dark patch on the ground: there are no real shadows, and without one a car seems to float.</summary>
        static void GroundShadow(Transform root, Vector3 size)
        {
            const string path = Folder + "/Materials/car_shadow.mat", picture = Folder + "/car_shadow.png";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                var importer = AssetImporter.GetAtPath(picture) as TextureImporter;
                if (importer != null)
                {
                    importer.alphaIsTransparency = true;
                    importer.wrapMode = TextureWrapMode.Clamp;
                    importer.SaveAndReimport();
                }
                mat = new Material(Shader.Find("Town/Decal"));
                mat.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(picture));
                AssetDatabase.CreateAsset(mat, path);
            }
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "Shadow";
            UnityEngine.Object.DestroyImmediate(quad.GetComponent<Collider>());
            quad.transform.SetParent(root, false);
            quad.transform.localPosition = new Vector3(0, 0.03f, 0);
            quad.transform.localRotation = Quaternion.Euler(90f, 0, 0);
            quad.transform.localScale = new Vector3(size.x * 1.2f, size.z * 1.4f, 1f);
            var r = quad.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        /// <summary>The models built by Tools/Town/props/car_lowpoly.py: finer, with a far-away version and a ground shadow.</summary>
        static bool Vehicle(string name) { return PieceOf(name) == "car" || name == "bus" || YardVehicles.Contains(name); }

        /// <summary>The yard vehicles made the same way (2026-12-13): the yard kinds use these in place of their box-built stand-ins.</summary>
        static readonly HashSet<string> YardVehicles = new HashSet<string> { "backhoe", "tow_truck", "box_truck", "cruiser", "camper", "utility_trailer", "boat_trailer", "forklift", "motorcycle", "school_bus" };

        static string PieceOf(string name)
        {
            int cut = name.LastIndexOf('_');
            int n;
            return cut > 0 && int.TryParse(name.Substring(cut + 1), out n) ? name.Substring(0, cut) : name;
        }

        /// <summary>
        /// The four places a vehicle's tyres touch, from its mesh: the lowest points of its body, split into front and back
        /// along its length and left and right across it, each the lowest vertex of that corner at the mean place of the
        /// corner's lowest band. Stored on the prefab for SettleVehicles and Verify.
        /// </summary>
        static void Wheels(GameObject root, Transform model)
        {
            var pts = new List<Vector3>();
            foreach (var mf in model.GetComponentsInChildren<MeshFilter>())
            {
                if (mf.sharedMesh == null || mf.name.EndsWith("_LOD1")) continue;
                foreach (var v in mf.sharedMesh.vertices) pts.Add(root.transform.InverseTransformPoint(mf.transform.TransformPoint(v)));
            }
            if (pts.Count < 8) return;
            float minY = float.MaxValue, x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
            foreach (var p in pts) { minY = Mathf.Min(minY, p.y); x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); z0 = Mathf.Min(z0, p.z); z1 = Mathf.Max(z1, p.z); }
            bool longX = x1 - x0 >= z1 - z0;
            float cx = (x0 + x1) * 0.5f, cz = (z0 + z1) * 0.5f;
            var contacts = new Vector3[4];
            for (int q = 0; q < 4; q++)
            {
                float sa = q < 2 ? 1f : -1f, sb = q % 2 == 0 ? 1f : -1f;
                float lo = float.MaxValue; Vector3 sum = Vector3.zero; int n = 0;
                foreach (var p in pts)
                {
                    float a = longX ? p.x - cx : p.z - cz, b = longX ? p.z - cz : p.x - cx;
                    if (a * sa < 0f || b * sb < -0.02f) continue;
                    lo = Mathf.Min(lo, p.y);
                }
                foreach (var p in pts)
                {
                    float a = longX ? p.x - cx : p.z - cz, b = longX ? p.z - cz : p.x - cx;
                    if (a * sa < 0f || b * sb < -0.02f || p.y > lo + 0.06f) continue;
                    sum += p; n++;
                }
                contacts[q] = n > 0 ? new Vector3(sum.x / n, lo, sum.z / n) : new Vector3(cx, minY, cz);
            }
            root.AddComponent<TownWheels>().Contacts = contacts;
        }

        static int Run()
        {
            if (!AssetDatabase.IsValidFolder(Folder)) return 0;
            foreach (string sub in new[] { "Materials", "Prefabs" })
                if (!AssetDatabase.IsValidFolder(Folder + "/" + sub)) AssetDatabase.CreateFolder(Folder, sub);
            AssetDatabase.Refresh();
            var kit = AssetDatabase.LoadAssetAtPath<TownKit>(KitPath);
            if (kit == null) throw new Exception("No town kit at " + KitPath);

            var names = new List<string>();
            foreach (string file in Directory.GetFiles(Folder, "*.fbx")) names.Add(Path.GetFileNameWithoutExtension(file));
            names.Sort(StringComparer.Ordinal);
            // Each street car again in other paints (props/vehicle_paint.py car_paints: car_N_p1.png, car_N_p2.png), as cars
            // N+10 and N+20 of the same mesh, so no two alike need stand together (evaluations Q, S and T).
            var srcOf = new Dictionary<string, string>(); var pngOf = new Dictionary<string, string>();
            foreach (string nm in names.ToArray())
            {
                int num;
                if (!nm.StartsWith("car_") || !int.TryParse(nm.Substring(4), out num)) continue;
                for (int k = 1; k <= 2; k++)
                {
                    string png = Folder + "/" + nm + "_p" + k + ".png";
                    if (!File.Exists(png)) continue;
                    string v = "car_" + (num + 10 * k);
                    srcOf[v] = nm; pngOf[v] = png; names.Add(v);
                }
            }

            // First pass: import settings. Second pass builds from the reimported assets.
            foreach (string name in names)
            {
                var model = srcOf.ContainsKey(name) ? null : AssetImporter.GetAtPath(Folder + "/" + name + ".fbx") as ModelImporter;
                if (model != null)
                {
                    model.materialImportMode = ModelImporterMaterialImportMode.None;
                    model.importAnimation = false;
                    model.animationType = ModelImporterAnimationType.None;
                    model.bakeAxisConversion = true;
                    model.importCameras = false;
                    model.importLights = false;
                    model.isReadable = false;
                    model.SaveAndReimport();
                }
                var tex = AssetImporter.GetAtPath(pngOf.ContainsKey(name) ? pngOf[name] : Folder + "/" + name + ".png") as TextureImporter;
                if (tex != null)
                {
                    tex.maxTextureSize = Vehicle(name) ? 1024 : 512;
                    tex.wrapMode = TextureWrapMode.Clamp;
                    tex.filterMode = FilterMode.Bilinear;
                    tex.mipmapEnabled = true;
                    tex.SaveAndReimport();
                }
            }

            kit.Pieces.RemoveAll(p => p.Prefab == null || AssetDatabase.GetAssetPath(p.Prefab).StartsWith(Folder + "/Prefabs/"));
            int made = 0;
            foreach (string name in names)
            {
                var source = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "/" + (srcOf.ContainsKey(name) ? srcOf[name] : name) + ".fbx");
                if (source == null) continue;
                string matPath = Folder + "/Materials/" + name + ".mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (mat == null)
                {
                    mat = new Material(kit.BaseMaterial != null ? kit.BaseMaterial : new Material(Shader.Find("Universal Render Pipeline/Simple Lit")));
                    AssetDatabase.CreateAsset(mat, matPath);
                }
                TownPalette.Flatten(mat);
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(pngOf.ContainsKey(name) ? pngOf[name] : Folder + "/" + name + ".png");
                if (mat.HasProperty("_BaseMap")) { mat.SetTexture("_BaseMap", texture); mat.SetTextureScale("_BaseMap", Vector2.one); }
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", new Color(0.86f, 0.86f, 0.86f, 1f));
                EditorUtility.SetDirty(mat);

                var root = new GameObject(name);
                var model = (GameObject)PrefabUtility.InstantiatePrefab(source, root.transform);
                model.name = "Model";
                var bounds = new Bounds();
                bool any = false;
                foreach (var r in root.GetComponentsInChildren<Renderer>())
                {
                    var shared = new Material[r.sharedMaterials.Length];
                    for (int i = 0; i < shared.Length; i++) shared[i] = mat;
                    r.sharedMaterials = shared.Length > 0 ? shared : new[] { mat };
                    r.shadowCastingMode = ShadowCastingMode.Off;
                    r.receiveShadows = false;
                    if (any) bounds.Encapsulate(r.bounds); else { bounds = r.bounds; any = true; }
                }
                if (any && Vehicle(name)) GroundShadow(root.transform, bounds.size);
                // Cars carry a far-away version (name_LOD0 and name_LOD1 in the file): about 330 stand in town.
                var lods = root.GetComponentInChildren<LODGroup>();
                if (lods != null)
                {
                    var levels = lods.GetLODs();
                    if (levels.Length == 2)
                    {
                        levels[0].screenRelativeTransitionHeight = 0.12f;
                        levels[1].screenRelativeTransitionHeight = 0.004f;
                        lods.SetLODs(levels);
                    }
                    lods.fadeMode = LODFadeMode.None;
                    lods.RecalculateBounds();
                }
                if (any)
                {
                    // Feet on the ground, centred, whatever the file's own pivot was.
                    model.transform.position -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
                    if (Vehicle(name)) Wheels(root, model.transform);
                    var size = bounds.size;
                    if (Thin.Contains(PieceOf(name)))
                    {
                        var capsule = root.AddComponent<CapsuleCollider>();
                        capsule.radius = 0.22f;
                        capsule.height = Mathf.Min(size.y, 4f);
                        capsule.center = new Vector3(0, capsule.height * 0.5f, 0);
                    }
                    else
                    {
                        var box = root.AddComponent<BoxCollider>();
                        box.center = new Vector3(0, size.y * 0.5f, 0);
                        box.size = new Vector3(size.x * 0.92f, size.y, size.z * 0.92f);
                    }
                }
                var prefab = PrefabUtility.SaveAsPrefabAsset(root, Folder + "/Prefabs/" + name + ".prefab");
                UnityEngine.Object.DestroyImmediate(root);
                kit.Pieces.Add(new TownKit.PieceEntry { Id = PieceOf(name), Prefab = prefab });
                // A variant can also be asked for by its own name (recliner_2 for Walt's, not whichever recliner).
                if (PieceOf(name) != name) kit.Pieces.Add(new TownKit.PieceEntry { Id = name, Prefab = prefab });
                made++;
            }
            EditorUtility.SetDirty(kit);
            AssetDatabase.SaveAssets();
            return made;
        }
    }
}
