// Builds everything a local needs from the files the asset pipeline exports into Assets/Characters/Models.
// Menu: November Forever > Characters > Rebuild All.   Batch: -executeMethod NovemberForever.Characters.CharacterBuilder.RebuildAll
//
// For each <Name>_rigged.fbx: Humanoid import (one shared 24-bone skeleton, no fingers), a flat matte URP material with
// the 256px texture, and a prefab at Assets/Characters/Resources/Characters/<name>.prefab (lowercase = the local's data id).
// Clips: any .fbx dropped into Assets/Characters/Animation/_Source (gitignored, raw library files) is imported as Humanoid
// and its clip is saved to Assets/Characters/Animation/Clips/<name>.anim. Humanoid clips play on every local.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace NovemberForever.Characters
{
    public static class CharacterBuilder
    {
        const string Root = "Assets/Characters";
        const string Models = Root + "/Models";
        const string Materials = Root + "/Materials";
        const string Prefabs = Root + "/Resources/Characters";
        const string ClipSource = Root + "/Animation/_Source";
        const string Clips = Root + "/Animation/Clips";
        const string ControllerPath = Root + "/Animation/Locals.controller";

        // clip file name (lowercase, no extension) -> loops?
        static readonly Dictionary<string, bool> Loops = new Dictionary<string, bool>
        {
            { "idle", true }, { "walk", true }, { "talk", true }, { "sit", true },
        };

        // Generic (Kimodo) clips trimmed to one seamless cycle: clip name -> first and last frame at 30 fps.
        // Every local shares Tyler_st's walk.bvh, so one window fits all. Measured with the pose difference
        // between frames (Tools/Characters/out/Tyler_st/motion_src/walk.bvh): a gait cycle is 31 frames.
        static readonly Dictionary<string, Vector2Int> WalkCycle = new Dictionary<string, Vector2Int>
        {
            { "walk", new Vector2Int(26, 57) },
        };

        [MenuItem("November Forever/Characters/Rebuild All")]
        public static void RebuildAll()
        {
            foreach (var d in new[] { Models, Materials, Prefabs, Clips })
                Directory.CreateDirectory(d);
            AssetDatabase.Refresh();
            ExtractClips();
            var controller = BuildController();
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { Models }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.EndsWith("_rigged.fbx")) BuildCharacter(path, controller);
                if (path.EndsWith("_anim.fbx")) BuildAnimatedCharacter(path);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[Characters] rebuild done");
        }

        // Check sheet: every local in every clip (plus rest pose), flat overcast light. Written to Tools/Characters/out/preview.
        [MenuItem("November Forever/Characters/Render Check Sheets")]
        public static void RenderCheckSheets()
        {
            var outDir = "Tools/Characters/out/preview";
            Directory.CreateDirectory(outDir);
            var scene = UnityEditor.SceneManagement.EditorSceneManager.NewScene(
                UnityEditor.SceneManagement.NewSceneSetup.EmptyScene, UnityEditor.SceneManagement.NewSceneMode.Single);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.62f, 0.64f, 0.66f);
            var lightGo = new GameObject("Sun");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional; light.intensity = 0.45f; light.color = new Color(0.9f, 0.92f, 0.95f);
            light.shadows = LightShadows.None;
            lightGo.transform.rotation = Quaternion.Euler(55, 150, 0);
            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            var floorMat = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
            floorMat.SetColor("_BaseColor", new Color(0.45f, 0.45f, 0.44f));
            floor.GetComponent<Renderer>().sharedMaterial = floorMat;
            var camGo = new GameObject("Cam");
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.66f, 0.68f, 0.7f);
            cam.fieldOfView = 30;
            const int W = 384, H = 576;
            var rt = new RenderTexture(W, H, 24);
            cam.targetTexture = rt;
            var clipNames = new[] { "rest", "idle", "walk", "talk", "sit" };
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { Prefabs }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                var sheet = new Texture2D(W * clipNames.Length, H * 2, TextureFormat.RGB24, false);
                for (int i = 0; i < clipNames.Length; i++)
                {
                    var animator = go.GetComponent<Animator>();
                    var clip = animator.runtimeAnimatorController.animationClips.FirstOrDefault(c => c.name == clipNames[i]);
                    if (clip != null)
                    {

                        var graph = UnityEngine.Playables.PlayableGraph.Create("check");
                        var output = UnityEngine.Animations.AnimationPlayableOutput.Create(graph, "out", animator);
                        var cp = UnityEngine.Animations.AnimationClipPlayable.Create(graph, clip);
                        output.SetSourcePlayable(cp);
                        cp.SetTime(clip.length * 0.4f);
                        graph.Evaluate(0f);
                        graph.Destroy();
                    }
                    go.transform.position = Vector3.zero; go.transform.rotation = Quaternion.identity;
                    // A manual Camera.Render in edit mode draws skinned meshes unskinned (bind pose stuck to the hips),
                    // so bake the posed mesh and draw that instead.
                    var baked = new List<GameObject>();
                    foreach (var s in go.GetComponentsInChildren<SkinnedMeshRenderer>())
                    {
                        var m = new Mesh();
                        s.BakeMesh(m);
                        var b = new GameObject("baked");
                        b.transform.SetPositionAndRotation(s.transform.position, s.transform.rotation);
                        // no scale on either side: the unscaled bake is already in metres (the FBX's 100x object scale is in the bones)
                        b.AddComponent<MeshFilter>().sharedMesh = m;
                        b.AddComponent<MeshRenderer>().sharedMaterials = s.sharedMaterials;
                        s.enabled = false;
                        baked.Add(b);
                    }
                    for (int v = 0; v < 2; v++)
                    {
                        float yaw = v == 0 ? 180f : 215f;   // front, then 3/4
                        var dir = Quaternion.Euler(8, yaw, 0) * Vector3.forward;
                        cam.transform.position = new Vector3(0, 0.95f, 0) - dir * 4.6f;
                        cam.transform.rotation = Quaternion.LookRotation(dir);
                        cam.Render();
                        RenderTexture.active = rt;
                        sheet.ReadPixels(new Rect(0, 0, W, H), i * W, (1 - v) * H);
                    }
                    foreach (var b in baked) Object.DestroyImmediate(b);
                }
                RenderTexture.active = null;
                sheet.Apply();
                var file = $"{outDir}/{prefab.name}_unity_check.png";
                File.WriteAllBytes(file, sheet.EncodeToPNG());
                Debug.Log($"[Characters] check sheet {file}");
                if (AnimationMode.InAnimationMode()) AnimationMode.StopAnimationMode();
                Object.DestroyImmediate(go);
            }
        }

        public static void RebuildAndCheck() { RebuildAll(); RenderCheckSheets(); }

        // ---------------------------------------------------------------- models
        // <Name>_anim.fbx: SkinTokens rig with its own Kimodo clips baked in by the pipeline (one take per clip).
        // Imported as Generic so the game plays exactly what the pipeline's motion sheet shows; every local gets the
        // same clip names and the same Animator parameters through its own controller.
        static void BuildAnimatedCharacter(string fbx)
        {
            var name = Path.GetFileNameWithoutExtension(fbx).Replace("_anim", "");
            var imp = (ModelImporter)AssetImporter.GetAtPath(fbx);
            imp.animationType = ModelImporterAnimationType.Generic;
            imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            imp.importAnimation = true;
            imp.animationCompression = ModelImporterAnimationCompression.KeyframeReduction;
            var defs = imp.defaultClipAnimations;
            foreach (var c in defs)
            {
                c.name = c.name.Contains("|") ? c.name.Substring(c.name.LastIndexOf('|') + 1) : c.name;
                c.name = c.name.ToLowerInvariant();
                c.loopTime = true;
                // Play only one clean gait cycle of the walk: the full 72-frame take ends mid-stride and
                // snapped back to frame 0 at every loop. Frames 26-57 meet within one frame's movement.
                if (WalkCycle.TryGetValue(c.name, out var cycle) && c.lastFrame >= cycle.y)
                {
                    c.firstFrame = cycle.x;
                    c.lastFrame = cycle.y;
                }
            }
            imp.clipAnimations = defs;
            FinishImport(imp);
            var clips = AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview__")).ToDictionary(c => c.name, c => c);
            var controller = BuildController($"{Root}/Animation/{name}.controller", n => clips.TryGetValue(n, out var c) ? c : null);
            FinishCharacter(fbx, name, controller);
            Debug.Log($"[Characters] {name}: generic rig, clips [{string.Join(", ", clips.Keys)}]");
        }

        static void BuildCharacter(string fbx, RuntimeAnimatorController controller)
        {
            var name = Path.GetFileNameWithoutExtension(fbx).Replace("_rigged", "");
            var imp = (ModelImporter)AssetImporter.GetAtPath(fbx);
            imp.animationType = ModelImporterAnimationType.Human;
            imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            imp.importAnimation = false;
            FinishImport(imp);
            FinishCharacter(fbx, name, controller);
        }

        static void FinishImport(ModelImporter imp)
        {
            imp.importBlendShapes = false;
            imp.importCameras = false;
            imp.importLights = false;
            imp.materialImportMode = ModelImporterMaterialImportMode.None;
            imp.optimizeGameObjects = false;
            imp.SaveAndReimport();
        }

        static void FinishCharacter(string fbx, string name, RuntimeAnimatorController controller)
        {
            var tex = FindTexture(name);
            if (tex != null)
            {
                var ti = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(tex));
                if (ti.maxTextureSize != 256 || ti.mipmapEnabled)
                {
                    ti.maxTextureSize = 256;
                    ti.mipmapEnabled = false;
                    ti.filterMode = FilterMode.Bilinear;
                    ti.textureCompression = TextureImporterCompression.Uncompressed;
                    ti.SaveAndReimport();
                }
            }

            var matPath = $"{Materials}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
                AssetDatabase.CreateAsset(mat, matPath);
            }
            mat.SetTexture("_BaseMap", tex);
            mat.SetColor("_BaseColor", Color.white);
            mat.SetColor("_SpecColor", Color.black);       // matte: no highlights
            mat.SetFloat("_Smoothness", 0f);
            mat.DisableKeyword("_SPECULAR_COLOR");
            mat.SetFloat("_SpecularHighlights", 0f);
            EditorUtility.SetDirty(mat);

            var model = AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(model);
            go.name = name;
            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                r.sharedMaterials = Enumerable.Repeat(mat, Mathf.Max(1, r.sharedMaterials.Length)).ToArray();
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;   // blob shadow instead
                if (r is SkinnedMeshRenderer s) s.updateWhenOffscreen = false;
            }
            var anim = go.GetComponent<Animator>();
            if (anim == null) anim = go.AddComponent<Animator>();
            anim.runtimeAnimatorController = controller;
            anim.applyRootMotion = false;
            anim.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            AddBlobShadow(go.transform);
            var prefabPath = $"{Prefabs}/{name.ToLowerInvariant()}.prefab";
            PrefabUtility.SaveAsPrefabAsset(go, prefabPath);
            Object.DestroyImmediate(go);
            var avatar = AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<Avatar>().FirstOrDefault();
            Debug.Log($"[Characters] {name}: prefab {prefabPath}, avatar valid={(avatar != null && avatar.isValid)} human={(avatar != null && avatar.isHuman)}, texture={(tex ? tex.name : "none")}");
        }

        static Texture2D FindTexture(string name)
        {
            foreach (var guid in AssetDatabase.FindAssets($"{name} t:Texture2D", new[] { Models }))
            {
                var p = AssetDatabase.GUIDToAssetPath(guid);
                var f = Path.GetFileNameWithoutExtension(p);
                if (f.EndsWith("_N") || f.EndsWith("_ORM")) continue;   // colour map only: flat 2008 shading
                return AssetDatabase.LoadAssetAtPath<Texture2D>(p);
            }
            return null;
        }

        static void AddBlobShadow(Transform parent)
        {
            var texPath = $"{Materials}/BlobShadow.png";
            if (!File.Exists(texPath))
            {
                const int n = 64;
                var t = new Texture2D(n, n, TextureFormat.RGBA32, false);
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        float d = Vector2.Distance(new Vector2(x, y), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                        t.SetPixel(x, y, new Color(0, 0, 0, Mathf.Clamp01(1 - d) * 0.55f));
                    }
                File.WriteAllBytes(texPath, t.EncodeToPNG());
                AssetDatabase.ImportAsset(texPath);
            }
            var matPath = $"{Materials}/BlobShadow.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                mat.SetFloat("_Surface", 1f);   // transparent
                mat.SetFloat("_Blend", 0f);
                mat.SetOverrideTag("RenderType", "Transparent");
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                AssetDatabase.CreateAsset(mat, matPath);
            }
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texPath));
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.name = "BlobShadow";
            q.transform.SetParent(parent, false);
            q.transform.localPosition = new Vector3(0, 0.02f, 0);
            q.transform.localRotation = Quaternion.Euler(90, 0, 0);
            q.transform.localScale = new Vector3(0.9f, 0.9f, 1);
            var r = q.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
        }

        // ---------------------------------------------------------------- clips
        static void ExtractClips()
        {
            if (!AssetDatabase.IsValidFolder(ClipSource)) return;
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { ClipSource }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var name = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
                var imp = (ModelImporter)AssetImporter.GetAtPath(path);
                bool loop = Loops.TryGetValue(name, out var l) && l;
                imp.animationType = ModelImporterAnimationType.Human;
                imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                imp.importAnimation = true;
                imp.materialImportMode = ModelImporterMaterialImportMode.None;
                var defs = imp.defaultClipAnimations;
                foreach (var c in defs)
                {
                    c.name = name;
                    c.loopTime = loop;
                    c.loopPose = loop;
                    c.lockRootRotation = true; c.keepOriginalOrientation = true;
                    c.lockRootHeightY = true; c.keepOriginalPositionY = true;
                    c.lockRootPositionXZ = true; c.keepOriginalPositionXZ = true;   // in place: the game moves the character
                }
                imp.clipAnimations = defs;
                imp.SaveAndReimport();
                var src = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__"));
                if (src == null) { Debug.LogWarning($"[Characters] no clip in {path}"); continue; }
                var dst = $"{Clips}/{name}.anim";
                var copy = Object.Instantiate(src);
                copy.name = name;
                AssetDatabase.DeleteAsset(dst);
                AssetDatabase.CreateAsset(copy, dst);
                Debug.Log($"[Characters] clip {name}: {src.length:0.00}s loop={loop} human={src.isHumanMotion}");
            }
        }

        static AnimationClip Clip(string name) => AssetDatabase.LoadAssetAtPath<AnimationClip>($"{Clips}/{name}.anim");

        // Shared controller. Parameters: float Speed (m/s), bool Talking, bool Sitting.
        static RuntimeAnimatorController BuildController() => BuildController(ControllerPath, Clip);

        static RuntimeAnimatorController BuildController(string path, System.Func<string, AnimationClip> Clip)
        {
            AssetDatabase.DeleteAsset(path);
            var c = AnimatorController.CreateAnimatorControllerAtPath(path);
            c.AddParameter("Speed", AnimatorControllerParameterType.Float);
            c.AddParameter("Talking", AnimatorControllerParameterType.Bool);
            c.AddParameter("Sitting", AnimatorControllerParameterType.Bool);
            var sm = c.layers[0].stateMachine;

            var move = c.CreateBlendTreeInController("Move", out var tree, 0);
            tree.blendParameter = "Speed";
            tree.useAutomaticThresholds = false;
            if (Clip("idle")) tree.AddChild(Clip("idle"), 0f);
            if (Clip("walk")) tree.AddChild(Clip("walk"), 1.4f);
            sm.defaultState = move;

            AddToggleState(sm, move, "Talk", Clip("talk"), "Talking");
            AddToggleState(sm, move, "Sit", Clip("sit"), "Sitting");
            EditorUtility.SetDirty(c);
            return c;
        }

        static void AddToggleState(AnimatorStateMachine sm, AnimatorState from, string name, AnimationClip clip, string param)
        {
            if (clip == null) return;
            var s = sm.AddState(name);
            s.motion = clip;
            var t = from.AddTransition(s);
            t.hasExitTime = false; t.duration = 0.25f;
            t.AddCondition(AnimatorConditionMode.If, 0, param);
            if (param == "Talking") t.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");   // talk gesture only when standing
            var b = s.AddTransition(from);
            b.hasExitTime = false; b.duration = 0.25f;
            b.AddCondition(AnimatorConditionMode.IfNot, 0, param);
        }
    }
}
