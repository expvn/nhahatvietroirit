using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RoiRit.Pooling;
using RoiRit.Managers;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace RoiRit.Effects
{
    public class TipCoin : MonoBehaviour
    {
        public static List<TipCoin> ActiveCoins = new List<TipCoin>();
        public const int MAX_UNCOLLECTED_COINS = 10;

        [Header("Coin Stats")]
        public int coinValue = 100;
        public float bounceHeight = 0.5f;
        public float bounceDuration = 0.35f;
        public float pickupPixelRadius = 80f;

        private bool isCollected = false;
        private Vector3 startPos;
        private Vector3 landPos;
        private SpriteRenderer sr;
        private Camera mainCam;
        private Coroutine activeRoutine;

        private void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            mainCam = Camera.main;
        }

        private void OnEnable()
        {
            if (!ActiveCoins.Contains(this))
            {
                ActiveCoins.Add(this);
            }
        }

        private void OnDisable()
        {
            if (ActiveCoins.Contains(this))
            {
                ActiveCoins.Remove(this);
            }
        }

        public void Spawn(int value, Vector3 spawnOrigin)
        {
            isCollected = false;
            coinValue = value;
            startPos = spawnOrigin;

            float randomX = Random.Range(-0.6f, 0.6f);
            float randomY = Random.Range(-0.4f, -0.1f);
            landPos = spawnOrigin + new Vector3(randomX, randomY, 0f);

            landPos.z = -2f;
            transform.position = new Vector3(startPos.x, startPos.y, -2f);
            transform.localScale = Vector3.one * 15f; // Match world scale

            if (sr != null)
            {
                sr.sortingOrder = 5000 - Mathf.RoundToInt(landPos.y) + 10;
                sr.color = Color.white;
            }

            if (activeRoutine != null) StopCoroutine(activeRoutine);
            activeRoutine = StartCoroutine(BounceRoutine());

            CheckAutoCollectThreshold();
        }

        private IEnumerator BounceRoutine()
        {
            float timer = 0f;
            while (timer < bounceDuration && !isCollected)
            {
                timer += Time.deltaTime;
                float t = timer / bounceDuration;

                Vector3 currentGround = Vector3.Lerp(startPos, landPos, t);
                float arc = Mathf.Sin(t * Mathf.PI) * bounceHeight;

                transform.position = new Vector3(currentGround.x, currentGround.y + arc, -2f);
                yield return null;
            }

            if (!isCollected)
            {
                transform.position = landPos;
                activeRoutine = StartCoroutine(IdleFloatingRoutine());
            }
        }

        private IEnumerator IdleFloatingRoutine()
        {
            Vector3 basePos = transform.position;
            while (!isCollected)
            {
                float wave = Mathf.Sin(Time.time * 6f) * 0.05f;
                transform.position = basePos + new Vector3(0, wave, 0);
                yield return null;
            }
        }

        private void Update()
        {
            if (isCollected) return;
            CheckMouseDistance();
        }

        private void CheckMouseDistance()
        {
            if (mainCam == null) mainCam = Camera.main;
            if (mainCam == null) return;

            Vector2 mouseScreenPos = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null)
                mouseScreenPos = Mouse.current.position.ReadValue();
#else
            mouseScreenPos = Input.mousePosition;
#endif

            Vector3 coinScreenPos = mainCam.WorldToScreenPoint(transform.position);
            if (coinScreenPos.z > 0)
            {
                float dist = Vector2.Distance(mouseScreenPos, new Vector2(coinScreenPos.x, coinScreenPos.y));
                if (dist <= pickupPixelRadius)
                {
                    CollectCoin(false);
                }
            }
        }

        private static void CheckAutoCollectThreshold()
        {
            var uncollected = new List<TipCoin>();
            for (int i = 0; i < ActiveCoins.Count; i++)
            {
                if (ActiveCoins[i] != null && !ActiveCoins[i].isCollected)
                {
                    uncollected.Add(ActiveCoins[i]);
                }
            }

            if (uncollected.Count > MAX_UNCOLLECTED_COINS)
            {
                foreach (var coin in uncollected)
                {
                    if (coin != null && !coin.isCollected)
                    {
                        coin.CollectCoin(true);
                    }
                }
            }
        }

        public void CollectCoin(bool isAutoPenalty)
        {
            if (isCollected) return;
            isCollected = true;

            if (activeRoutine != null) StopCoroutine(activeRoutine);

            int finalValue = coinValue;
            if (isAutoPenalty)
            {
                finalValue = Mathf.Max(1, Mathf.RoundToInt(coinValue * 0.7f));
            }

            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.AddMoney(finalValue, isAutoPenalty ? "Tip (Tự gom -30%)" : "Tip");
            }
            else if (TopBarController.Instance != null)
            {
                TopBarController.Instance.AddMoney(finalValue);
            }

            StartCoroutine(CollectAnimationRoutine(isAutoPenalty));
        }

        private IEnumerator CollectAnimationRoutine(bool isAutoPenalty)
        {
            float duration = 0.2f;
            float elapsed = 0f;
            Vector3 originPos = transform.position;
            Vector3 originScale = transform.localScale;

            if (isAutoPenalty && sr != null)
            {
                sr.color = new Color(1f, 0.4f, 0.4f, 1f);
            }

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                transform.position = originPos + new Vector3(0, t * 0.8f, 0);
                transform.localScale = Vector3.Lerp(originScale, Vector3.zero, t);

                if (sr != null)
                {
                    Color c = sr.color;
                    c.a = Mathf.Lerp(1f, 0f, t);
                    sr.color = c;
                }

                yield return null;
            }

            // Return to object pool instead of Destroy!
            if (CoinPoolManager.Instance != null)
            {
                CoinPoolManager.Instance.ReturnCoin(this);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}
