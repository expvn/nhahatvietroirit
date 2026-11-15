using System.Collections;
using UnityEngine;

namespace RoiRit.Effects
{
    public class TicketPopEffect : MonoBehaviour
    {
        public float popHeight = 1.0f;
        public float popDuration = 0.5f;

        private SpriteRenderer sr;
        private Vector3 startPos;
        private Coroutine activeRoutine;

        private void Awake()
        {
            sr = GetComponentInChildren<SpriteRenderer>();
        }

        public void TriggerPop(Vector3 originPos)
        {
            startPos = originPos;
            transform.position = new Vector3(originPos.x, originPos.y, -3f);
            transform.localScale = Vector3.one * 12f;
            gameObject.SetActive(true);

            if (sr != null)
            {
                Color c = sr.color;
                c.a = 1f;
                sr.color = c;
                sr.sortingOrder = 5000 - Mathf.RoundToInt(originPos.y) + 20;
            }

            if (activeRoutine != null) StopCoroutine(activeRoutine);
            activeRoutine = StartCoroutine(PopRoutine());
        }

        private IEnumerator PopRoutine()
        {
            float elapsed = 0f;
            Vector3 originScale = transform.localScale;

            while (elapsed < popDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / popDuration;

                float currentY = Mathf.Sin(t * Mathf.PI * 0.5f) * popHeight;
                transform.position = new Vector3(startPos.x, startPos.y + currentY, -3f);

                if (sr != null && t > 0.6f)
                {
                    float fadeT = (t - 0.6f) / 0.4f;
                    Color c = sr.color;
                    c.a = Mathf.Lerp(1f, 0f, fadeT);
                    sr.color = c;
                }

                yield return null;
            }

            gameObject.SetActive(false);
        }
    }
}
