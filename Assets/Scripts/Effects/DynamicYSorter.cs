using UnityEngine;

namespace RoiRit.Effects
{
    /// <summary>
    /// Deprecated Y-sorting helper kept as a compatibility no-op so scene/prefab
    /// Order in Layer values remain strictly controlled by the Unity Inspector.
    /// </summary>
    [DisallowMultipleComponent]
    public class DynamicYSorter : MonoBehaviour
    {
#pragma warning disable CS0414
        [SerializeField] private int baseOrder = 5000;
        [SerializeField] private float pivotOffsetY = 0f;
        [SerializeField] private float precision = 1f;
        [SerializeField] private bool isStatic = false;
        [SerializeField] private bool enforcePivotSortPoint = true;
#pragma warning restore CS0414

        public void CacheRenderers() { }

        public void UpdateSortingOrder() { }

        public void SetStatic(bool stat)
        {
            isStatic = stat;
        }

        public void SetPivotOffset(float offset)
        {
            pivotOffsetY = offset;
        }
    }
}
