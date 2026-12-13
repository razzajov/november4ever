using UnityEngine;

namespace NovemberForever.Town
{
    /// <summary>
    /// Where a vehicle model's tyres touch the ground, in the model's own space: the lowest point of each of its four
    /// corners, measured from the mesh when the model is imported (TownPropImport). SettleVehicles stands the body on
    /// these, and Verify checks each against the ground under it (shortfall evaluations S and T: the school bus hung half
    /// a metre over the ballast).
    /// </summary>
    public sealed class TownWheels : MonoBehaviour
    {
        public Vector3[] Contacts = new Vector3[0];
    }
}
