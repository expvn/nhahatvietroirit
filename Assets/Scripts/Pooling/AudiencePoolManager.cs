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
        [Header("Default Sprite Facing Direction")]
        public bool facesRightByDefault = false;
        [Header("Weights by Stars (0 to 5)")]
        public float[] weightsByStars = new float[6] { 50, 40, 30, 20, 10, 5 };

        [System.NonSerialized] public ObjectPool<AudienceController> pool;

        public float GetWeight(int stars)
        {
            int index = Mathf.Clamp(stars, 0, 5);
            return weightsByStars != null && index < weightsByStars.Length && weightsByStars[index] > 0f
                ? weightsByStars[index]
                : 10f;
        }
    }

    public class AudiencePoolManager : Singleton<AudiencePoolManager>
    {
        [Header("Pool Container (Audience_Village_Live)")]
        public Transform audienceVillageContainer;

        [Header("Audience Types (10 Villager Types)")]
        public List<AudienceTypeConfig> audienceConfigs = new List<AudienceTypeConfig>();

        [Header("Pool Prewarm per Type")]
        public int prewarmPerType = 2;

        private readonly Dictionary<AudienceController, AudienceTypeConfig> _instanceToConfigMap
            = new Dictionary<AudienceController, AudienceTypeConfig>();

        protected override void Awake()
        {
            base.Awake();
            ResolveContainer();
            SyncDefaultSpriteFacing();
            InitializePools();
        }

        private void ResolveContainer()
        {
            if (audienceVillageContainer == null)
            {
                GameObject go = GameObject.Find("Audience_Village_Live");
                if (go != null) audienceVillageContainer = go.transform;
            }
            if (audienceVillageContainer == null)
            {
                audienceVillageContainer = transform;
            }
        }

        private void SyncDefaultSpriteFacing()
        {
            foreach (var cfg in audienceConfigs)
            {
                if (cfg == null || string.IsNullOrEmpty(cfg.typeName)) continue;
                cfg.facesRightByDefault = ShouldFaceRightByDefault(cfg.typeName);
            }
        }

        private static bool ShouldFaceRightByDefault(string name)
        {
            return name.Contains("Banhang") ||
                   name.Contains("BeGai") ||
                   name.Contains("Khachnu") ||
                   name.Contains("OngCu");
        }

        private void InitializePools()
        {
            // 1. Create ObjectPools parented to Audience_Village_Live (empty first)
            foreach (var cfg in audienceConfigs)
            {
                if (cfg != null && cfg.prefab != null)
                {
                    cfg.pool = new ObjectPool<AudienceController>(
                        cfg.prefab,
                        initialCapacity: 0,
                        parent: audienceVillageContainer,
                        onGet: aud => aud.gameObject.SetActive(true),
                        onReturn: aud => aud.gameObject.SetActive(false)
                    );
                }
            }

            // 2. Adopt existing pre-placed children inside Audience_Village_Live into their matching pools
            if (audienceVillageContainer != null && audienceVillageContainer != transform)
            {
                var children = new List<Transform>();
                for (int i = 0; i < audienceVillageContainer.childCount; i++)
                {
                    children.Add(audienceVillageContainer.GetChild(i));
                }

                foreach (Transform child in children)
                {
                    AudienceController aud = child.GetComponent<AudienceController>();
                    if (aud == null) continue;

                    AudienceTypeConfig matchedCfg = FindConfigForInstanceName(child.name);
                    if (matchedCfg != null && matchedCfg.pool != null)
                    {
                        matchedCfg.pool.Adopt(aud);
                        _instanceToConfigMap[aud] = matchedCfg;
                    }
                    else
                    {
                        child.gameObject.SetActive(false);
                    }
                }
            }

            // 3. Top up each pool up to prewarmPerType
            foreach (var cfg in audienceConfigs)
            {
                if (cfg != null && cfg.pool != null)
                {
                    cfg.pool.Prewarm(prewarmPerType);
                }
            }
        }

        private AudienceTypeConfig FindConfigForInstanceName(string objName)
        {
            if (string.IsNullOrEmpty(objName)) return null;

            foreach (var cfg in audienceConfigs)
            {
                if (cfg != null && !string.IsNullOrEmpty(cfg.typeName) && objName.StartsWith(cfg.typeName))
                {
                    return cfg;
                }
            }
            return null;
        }

        public AudienceController SpawnRandomAudience(int currentStars, Vector3 spawnPos)
        {
            if (audienceConfigs == null || audienceConfigs.Count == 0) return null;

            float totalWeight = 0f;
            foreach (var cfg in audienceConfigs)
            {
                if (cfg != null && cfg.prefab != null)
                    totalWeight += cfg.GetWeight(currentStars);
            }

            if (totalWeight <= 0f) return null;

            float roll = Random.Range(0f, totalWeight);
            float cumulative = 0f;
            AudienceTypeConfig selected = null;

            foreach (var cfg in audienceConfigs)
            {
                if (cfg != null && cfg.prefab != null)
                {
                    cumulative += cfg.GetWeight(currentStars);
                    if (roll <= cumulative)
                    {
                        selected = cfg;
                        break;
                    }
                }
            }

            if (selected == null) selected = audienceConfigs[0];

            if (selected.pool == null && selected.prefab != null)
            {
                selected.pool = new ObjectPool<AudienceController>(
                    selected.prefab,
                    prewarmPerType,
                    audienceVillageContainer,
                    onGet: aud => aud.gameObject.SetActive(true),
                    onReturn: aud => aud.gameObject.SetActive(false)
                );
            }

            AudienceController aud = selected.pool?.Get(spawnPos, Quaternion.identity);
            if (aud != null)
            {
                aud.facesRightByDefault = selected.facesRightByDefault;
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
                cfg?.pool?.ReturnAll();
            }
        }
    }
}
