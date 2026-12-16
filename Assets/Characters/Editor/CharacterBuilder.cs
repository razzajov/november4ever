// Builds everything a local needs from the files the asset pipeline exports into Assets/Characters/Models.
// Menu: November Forever > Characters > Rebuild All.   Batch: -executeMethod NovemberForever.Characters.CharacterBuilder.RebuildAll
//
// For each <Name>_rigged.fbx: Humanoid import (one shared 24-bone skeleton, no fingers), a flat matte URP material with
// the 256px texture, and a prefab at Assets/Characters/Resources/Characters/<name>.prefab (lowercase = the local's data id).
// Each prefab also gets a BodyRig (hips, head, hands, feet by their real bone names) for seats and things held in the hand.
// Controller: see BuildController. Clips beyond idle, walk and talk are optional: a state is made for each one the model has
// (run; sit, lie, lean for the whole body; smoke, drink, eat, phone, carry on the right arm; read on both arms).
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
using NovemberForever.Game;
using NovemberForever.Sim;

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
            { "idle", true }, { "walk", true }, { "talk", true }, { "sit", true }, { "run", true }, { "lie", true }, { "lean", true },
            { "smoke", true }, { "drink", true }, { "eat", true }, { "phone", true }, { "read", true }, { "carry", true },
        };

        // Clips that play once: getting onto a stool and off it.
        static readonly HashSet<string> OneShot = new HashSet<string> { "sitdown", "standup" };

        // Arm actions by the layer that plays them: one arm, so the other keeps doing what the body does, or both.
        static readonly string[] OneArm = { "smoke", "drink", "eat", "phone", "carry" };
        static readonly string[] BothArms = { "read" };

        // Generic (Kimodo) clips trimmed to one seamless cycle: clip name -> first and last frame at 30 fps.
        // Every local shares Tyler_st's walk.bvh, so one window fits all. Measured with the pose difference
        // between frames (Tools/Characters/out/Tyler_st/motion_src/walk.bvh): a gait cycle is 31 frames.
        static readonly Dictionary<string, Vector2Int> WalkCycle = new Dictionary<string, Vector2Int>
        {
            { "walk", new Vector2Int(26, 57) },
            // The run (CMU take 09_03, Tools/Characters/project.toml): one stride pair, frames 6-29 meet within 1.8 degrees per joint.
            { "run", new Vector2Int(6, 29) },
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
            var allClipNames = new[] { "rest", "idle", "walk", "run", "talk", "sit", "perch", "lie", "lean", "smoke", "drink", "eat", "phone", "read", "carry" };
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { Prefabs }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
                // Only the clips this local has, so the sheet has no repeated rest poses.
                var has = new HashSet<string>(go.GetComponent<Animator>().runtimeAnimatorController.animationClips.Select(c => c.name));
                var clipNames = allClipNames.Where(n => n == "rest" || has.Contains(n)).ToArray();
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
                c.loopTime = !OneShot.Contains(c.name);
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
            var bones = ReadBones(name);
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
            var controller = BuildController($"{Root}/Animation/{name}.controller", n => clips.TryGetValue(n, out var c) ? c : null, both => ArmMask(model, bones, both));
            FinishCharacter(fbx, name, controller, bones);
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

        // <Name>_bones.json: shared humanoid name -> this rig's bone name. Empty when the file is missing.
        static Dictionary<string, string> ReadBones(string name)
        {
            var file = $"{Models}/{name}_bones.json";
            if (!File.Exists(file)) return new Dictionary<string, string>();
            try { return Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file)) ?? new Dictionary<string, string>(); }
            catch (System.Exception e) { Debug.LogWarning($"[Characters] {file}: {e.Message}"); return new Dictionary<string, string>(); }
        }

        /// <summary>
        /// How a bone is turned with the body at rest, in the world. Not the bone's own rotation: an _anim.fbx comes in posed
        /// as the first frame of a clip (the idle, its head 11 to 14 degrees up), so the rest is read from the skin's bind pose.
        /// </summary>
        static Quaternion RestRotation(GameObject go, Transform bone)
        {
            foreach (var skin in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                int i = System.Array.IndexOf(skin.bones, bone);
                if (i >= 0 && skin.sharedMesh != null && i < skin.sharedMesh.bindposes.Length) return skin.transform.rotation * skin.sharedMesh.bindposes[i].inverse.rotation;
            }
            return bone.rotation;
        }

        static Transform Bone(GameObject go, Dictionary<string, string> bones, string humanName)
        {
            if (bones == null || !bones.TryGetValue(humanName, out var boneName)) return null;
            return go.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == boneName);
        }

        // A mask that lets a layer move the right arm only, or both arms, from the shoulder down. Null when the rig's shoulders are not known.
        static AvatarMask ArmMask(GameObject model, Dictionary<string, string> bones, bool both)
        {
            var right = Bone(model, bones, "RightShoulder") ?? Bone(model, bones, "RightArm");
            var left = Bone(model, bones, "LeftShoulder") ?? Bone(model, bones, "LeftArm");
            if (right == null || (both && left == null)) return null;
            var mask = new AvatarMask { name = both ? "Arms" : "RightArm" };
            var all = model.GetComponentsInChildren<Transform>(true);
            mask.transformCount = all.Length;
            for (int i = 0; i < all.Length; i++)
            {
                mask.SetTransformPath(i, AnimationUtility.CalculateTransformPath(all[i], model.transform));
                mask.SetTransformActive(i, all[i].IsChildOf(right) || (both && all[i].IsChildOf(left)));
            }
            return mask;
        }

        static void FinishCharacter(string fbx, string name, RuntimeAnimatorController controller, Dictionary<string, string> bones = null)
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
            // The bones game code needs, under their real names on this rig (or from the Humanoid avatar).
            var rig = go.GetComponent<BodyRig>();
            if (rig == null) rig = go.AddComponent<BodyRig>();
            System.Func<string, HumanBodyBones, Transform> find = (n, h) => Bone(go, bones, n) ?? (anim.isHuman ? anim.GetBoneTransform(h) : null);
            rig.Hips = find("Hips", HumanBodyBones.Hips);
            rig.Head = find("Head", HumanBodyBones.Head);
            if (rig.Head != null) rig.HeadForward = Quaternion.Inverse(RestRotation(go, rig.Head)) * go.transform.forward;
            rig.LeftHand = find("LeftHand", HumanBodyBones.LeftHand);
            rig.RightHand = find("RightHand", HumanBodyBones.RightHand);
            rig.LeftForeArm = find("LeftForeArm", HumanBodyBones.LeftLowerArm);
            rig.RightForeArm = find("RightForeArm", HumanBodyBones.RightLowerArm);
            rig.LeftFoot = find("LeftFoot", HumanBodyBones.LeftFoot);
            rig.RightFoot = find("RightFoot", HumanBodyBones.RightFoot);
            // For the counter contacts. The spine role names run top-down on these rigs (Spine02 is the lowest), so the two
            // lowest are picked by height in the bind pose, not by name.
            var spine = new[] { "Spine", "Spine01", "Spine02", "Spine03" }.Select(n => Bone(go, bones, n)).Where(t => t != null).OrderBy(t => t.position.y).ToList();
            if (spine.Count == 0 && anim.isHuman) spine = new[] { anim.GetBoneTransform(HumanBodyBones.Spine), anim.GetBoneTransform(HumanBodyBones.Chest) }.Where(t => t != null).ToList();
            rig.SpineLow = spine.Count > 0 ? spine[0] : null;
            rig.SpineMid = spine.Count > 1 ? spine[1] : null;
            rig.Neck = find("neck", HumanBodyBones.Neck) ?? find("Neck", HumanBodyBones.Neck);
            rig.LeftShoulder = find("LeftShoulder", HumanBodyBones.LeftShoulder);
            rig.RightShoulder = find("RightShoulder", HumanBodyBones.RightShoulder);
            rig.LeftArm = find("LeftArm", HumanBodyBones.LeftUpperArm);
            rig.RightArm = find("RightArm", HumanBodyBones.RightUpperArm);
            rig.LeftUpLeg = find("LeftUpLeg", HumanBodyBones.LeftUpperLeg);
            rig.RightUpLeg = find("RightUpLeg", HumanBodyBones.RightUpperLeg);
            rig.LeftLeg = find("LeftLeg", HumanBodyBones.LeftLowerLeg);
            rig.RightLeg = find("RightLeg", HumanBodyBones.RightLowerLeg);
            rig.LeftToe = find("LeftToeBase", HumanBodyBones.LeftToes);
            rig.RightToe = find("RightToeBase", HumanBodyBones.RightToes);
            if (rig.Hips == null || rig.RightHand == null) Debug.LogWarning($"[Characters] {name}: no hips or right hand bone found, so seats and held things fall back to guesses");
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

        // Parameters: float Speed (m/s), bool Talking, bool Running, int Action (the whole body: the index in BodyActions.Bodies,
        // 0 for none), int Hands (the arms: the index in BodyActions.HandsList, 0 for none). BodyAnimation in the game sets them.
        // The base layer is Move (idle to walk by Speed), Run, Talk and one state per body clip the model has (Sit, Lie, Lean).
        // Two more layers play arm clips over all of that: "Hand" moves the right arm only, "Arms" both. Their weight is set by the game.
        static RuntimeAnimatorController BuildController() => BuildController(ControllerPath, Clip, null);

        static RuntimeAnimatorController BuildController(string path, System.Func<string, AnimationClip> Clip, System.Func<bool, AvatarMask> armMask)
        {
            AssetDatabase.DeleteAsset(path);
            var c = AnimatorController.CreateAnimatorControllerAtPath(path);
            c.AddParameter("Speed", AnimatorControllerParameterType.Float);
            c.AddParameter("Talking", AnimatorControllerParameterType.Bool);
            c.AddParameter("Running", AnimatorControllerParameterType.Bool);
            c.AddParameter("Action", AnimatorControllerParameterType.Int);
            c.AddParameter("Hands", AnimatorControllerParameterType.Int);
            var sm = c.layers[0].stateMachine;

            var move = c.CreateBlendTreeInController("Move", out var tree, 0);
            tree.blendParameter = "Speed";
            tree.useAutomaticThresholds = false;
            if (Clip("idle")) tree.AddChild(Clip("idle"), 0f);
            if (Clip("walk")) tree.AddChild(Clip("walk"), 1.4f);
            sm.defaultState = move;

            AddToggleState(sm, move, "Talk", Clip("talk"), "Talking");
            AddToggleState(sm, move, "Run", Clip("run"), "Running");
            for (int i = 1; i < BodyActions.Bodies.Length; i++)
            {
                if (BodyActions.Bodies[i] == BodyActions.Perch && Clip("sitdown") != null && Clip("standup") != null) continue;
                AddNumberedState(sm, move, BodyAnimation.StateName(BodyActions.Bodies[i]), Clip(BodyActions.Bodies[i]), "Action", i, 0.35f);
            }
            AddPerch(sm, move, Clip("perch"), Clip("sitdown"), Clip("standup"));

            AddArmLayer(c, BodyAnimation.HandLayer, OneArm, Clip, armMask != null ? armMask(false) : null);
            AddArmLayer(c, BodyAnimation.ArmsLayer, BothArms, Clip, armMask != null ? armMask(true) : null);
            EditorUtility.SetDirty(c);
            return c;
        }

        // A layer over the body for arm clips: an empty state, and one state per clip the model has, picked by the Hands number.
        // Left out when there is no mask (the whole body would follow the clip) or none of the clips.
        static void AddArmLayer(AnimatorController c, string name, string[] actions, System.Func<string, AnimationClip> Clip, AvatarMask mask)
        {
            if (mask == null || !actions.Any(a => Clip(a) != null)) return;
            AssetDatabase.AddObjectToAsset(mask, c);
            var sm = new AnimatorStateMachine { name = name, hideFlags = HideFlags.HideInHierarchy };
            AssetDatabase.AddObjectToAsset(sm, c);
            c.AddLayer(new AnimatorControllerLayer { name = name, stateMachine = sm, avatarMask = mask, defaultWeight = 0f, blendingMode = AnimatorLayerBlendingMode.Override });
            var none = sm.AddState("None");
            sm.defaultState = none;
            foreach (var action in actions)
                AddNumberedState(sm, none, BodyAnimation.StateName(action), Clip(action), "Hands", System.Array.IndexOf(BodyActions.HandsList, action), 0.3f);
        }

        // On a stool at a counter: SitDown plays once into Perch, which loops until Action changes, and then StandUp plays once
        // back to Move. A change of mind half way down goes straight into StandUp. BodyHold reads these state names.
        static void AddPerch(AnimatorStateMachine sm, AnimatorState move, AnimationClip perch, AnimationClip down, AnimationClip up)
        {
            if (perch == null || down == null || up == null) return;
            int n = System.Array.IndexOf(BodyActions.Bodies, BodyActions.Perch);
            var sitDown = sm.AddState(BodyAnimation.SitDownState); sitDown.motion = down;
            var sit = sm.AddState(BodyAnimation.StateName(BodyActions.Perch)); sit.motion = perch;
            var standUp = sm.AddState(BodyAnimation.StandUpState); standUp.motion = up;
            var t = move.AddTransition(sitDown); t.hasExitTime = false; t.duration = 0.2f; t.AddCondition(AnimatorConditionMode.Equals, n, "Action");
            t = sitDown.AddTransition(sit); t.hasExitTime = true; t.exitTime = 0.97f; t.duration = 0.12f;
            t = sitDown.AddTransition(standUp); t.hasExitTime = false; t.duration = 0.2f; t.AddCondition(AnimatorConditionMode.NotEqual, n, "Action");
            t = sit.AddTransition(standUp); t.hasExitTime = false; t.duration = 0.25f; t.AddCondition(AnimatorConditionMode.NotEqual, n, "Action");
            t = standUp.AddTransition(move); t.hasExitTime = true; t.exitTime = 0.94f; t.duration = 0.25f;
        }

        // A state entered while an int parameter holds its number, and left when it holds anything else.
        static void AddNumberedState(AnimatorStateMachine sm, AnimatorState from, string name, AnimationClip clip, string param, int number, float blend)
        {
            if (clip == null || number <= 0) return;
            var s = sm.AddState(name);
            s.motion = clip;
            var t = from.AddTransition(s);
            t.hasExitTime = false; t.duration = blend;
            t.AddCondition(AnimatorConditionMode.Equals, number, param);
            var b = s.AddTransition(from);
            b.hasExitTime = false; b.duration = blend;
            b.AddCondition(AnimatorConditionMode.NotEqual, number, param);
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
