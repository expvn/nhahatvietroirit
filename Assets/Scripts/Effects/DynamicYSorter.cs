using UnityEngine;

namespace RoiRit.Effects
{
    /// <summary>
    /// Dynamically sets SpriteRenderer sortingOrder according to world Y coordinate (and pivot offset).
    /// Objects further south (lower Y) receive a higher sortingOrder, rendering in front of objects
    /// further north (higher Y). Enables perfect 2D isometric / top-down perspective depth sorting.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public class DynamicYSorter : MonoBehaviour
    {
        [Header("Sorting Configuration")]
        [Tooltip("Base sorting value for depth calculation (e.g. 5000)")]
        [SerializeField] private int baseOrder = 5000;

        [Tooltip("Offset added to world Y coordinate when determining pivot anchor point")]
        [SerializeField] private float pivotOffsetY = 0f;

        [Tooltip("Multiplier for Y precision. 1 = 1 order per world unit.")]
        [SerializeField] private float precision = 1f;

        [Tooltip("If true, only calculates sorting order once on Awake/Start (ideal for static props/buildings).")]
        [SerializeField] private bool isStatic = false;

        [Tooltip("If true, ensures SpriteSortPoint is set to Pivot on the SpriteRenderer.")]
        [SerializeField] private bool enforcePivotSortPoint = true;

        private SpriteRenderer[] renderers;
        private Vector3 lastPosition;

        private void Awake()
        {
            CacheRenderers();
            UpdateSortingOrder();
        }

        private void Start()
        {
            UpdateSortingOrder();
        }

        private void LateUpdate()
        {
            if (isStatic) return;

            // Only update when moved
            if (transform.position != lastPosition)
            {
                UpdateSortingOrder();
                lastPosition = transform.position;
            }
        }

        public void CacheRenderers()
        {
            renderers = GetComponentsInChildren<SpriteRenderer>(true);
            if (enforcePivotSortPoint && renderers != null)
            {
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i] != null)
                    {
                        renderers[i].spriteSortPoint = SpriteSortPoint.Pivot;
                    }
                }
            }
        }

        [ContextMenu("Update Sorting Order")]
        public void UpdateSortingOrder()
        {
            if (renderers == null || renderers.Length == 0)
            {
                CacheRenderers();
            }

            if (renderers == null) return;

            float effectiveY = transform.position.y + pivotOffsetY;
            int calculatedOrder = baseOrder - Mathf.RoundToInt(effectiveY * precision);

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    renderers[i].sortingOrder = calculatedOrder;
                }
            }
        }

        public void SetStatic(bool stat)
        {
            isStatic = stat;
        }

        public void SetPivotOffset(float offset)
        {
            pivotOffsetY = offset;
            UpdateSortingOrder();
        }
    }
}
