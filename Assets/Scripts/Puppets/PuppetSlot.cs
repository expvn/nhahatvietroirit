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
        public int sortingOrder = 15;
        public string sortingLayerName = "Default";

        [Header("Current State")]
        public bool isUnlocked = false;
        public PuppetData currentPuppet;
        public GameObject spawnedPuppetInstance;

        private void Start()
        {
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
            currentPuppet = data;
            if (data == null) return;

            Transform mount = puppetMountPoint != null ? puppetMountPoint : transform;

            // Clean previous instance
            if (spawnedPuppetInstance != null)
            {
                Destroy(spawnedPuppetInstance);
            }

            // Create puppet GameObject with SpriteRenderer & Animator
            if (data.puppetPrefab != null)
            {
                spawnedPuppetInstance = Instantiate(data.puppetPrefab, mount.position, Quaternion.identity, mount);
            }
            else
            {
                spawnedPuppetInstance = new GameObject($"Puppet_{data.puppetName}");
                spawnedPuppetInstance.transform.SetParent(mount);
                spawnedPuppetInstance.transform.localPosition = new Vector3(0, 0, -0.5f);
                spawnedPuppetInstance.transform.localScale = Vector3.one * 1.5f;

                SpriteRenderer sr = spawnedPuppetInstance.AddComponent<SpriteRenderer>();
                sr.sortingLayerName = sortingLayerName;
                sr.sortingOrder = sortingOrder;

                if (data.puppetAvatar != null)
                {
                    sr.sprite = data.puppetAvatar;
                }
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
