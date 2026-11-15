using System.Collections;
using UnityEngine;
using TMPro;

namespace RoiRit.Effects
{
    public class FloatingText : MonoBehaviour
    {
        private TextMeshProUGUI tmpUGUI;
        private TextMeshPro tmpWorld;
        private Coroutine activeRoutine;

        private void Awake()
        {
            tmpUGUI = GetComponent<TextMeshProUGUI>();
            if (tmpUGUI == null) tmpUGUI = GetComponentInChildren<TextMeshProUGUI>();

            tmpWorld = GetComponent<TextMeshPro>();
            if (tmpWorld == null) tmpWorld = GetComponentInChildren<TextMeshPro>();
        }

        public void SetText(string text, Color color)
        {
            if (tmpUGUI != null)
            {
                tmpUGUI.text = text;
                tmpUGUI.color = color;
            }
            if (tmpWorld != null)
            {
                tmpWorld.text = text;
                tmpWorld.color = color;
            }
        }

        public void PlayFloat(Vector3 startPos, Vector3 moveDirection, float moveDistance, float duration)
        {
            transform.position = startPos;
            gameObject.SetActive(true);

            if (activeRoutine != null) StopCoroutine(activeRoutine);
            activeRoutine = StartCoroutine(FloatRoutine(startPos, moveDirection, moveDistance, duration));
        }

        private IEnumerator FloatRoutine(Vector3 startPos, Vector3 moveDirection, float moveDistance, float duration)
        {
            float elapsed = 0f;
            Vector3 targetPos = startPos + moveDirection.normalized * moveDistance;

            Color initColor = tmpUGUI != null ? tmpUGUI.color : (tmpWorld != null ? tmpWorld.color : Color.white);

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;

                transform.position = Vector3.Lerp(startPos, targetPos, t);

                float alpha = Mathf.Lerp(1f, 0f, t);
                Color c = new Color(initColor.r, initColor.g, initColor.b, alpha);

                if (tmpUGUI != null) tmpUGUI.color = c;
                if (tmpWorld != null) tmpWorld.color = c;

                yield return null;
            }

            gameObject.SetActive(false);
        }
    }
}
