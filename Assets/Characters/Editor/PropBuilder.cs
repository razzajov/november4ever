// Builds hand props for locals (Walt's oxygen cart, Dolores) from Assets/Characters/Props/<Name>.fbx + <Name>.png.
// Menu: November Forever > Characters > Build Props.   Batch: -executeMethod NovemberForever.Characters.PropBuilder.BuildAll
//
// Each prop gets the same flat matte URP material as the locals and a small blob shadow, and is saved as a prefab at
// Assets/Characters/Props/Resources/Props/<name>.prefab, so the game loads it with Resources.Load("Props/<name>").
// A child named "Handle" (from the model) marks where a hand holds it. Props live outside Resources/Characters on purpose:
// the character check sheets treat every prefab there as a local with an Animator.
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace NovemberForever.Characters
{
    public static class PropBuilder
    {
        const string Props = "Assets/Characters/Props";
        const string Prefabs = Props + "/Resources/Props";
        const string Materials = "Assets/Characters/Materials";

        [MenuItem("November Forever/Characters/Build Props")]
        public static void BuildAll()
        {
            Directory.CreateDirectory(Prefabs);
            AssetDatabase.Refresh();
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { Props }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.EndsWith(".fbx")) BuildProp(path);
            }
            AssetDatabase.SaveAssets();
            RenderCheck("dolores", "walt");
            Debug.Log("[Props] build done");
        }

        static void BuildProp(string fbx)
        {
            var name = Path.GetFileNameWithoutExtension(fbx);
            var imp = (ModelImporter)AssetImporter.GetAtPath(fbx);
            imp.animationType = ModelImporterAnimationType.None;
            imp.importAnimation = false;
            imp.importBlendShapes = false;
            imp.importCameras = false;
            imp.importLights = false;
            imp.materialImportMode = ModelImporterMaterialImportMode.None;
            imp.SaveAndReimport();

            var texPath = $"{Props}/{name}.png";
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex != null)
            {
                var ti = (TextureImporter)AssetImporter.GetAtPath(texPath);
                if (ti.maxTextureSize != 256 || ti.mipmapEnabled)
                {
                    ti.maxTextureSize = 256;
                    ti.mipmapEnabled = false;
                    ti.filterMode = FilterMode.Bilinear;
                    ti.textureCompression = TextureImporterCompression.Uncompressed;
                    ti.SaveAndReimport();
                }
            }

            var matPath = $"{Materials}/Prop_{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
                AssetDatabase.CreateAsset(mat, matPath);
            }
            mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetColor("_SpecColor", Color.black);
            mat.SetFloat("_Smoothness", 0f);
            mat.DisableKeyword("_SPECULAR_COLOR");
            mat.SetFloat("_SpecularHighlights", 0f);
            EditorUtility.SetDirty(mat);

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(model);
            go.name = name.ToLowerInvariant();
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                r.sharedMaterials = Enumerable.Repeat(mat, Mathf.Max(1, r.sharedMaterials.Length)).ToArray();
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            AddBlobShadow(go.transform);
            var prefabPath = $"{Prefabs}/{name.ToLowerInvariant()}.prefab";
            PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            var handle = go.GetComponentsInChildren<Transform>().FirstOrDefault(t => t.name == "Handle");
            Debug.Log($"[Props] {name}: prefab {prefabPath}, texture={(tex ? tex.name : "none")}, handle={(handle ? handle.localPosition.ToString("F3") : "missing")}");
            Object.DestroyImmediate(go);
        }

        static void AddBlobShadow(Transform parent)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>($"{Materials}/BlobShadow.mat");
            if (mat == null) return;   // made by CharacterBuilder's Rebuild All
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.name = "BlobShadow";
            q.transform.SetParent(parent, false);
            q.transform.localPosition = new Vector3(0, 0.02f, 0);
            q.transform.localRotation = Quaternion.Euler(90, 0, 0);
            q.transform.localScale = new Vector3(0.4f, 0.4f, 1);
            var r = q.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        // Check image: the prop beside its owner at rest, front and 3/4, to Tools/Characters/out/preview/<prop>_check.png.
        static void RenderCheck(string prop, string owner)
        {
            var propPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{Prefabs}/{prop}.prefab");
            var ownerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Characters/Resources/Characters/{owner}.prefab");
            if (propPrefab == null) return;
            var outDir = "Tools/Characters/out/preview";
            Directory.CreateDirectory(outDir);
            UnityEditor.SceneManagement.EditorSceneManager.NewScene(
                UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.62f, 0.64f, 0.66f);
            var light = new GameObject("Sun").AddComponent<Light>();
            light.type = LightType.Directional; light.intensity = 0.45f; light.shadows = LightShadows.None;
            light.transform.rotation = Quaternion.Euler(55, 150, 0);
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            var floorMat = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
            floorMat.SetColor("_BaseColor", new Color(0.45f, 0.45f, 0.44f));
            floor.GetComponent<Renderer>().sharedMaterial = floorMat;

            var p = (GameObject)PrefabUtility.InstantiatePrefab(propPrefab);
            p.transform.position = new Vector3(-0.45f, 0, 0.1f);
            if (ownerPrefab != null)
            {
                // edit-mode renders draw skinned meshes unskinned, so draw a baked copy of the owner
                var o = (GameObject)PrefabUtility.InstantiatePrefab(ownerPrefab);
                foreach (var s in o.GetComponentsInChildren<SkinnedMeshRenderer>())
                {
                    var m = new Mesh();
                    s.BakeMesh(m);
                    var b = new GameObject("baked");
                    b.transform.SetPositionAndRotation(s.transform.position, s.transform.rotation);
                    b.AddComponent<MeshFilter>().sharedMesh = m;
                    b.AddComponent<MeshRenderer>().sharedMaterials = s.sharedMaterials;
                    s.enabled = false;
                }
            }

            var cam = new GameObject("Cam").AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.66f, 0.68f, 0.7f);
            cam.fieldOfView = 30;
            const int W = 512, H = 640;
            var rt = new RenderTexture(W, H, 24);
            cam.targetTexture = rt;
            var sheet = new Texture2D(W * 2, H, TextureFormat.RGB24, false);
            cam.Render();   // warm-up: the first batch-mode render can bind the wrong texture to a newly loaded material
            for (int v = 0; v < 2; v++)
            {
                float yaw = v == 0 ? 180f : 225f;
                var dir = Quaternion.Euler(8, yaw, 0) * Vector3.forward;
                cam.transform.position = new Vector3(-0.2f, 0.95f, 0) - dir * 4.2f;
                cam.transform.rotation = Quaternion.LookRotation(dir);
                cam.Render();
                RenderTexture.active = rt;
                sheet.ReadPixels(new Rect(0, 0, W, H), v * W, 0);
            }
            RenderTexture.active = null;
            sheet.Apply();
            var file = $"{outDir}/{prop}_check.png";
            File.WriteAllBytes(file, sheet.EncodeToPNG());
            Debug.Log($"[Props] check image {file}");
        }
    }
}
