using System.Collections.Generic;
using UnityEngine;
using RoiRit.Core;
using RoiRit.Audience;

namespace RoiRit.Pooling
{
    [System.Serializable]
    public class AudienceTypeConfig
    {
        public string typeName;
        public AudienceController prefab;
        [Header("Weights by Stars (0 to 5)")]
        public float[] weightsByStars = new float[6] { 50, 40, 30, 20, 10, 5 };
        [Header("Tip Config")]
        public float baseTipChance = 0.35f;
        public float minTipPercent = 0.2f;
        public float maxTipPercent = 0.5f;

        [System.NonSerialized] public ObjectPool<AudienceController> pool;

        public float GetWeight(int stars)
        {
            int index = Mathf.Clamp(stars, 0, 5);
            return weightsByStars != null && index < weightsByStars.Length ? weightsByStars[index] : 10f;
        }
    }

    public class AudiencePoolManager : Singleton<AudiencePoolManager>
    {
        [Header("Audience Types")]
        public List<AudienceTypeConfig> audienceConfigs = new List<AudienceTypeConfig>();

        [Header("Pool Prewarm per Type")]
        public int prewarmPerType = 5;

        private readonly Dictionary<AudienceController, AudienceTypeConfig> _instanceToConfigMap 
            = new Dictionary<AudienceController, AudienceTypeConfig>();

        protected override void Awake()
        {
            base.Awake();
            InitializePools();
        }

        private void InitializePools()
        {
            foreach (var cfg in audienceConfigs)
            {
                if (cfg.prefab != null)
                {
                    AudienceTypeConfig capturedCfg = cfg;
                    cfg.pool = new ObjectPool<AudienceController>(
                        cfg.prefab,
                        initialCapacity: prewarmPerType,
                        parent: transform,
                        onGet: aud => aud.gameObject.SetActive(true),
                        onReturn: aud => aud.gameObject.SetActive(false)
                    );
                }
            }
        }

        public AudienceController SpawnRandomAudience(int currentStars, Vector3 spawnPos)
        {
            if (audienceConfigs == null || audienceConfigs.Count == 0) return null;

            // Calculate total weight
            float totalWeight = 0f;
            foreach (var cfg in audienceConfigs)
            {
                if (cfg.prefab != null) totalWeight += cfg.GetWeight(currentStars);
            }

            if (totalWeight <= 0f) return null;

            float roll = Random.Range(0f, totalWeight);
            float cumulative = 0f;
            AudienceTypeConfig selected = audienceConfigs[0];

            foreach (var cfg in audienceConfigs)
            {
                if (cfg.prefab != null)
                {
                    cumulative += cfg.GetWeight(currentStars);
                    if (roll <= cumulative)
                    {
                        selected = cfg;
                        break;
                    }
                }
            }

            if (selected.pool == null)
            {
                selected.pool = new ObjectPool<AudienceController>(selected.prefab, prewarmPerType, transform);
            }

            AudienceController aud = selected.pool.Get(spawnPos, Quaternion.identity);
            if (aud != null)
            {
                aud.tipChance = selected.baseTipChance;
                aud.minTipPercent = selected.minTipPercent;
                aud.maxTipPercent = selected.maxTipPercent;
                _instanceToConfigMap[aud] = selected;
            }

            return aud;
        }

        public void ReturnAudience(AudienceController aud)
        {
            if (aud == null) return;

            if (_instanceToConfigMap.TryGetValue(aud, out AudienceTypeConfig cfg) && cfg.pool != null)
            {
                cfg.pool.Return(aud);
            }
            else
            {
                aud.gameObject.SetActive(false);
            }
        }

        public void ReturnAllAudiences()
        {
            foreach (var cfg in audienceConfigs)
            {
                cfg.pool?.ReturnAll();
            }
            _instanceToConfigMap.Clear();
        }
    }
}
