using UnityEngine;
using RoiRit.Core;
using RoiRit.Effects;

namespace RoiRit.Pooling
{
    public class FloatingTextManager : Singleton<FloatingTextManager>
    {
        [Header("Floating Text Prefab")]
        public FloatingText textPrefab;

        [Header("UI Canvas / Transform Parent")]
        public Transform textContainer;

        private ObjectPool<FloatingText> _pool;

        protected override void Awake()
        {
            base.Awake();
            if (textPrefab != null)
            {
                InitializePool();
            }
        }

        private void InitializePool()
        {
            Transform parent = textContainer != null ? textContainer : transform;
            _pool = new ObjectPool<FloatingText>(
                textPrefab,
                initialCapacity: 15,
                parent: parent,
                onGet: ft => ft.gameObject.SetActive(true),
                onReturn: ft => ft.gameObject.SetActive(false)
            );
        }

        public void SpawnText(string text, Vector3 spawnPosition, Color color, Vector3 direction, float distance = 40f, float duration = 1.2f)
        {
            if (_pool == null)
            {
                if (textPrefab == null) return;
                InitializePool();
            }

            FloatingText ft = _pool.Get(spawnPosition, Quaternion.identity);
            if (ft != null)
            {
                ft.SetText(text, color);
                ft.PlayFloat(spawnPosition, direction, distance, duration);
            }
        }
    }
}
