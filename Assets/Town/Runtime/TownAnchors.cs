using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// Named points the rest of the game stands people on: one child transform per id, such as
    /// "diner", "diner_door" or "player_spawn". Forward is the way a person there would face.
    /// Other code may also just use GameObject.Find("TownAnchors") and look children up by name.
    /// </summary>
    public class TownAnchors : MonoBehaviour
    {
        public Transform Find(string id)
        {
            return string.IsNullOrEmpty(id) ? null : transform.Find(id);
        }

        public bool TryGet(string id, out Vector3 position)
        {
            var t = Find(id);
            position = t != null ? t.position : Vector3.zero;
            return t != null;
        }

#if UNITY_EDITOR
        void OnDrawGizmos()
        {
            Gizmos.color = new Color(1f, 0.85f, 0.2f);
            foreach (Transform t in transform)
            {
                Gizmos.DrawWireSphere(t.position + Vector3.up * 0.1f, 0.25f);
                Gizmos.DrawLine(t.position + Vector3.up * 0.1f, t.position + Vector3.up * 0.1f + t.forward * 0.6f);
                UnityEditor.Handles.Label(t.position + Vector3.up * 0.6f, t.name);
            }
        }
#endif
    }
}
