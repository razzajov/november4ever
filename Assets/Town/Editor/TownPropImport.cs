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
        static readonly HashSet<string> YardVehicles = new HashSet<string> { "backhoe", "tow_truck", "box_truck", "cruiser", "camper", "utility_trailer", "boat_trailer", "forklift", "motorcycle" };

        static string PieceOf(string name)
        {
            int cut = name.LastIndexOf('_');
            int n;
            return cut > 0 && int.TryParse(name.Substring(cut + 1), out n) ? name.Substring(0, cut) : name;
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

            // First pass: import settings. Second pass builds from the reimported assets.
            foreach (string name in names)
            {
                var model = AssetImporter.GetAtPath(Folder + "/" + name + ".fbx") as ModelImporter;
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
                var tex = AssetImporter.GetAtPath(Folder + "/" + name + ".png") as TextureImporter;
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
                var source = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "/" + name + ".fbx");
                if (source == null) continue;
                string matPath = Folder + "/Materials/" + name + ".mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (mat == null)
                {
                    mat = new Material(kit.BaseMaterial != null ? kit.BaseMaterial : new Material(Shader.Find("Universal Render Pipeline/Simple Lit")));
                    AssetDatabase.CreateAsset(mat, matPath);
                }
                TownPalette.Flatten(mat);
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Folder + "/" + name + ".png");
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
