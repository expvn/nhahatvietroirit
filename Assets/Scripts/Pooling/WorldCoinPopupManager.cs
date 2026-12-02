using UnityEngine;
using TMPro;
using RoiRit.Core;
using RoiRit.Effects;

namespace RoiRit.Pooling
{
    public class WorldCoinPopupManager : Singleton<WorldCoinPopupManager>
    {
        [Header("Styling")]
        public TMP_FontAsset fontAsset;
        public int initialCapacity = 20;

        private WorldCoinPopup templatePrefab;
        private ObjectPool<WorldCoinPopup> pool;

        protected override void Awake()
        {
            base.Awake();
            InitializePool();
        }

        private void OnEnable()
        {
            GameEvents.OnWorldCoinEarned += HandleWorldCoinEarned;
        }

        private void OnDisable()
        {
            GameEvents.OnWorldCoinEarned -= HandleWorldCoinEarned;
        }

        private void InitializePool()
        {
            if (fontAsset == null)
            {
                // Auto-locate any loaded TMP font asset (preferring Montserrat-Medium SDF)
                var fonts = Resources.FindObjectsOfTypeAll<TMP_FontAsset>();
                foreach (var f in fonts)
                {
                    if (f != null && f.name.Contains("Montserrat"))
                    {
                        fontAsset = f;
                        break;
                    }
                }
                if (fontAsset == null && fonts.Length > 0) fontAsset = fonts[0];
            }

            GameObject go = new GameObject("WorldCoinPopup_Template");
            go.SetActive(false);
            go.transform.SetParent(transform, false);
            templatePrefab = go.AddComponent<WorldCoinPopup>();
            templatePrefab.SetupFont(fontAsset);

            pool = new ObjectPool<WorldCoinPopup>(
                templatePrefab,
                initialCapacity,
                transform,
                onGet: item =>
                {
                    item.SetupFont(fontAsset);
                    item.gameObject.SetActive(true);
                },
                onReturn: item => item.gameObject.SetActive(false)
            );
        }

        private void HandleWorldCoinEarned(Vector3 worldPos, int amount, string label)
        {
            if (pool == null) InitializePool();

            Color col = string.IsNullOrEmpty(label) || label.Contains("Vé")
                ? new Color(0.35f, 1f, 0.45f, 1f)
                : new Color(1f, 0.85f, 0.2f, 1f);

            string msg = string.IsNullOrEmpty(label) ? $"+{amount} coin" : $"+{amount} coin ({label})";

            WorldCoinPopup popup = pool.Get(worldPos, Quaternion.identity);
            if (popup != null)
            {
                popup.Show(msg, col, worldPos);
            }
        }

        public void ReturnPopup(WorldCoinPopup item)
        {
            if (pool != null && item != null)
            {
                pool.Return(item);
            }
            else if (item != null)
            {
                item.gameObject.SetActive(false);
            }
        }
    }
}
