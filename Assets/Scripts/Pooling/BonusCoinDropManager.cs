using UnityEngine;
using RoiRit.Core;
using RoiRit.Effects;

namespace RoiRit.Pooling
{
    /// <summary>
    /// Pooled spawner for clickable 5-10đ bonus coin rewards dropped across the playable village map.
    /// </summary>
    public class BonusCoinDropManager : Singleton<BonusCoinDropManager>
    {
        [Header("Coin Visual & Pool")]
        public Sprite coinSprite;
        public float coinWorldScale = 52f;
        public int initialCapacity = 16;

        [Header("Playable Map Drop Bounds & Pacing")]
        public Vector2 dropBoundsMin = new Vector2(-780f, 1950f);
        public Vector2 dropBoundsMax = new Vector2(780f, 3200f);
        public float minSecondsBetweenDrops = 10f;
        public int maxConcurrentActiveCoins = 3;

        private BonusCoinPickup templatePrefab;
        private ObjectPool<BonusCoinPickup> pool;
        private float lastDropTime = -999f;
        private int activeDroppedCount = 0;

        protected override void Awake()
        {
            base.Awake();
            lastDropTime = -999f;
            activeDroppedCount = 0;
            InitializePool();
        }

        private void InitializePool()
        {
            GameObject templateGo = new GameObject("BonusCoinPickup_Template");
            templateGo.transform.SetParent(transform, false);
            templatePrefab = templateGo.AddComponent<BonusCoinPickup>();
            templatePrefab.ConfigureVisual(coinSprite, coinWorldScale);
            templateGo.SetActive(false);

            pool = new ObjectPool<BonusCoinPickup>(
                templatePrefab,
                initialCapacity,
                transform,
                onGet: coin => coin.gameObject.SetActive(true),
                onReturn: coin => coin.gameObject.SetActive(false)
            );
        }

        /// <summary>
        /// Drops a clickable pooled bonus coin with random value [minAmount..maxAmount] (5-10đ)
        /// respecting drop cooldown and max active cap.
        /// </summary>
        public BonusCoinPickup SpawnRandomBonusCoin(int minAmount = 5, int maxAmount = 10)
        {
            if (Time.time - lastDropTime < minSecondsBetweenDrops) return null;
            if (activeDroppedCount >= maxConcurrentActiveCoins) return null;
            if (pool == null) InitializePool();

            Vector3 dropPos = PickRandomDropPosition();
            int reward = Random.Range(minAmount, maxAmount + 1);

            BonusCoinPickup coin = pool.Get(dropPos, Quaternion.identity);
            if (coin != null)
            {
                lastDropTime = Time.time;
                activeDroppedCount++;
                coin.SpawnAt(dropPos, reward, coinSprite, coinWorldScale);
            }

            return coin;
        }

        private Vector3 PickRandomDropPosition()
        {
            float minX = dropBoundsMin.x;
            float maxX = dropBoundsMax.x;
            float minY = dropBoundsMin.y;
            float maxY = dropBoundsMax.y;

            Camera cam = Camera.main;
            if (cam != null && cam.orthographic)
            {
                float halfH = cam.orthographicSize * 0.72f;
                float halfW = cam.orthographicSize * cam.aspect * 0.78f;
                Vector3 c = cam.transform.position;

                float camMinX = Mathf.Max(minX, c.x - halfW);
                float camMaxX = Mathf.Min(maxX, c.x + halfW);
                float camMinY = Mathf.Max(minY, c.y - halfH);
                float camMaxY = Mathf.Min(maxY, c.y + halfH);

                if (camMinX < camMaxX && camMinY < camMaxY)
                {
                    return new Vector3(Random.Range(camMinX, camMaxX), Random.Range(camMinY, camMaxY), -2.5f);
                }
            }

            return new Vector3(Random.Range(minX, maxX), Random.Range(minY, maxY), -2.5f);
        }

        public void ReturnBonusCoin(BonusCoinPickup coin)
        {
            activeDroppedCount = Mathf.Max(0, activeDroppedCount - 1);
            if (pool != null && coin != null)
            {
                pool.Return(coin);
            }
            else if (coin != null)
            {
                coin.gameObject.SetActive(false);
            }
        }
    }
}
