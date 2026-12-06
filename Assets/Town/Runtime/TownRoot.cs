using System.IO;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// Put this on one object and the street builds itself from data when the scene starts.
    /// The scene holds no geometry: change the JSON, press play, and the street changes.
    /// </summary>
    public class TownRoot : MonoBehaviour
    {
        [Tooltip("Street layout, relative to StreamingAssets.")]
        public string LayoutFile = "Data/town/core_strip.json";
        [Tooltip("Optional. The simulation's world file, relative to StreamingAssets. Its street size and places with matching ids override the layout.")]
        public string WorldFile = "";
        [Tooltip("Optional. Left empty, Resources/TownKit is used when it exists.")]
        public TownKit Kit;
        public bool BuildOnAwake = true;
        public bool BuildNavMesh = true;

        public static TownRoot Current { get; private set; }
        public TownLayout Layout { get; private set; }
        public TownAnchors Anchors { get; private set; }

        void Awake()
        {
            Current = this;
            if (BuildOnAwake) Build();
        }

        void OnDestroy()
        {
            if (Current == this) Current = null;
        }

        [ContextMenu("Rebuild street")]
        public void Build()
        {
            Build(LoadLayout());
        }

        public void Build(TownLayout layout)
        {
            Layout = layout;
            if (Kit == null) Kit = Resources.Load<TownKit>("TownKit");
            var atmosphere = GetComponent<TownAtmosphere>();
            if (atmosphere != null) atmosphere.Set(layout.Atmosphere);
            Anchors = StreetGenerator.Build(layout, transform, Kit, BuildNavMesh);
            if (!Application.isPlaying)
                foreach (var t in GetComponentsInChildren<Transform>(true))
                    if (t != transform) t.gameObject.hideFlags = HideFlags.DontSave;
        }

        public TownLayout LoadLayout()
        {
            string path = Path.Combine(Application.streamingAssetsPath, LayoutFile);
            TownLayout layout;
            if (File.Exists(path)) layout = TownLayout.Parse(File.ReadAllText(path));
            else
            {
                Debug.LogWarning("Town: layout file not found at " + path + ". Building an empty street.");
                layout = new TownLayout();
            }
            if (!string.IsNullOrEmpty(WorldFile))
            {
                string world = Path.Combine(Application.streamingAssetsPath, WorldFile);
                if (File.Exists(world)) layout.OverlayWorld(File.ReadAllText(world));
                else Debug.LogWarning("Town: world file not found at " + world + ".");
            }
            return layout;
        }

        /// <summary>World position of a named anchor, or of the root when the name is unknown.</summary>
        public Vector3 Point(string anchor)
        {
            Vector3 p;
            return Anchors != null && Anchors.TryGet(anchor, out p) ? p : transform.position;
        }
    }
}
