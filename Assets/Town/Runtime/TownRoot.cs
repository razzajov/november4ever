using System.IO;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// Put this on one object and the town builds itself from data when the scene starts.
    /// The scene holds no geometry: change the JSON, press play, and the town changes.
    /// </summary>
    public class TownRoot : MonoBehaviour
    {
        [Tooltip("Town layout, relative to StreamingAssets.")]
        public string LayoutFile = "Data/town/harlan_mills.json";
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

        [ContextMenu("Rebuild town")]
        public void Build()
        {
            Build(LoadLayout());
        }

        public void Build(TownLayout layout)
        {
            Layout = layout;
            HomePlan.Forget();          // homes are read fresh each build, so an edited home shows on the next
            if (Kit == null) Kit = Resources.Load<TownKit>("TownKit");
            var atmosphere = GetComponent<TownAtmosphere>();
            if (atmosphere != null) atmosphere.Set(layout.Atmosphere);
            Anchors = TownGenerator.Build(layout, transform, Kit, BuildNavMesh);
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
                Debug.LogWarning("Town: layout file not found at " + path + ". Building an empty town.");
                layout = new TownLayout();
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
