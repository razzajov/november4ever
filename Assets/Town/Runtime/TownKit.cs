using System;
using System.Collections.Generic;
using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// The swap point between grey boxes and real art. Any piece listed here replaces the generated
    /// one, so the street can be upgraded a piece at a time without touching the generator.
    /// Loaded from Resources/TownKit when a TownRoot has none assigned.
    /// </summary>
    [CreateAssetMenu(menuName = "November Forever/Town Kit", fileName = "TownKit")]
    public class TownKit : ScriptableObject
    {
        [Tooltip("Template for every generated surface. Keeps the shader in player builds.")]
        public Material BaseMaterial;
        public Material SkyMaterial;
        public Material SignTextMaterial;

        [Tooltip("Palette key to finished material, such as brick_red. Replaces the generated one.")]
        public List<MaterialEntry> Materials = new List<MaterialEntry>();

        [Tooltip("Piece id to prefab. Ids: prop kinds (car, bench, bin, hydrant, mailbox, sign_post, tree, " +
                 "bus_shelter, pole, streetlight, barricade) and 'place:<id>' for a hand-built building. " +
                 "A prefab's origin is its front centre at sidewalk level, facing +Z. " +
                 "Children named 'anchor_<name>' become anchors named '<place id>_<name>', and 'anchor' becomes the place id itself.")]
        public List<PieceEntry> Pieces = new List<PieceEntry>();

        [Serializable] public class MaterialEntry { public string Key; public Material Material; }
        [Serializable] public class PieceEntry { public string Id; public GameObject Prefab; }

        /// <summary>The prefab for a piece. Several entries may share an id (six cars, two trees): pick chooses between them.</summary>
        public GameObject Piece(string id, int pick = 0)
        {
            GameObject first = null;
            int count = 0;
            foreach (var p in Pieces) if (p.Id == id && p.Prefab != null) { if (first == null) first = p.Prefab; count++; }
            if (count <= 1) return first;
            int want = ((pick % count) + count) % count;
            foreach (var p in Pieces) if (p.Id == id && p.Prefab != null && want-- == 0) return p.Prefab;
            return first;
        }

        public Material MaterialFor(string key)
        {
            foreach (var m in Materials) if (m.Key == key && m.Material != null) return m.Material;
            return null;
        }
    }
}
