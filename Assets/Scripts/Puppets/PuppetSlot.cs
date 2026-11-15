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
        public PuppetData defaultPuppet;
        public PuppetData currentPuppet;
        public GameObject spawnedPuppetInstance;

        private void Start()
        {
            if (spawnedPuppetInstance == null)
            {
                // Check if there is already a pre-placed child puppet in the scene
                Transform mount = puppetMountPoint != null ? puppetMountPoint : transform;
                if (mount.childCount > 0)
                {
                    for (int i = 0; i < mount.childCount; i++)
                    {
                        var child = mount.GetChild(i);
                        var sr = child.GetComponent<SpriteRenderer>();
                        if (sr != null)
                        {
                            spawnedPuppetInstance = child.gameObject;
                            sr.sortingLayerName = sortingLayerName;
                            sr.sortingOrder = sortingOrder > 0 ? sortingOrder : (5000 - Mathf.RoundToInt(transform.position.y));
                            sr.spriteSortPoint = SpriteSortPoint.Pivot;
                            break;
                        }
                    }
                }
            }

            if (currentPuppet == null && defaultPuppet != null && isUnlocked)
            {
                PlacePuppet(defaultPuppet);
            }

            UpdateRippleVisual();
        }

        public void SetUnlocked(bool unlocked)
        {
            isUnlocked = unlocked;
            gameObject.SetActive(true);
            if (isUnlocked && currentPuppet == null && defaultPuppet != null)
            {
                PlacePuppet(defaultPuppet);
            }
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

            int targetOrder = sortingOrder > 0 ? sortingOrder : (5000 - Mathf.RoundToInt(transform.position.y));

            // Create puppet GameObject with SpriteRenderer & Animator
            if (data.puppetPrefab != null)
            {
                spawnedPuppetInstance = Instantiate(data.puppetPrefab, mount.position, Quaternion.identity, mount);
                spawnedPuppetInstance.transform.localPosition = new Vector3(0, 0, -0.5f);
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
                spawnedPuppetInstance.transform.SetParent(mount);
                spawnedPuppetInstance.transform.localPosition = new Vector3(0, 0, -0.5f);
                spawnedPuppetInstance.transform.localScale = new Vector3(60f, 60f, 1f);

                SpriteRenderer sr = spawnedPuppetInstance.AddComponent<SpriteRenderer>();
                sr.sortingLayerName = sortingLayerName;
                sr.sortingOrder = targetOrder;
                sr.spriteSortPoint = SpriteSortPoint.Pivot;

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
