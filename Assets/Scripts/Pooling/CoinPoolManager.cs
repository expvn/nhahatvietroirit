using UnityEngine;
using RoiRit.Core;
using RoiRit.Effects;

namespace RoiRit.Pooling
{
    public class CoinPoolManager : Singleton<CoinPoolManager>
    {
        [Header("Coin Prefab")]
        public TipCoin coinPrefab;

        [Header("Pool Settings")]
        public int initialCapacity = 20;

        private ObjectPool<TipCoin> _pool;

        protected override void Awake()
        {
            base.Awake();
            if (coinPrefab != null)
            {
                InitializePool();
            }
        }

        private void InitializePool()
        {
            _pool = new ObjectPool<TipCoin>(
                coinPrefab,
                initialCapacity,
                transform,
                onGet: coin => coin.gameObject.SetActive(true),
                onReturn: coin => coin.gameObject.SetActive(false)
            );
        }

        public TipCoin SpawnCoin(Vector3 position, int value)
        {
            if (_pool == null)
            {
                if (coinPrefab == null)
                {
                    Debug.LogWarning("[CoinPoolManager] coinPrefab is null!");
                    return null;
                }
                InitializePool();
            }

            TipCoin coin = _pool.Get(position, Quaternion.identity);
            if (coin != null)
            {
                coin.Spawn(value, position);
            }
            return coin;
        }

        public void ReturnCoin(TipCoin coin)
        {
            if (_pool != null && coin != null)
            {
                _pool.Return(coin);
            }
            else if (coin != null)
            {
                coin.gameObject.SetActive(false);
            }
        }
    }
}
