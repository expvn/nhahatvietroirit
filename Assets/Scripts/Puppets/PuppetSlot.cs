using UnityEngine;
using RoiRit.Core;

namespace RoiRit.Puppets
{
    public class PuppetSlot : MonoBehaviour
    {
        [Header("Slot Index")]
        public int slotIndex = 0;

        [Header("Effects & Display")]
        public GameObject waterRippleEffect;
        public Transform puppetMountPoint;
        public string sortingLayerName = "Default";

        [Header("Current State")]
        public bool isUnlocked = true;
        public PuppetData currentPuppet;
        public GameObject spawnedPuppetInstance;

        private void Awake()
        {
            isUnlocked = true;
            ClearAnyPreplacedChildren();
        }

        private void ClearAnyPreplacedChildren()
        {
            Transform mount = puppetMountPoint != null ? puppetMountPoint : transform;
            var toRemove = new System.Collections.Generic.List<GameObject>();
            for (int i = 0; i < mount.childCount; i++)
            {
                var child = mount.GetChild(i).gameObject;
                if (waterRippleEffect != null && child == waterRippleEffect) continue;
                toRemove.Add(child);
            }

            foreach (var obj in toRemove)
            {
                Destroy(obj);
            }

            spawnedPuppetInstance = null;
            currentPuppet = null;
            UpdateRippleVisual();
        }

        public void SetUnlocked(bool unlocked)
        {
            isUnlocked = unlocked;
            gameObject.SetActive(true);
            UpdateRippleVisual();
        }

        public bool IsAvailable()
        {
            return isUnlocked && currentPuppet == null;
        }

        public void UpdateRippleVisual()
        {
            if (waterRippleEffect != null)
            {
                waterRippleEffect.SetActive(isUnlocked && currentPuppet == null);
            }
        }

        public void PlacePuppet(PuppetData data)
        {
            if (data == null) return;

            Transform mount = puppetMountPoint != null ? puppetMountPoint : transform;
            if (spawnedPuppetInstance != null)
            {
                Destroy(spawnedPuppetInstance);
                spawnedPuppetInstance = null;
            }

            currentPuppet = data;

            // Sort order based on world Y (Stage_Theater_Visual is 1400, Row 1 y=3320 -> 1680, Row 2 y=3170 -> 1830)
            int targetOrder = 5000 - Mathf.RoundToInt(mount.position.y);

            if (data.puppetPrefab != null)
            {
                spawnedPuppetInstance = Instantiate(data.puppetPrefab, mount.position, Quaternion.identity, mount);
                spawnedPuppetInstance.transform.localPosition = new Vector3(0f, 0f, -0.5f);
                spawnedPuppetInstance.transform.localRotation = Quaternion.identity;
                if (spawnedPuppetInstance.transform.localScale == Vector3.one)
                {
                    spawnedPuppetInstance.transform.localScale = new Vector3(60f, 60f, 1f);
                }

                var sr = spawnedPuppetInstance.GetComponentInChildren<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sortingLayerName = sortingLayerName;
                    sr.sortingOrder = targetOrder;
                    sr.spriteSortPoint = SpriteSortPoint.Pivot;
                }
            }
            else
            {
                spawnedPuppetInstance = new GameObject($"Puppet_{data.puppetName}");
                spawnedPuppetInstance.transform.SetParent(mount, false);
                spawnedPuppetInstance.transform.localPosition = new Vector3(0f, 0f, -0.5f);
                spawnedPuppetInstance.transform.localScale = new Vector3(60f, 60f, 1f);

                SpriteRenderer sr = spawnedPuppetInstance.AddComponent<SpriteRenderer>();
                sr.sortingLayerName = sortingLayerName;
                sr.sortingOrder = targetOrder;
                sr.spriteSortPoint = SpriteSortPoint.Pivot;
                if (data.puppetAvatar != null) sr.sprite = data.puppetAvatar;
            }

            UpdateRippleVisual();
            GameEvents.TriggerPuppetBuffsRecalculated();
        }

        public void RemovePuppet()
        {
            if (spawnedPuppetInstance != null)
            {
                Destroy(spawnedPuppetInstance);
                spawnedPuppetInstance = null;
            }

            currentPuppet = null;
            UpdateRippleVisual();
            GameEvents.TriggerPuppetBuffsRecalculated();
        }
    }
}
