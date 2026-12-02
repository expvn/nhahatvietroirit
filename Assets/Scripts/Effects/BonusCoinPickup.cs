using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using RoiRit.Core;
using RoiRit.Managers;
using RoiRit.Pooling;

namespace RoiRit.Effects
{
    /// <summary>
    /// Clickable pooled bonus coin dropped randomly across the village map whenever
    /// guests enjoy a show or purchase from a stall (awards 5-10đ when clicked before expiring).
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class BonusCoinPickup : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public int coinValue = 5;
        public float lifetimeSeconds = 12f;

        private SpriteRenderer spriteRenderer;
        private CircleCollider2D clickCollider;
        private Coroutine lifeRoutine;
        private float baseScale = 52f;
        private bool isCollected = false;
        private bool isHovered = false;
        private Vector3 groundPos;

        public void ConfigureVisual(Sprite coinSprite, float worldScale)
        {
            baseScale = worldScale;

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
                if (spriteRenderer == null) spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
                spriteRenderer.sortingOrder = 4800;
            }
            spriteRenderer.sprite = coinSprite;
            spriteRenderer.color = Color.white;

            if (clickCollider == null) clickCollider = GetComponent<CircleCollider2D>();
            if (clickCollider == null) clickCollider = gameObject.AddComponent<CircleCollider2D>();
            clickCollider.isTrigger = true;
            clickCollider.radius = 0.85f;
        }

        public void SpawnAt(Vector3 landingPos, int amount, Sprite coinSprite, float worldScale)
        {
            ConfigureVisual(coinSprite, worldScale);

            coinValue = Mathf.Clamp(amount, 5, 10);
            isCollected = false;
            isHovered = false;
            groundPos = new Vector3(landingPos.x, landingPos.y, -2.5f);

            transform.position = groundPos;
            transform.localScale = new Vector3(baseScale, baseScale, 1f);

            if (lifeRoutine != null) StopCoroutine(lifeRoutine);
            lifeRoutine = StartCoroutine(LifeCycleRoutine());
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (isCollected) return;
            isHovered = true;
            transform.localScale = new Vector3(baseScale * 1.18f, baseScale * 1.18f, 1f);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHovered = false;
            if (!isCollected)
            {
                transform.localScale = new Vector3(baseScale, baseScale, 1f);
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            Collect();
        }

        public void Collect()
        {
            if (isCollected) return;
            isCollected = true;

            if (lifeRoutine != null)
            {
                StopCoroutine(lifeRoutine);
                lifeRoutine = null;
            }

            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.AddMoneyAtWorldPosition(coinValue, transform.position, "Thưởng");
            }

            if (InGameNotification.Instance != null)
            {
                InGameNotification.Instance.ShowTip(coinValue);
            }

            GameEvents.TriggerBonusCoinCollected(coinValue);

            ReturnToPool();
        }

        private IEnumerator LifeCycleRoutine()
        {
            // Parabolic hop on arrival so the player visually spots the dropped coin immediately
            float dropDur = 0.42f;
            float t = 0f;
            while (t < dropDur)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / dropDur);
                float hopY = Mathf.Sin(u * Mathf.PI) * 58f;
                transform.position = groundPos + new Vector3(0f, hopY, 0f);
                yield return null;
            }

            transform.position = groundPos;

            float elapsed = 0f;
            float activeTime = Mathf.Max(4f, lifetimeSeconds);
            while (elapsed < activeTime && !isCollected)
            {
                elapsed += Time.deltaTime;

                float bob = Mathf.Sin(elapsed * 4.5f) * 6f;
                transform.position = groundPos + new Vector3(0f, bob, 0f);

                if (!isHovered)
                {
                    float pulse = 1f + Mathf.Sin(elapsed * 5f) * 0.05f;
                    transform.localScale = new Vector3(baseScale * pulse, baseScale * pulse, 1f);
                }

                // Blink gently in the final 3 seconds to warn player before vanishing
                float remaining = activeTime - elapsed;
                if (remaining < 3f && spriteRenderer != null)
                {
                    float alpha = 0.4f + 0.6f * Mathf.Abs(Mathf.Cos(elapsed * 8f));
                    spriteRenderer.color = new Color(1f, 1f, 1f, alpha);
                }

                yield return null;
            }

            if (!isCollected)
            {
                ReturnToPool();
            }
        }

        private void ReturnToPool()
        {
            if (BonusCoinDropManager.Instance != null)
            {
                BonusCoinDropManager.Instance.ReturnBonusCoin(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
