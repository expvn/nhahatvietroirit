using System.Collections;
using UnityEngine;
using TMPro;
using RoiRit.Pooling;

namespace RoiRit.Effects
{
    public class WorldCoinPopup : MonoBehaviour
    {
        private TextMeshPro tmp;
        private MeshRenderer meshRenderer;
        private Coroutine floatRoutine;

        private void Awake()
        {
            tmp = GetComponent<TextMeshPro>();
            if (tmp == null) tmp = gameObject.AddComponent<TextMeshPro>();
            meshRenderer = tmp.GetComponent<MeshRenderer>();
        }

        public void SetupFont(TMP_FontAsset fontAsset)
        {
            if (tmp == null) tmp = GetComponent<TextMeshPro>();
            if (tmp == null) tmp = gameObject.AddComponent<TextMeshPro>();
            if (meshRenderer == null) meshRenderer = tmp.GetComponent<MeshRenderer>();

            if (fontAsset != null && tmp != null)
            {
                tmp.font = fontAsset;
                tmp.fontSharedMaterial = fontAsset.material;
            }
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 180;
            tmp.fontStyle = FontStyles.Bold;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;

            RectTransform rt = tmp.rectTransform;
            if (rt != null)
            {
                rt.sizeDelta = new Vector2(450f, 100f);
            }

            if (meshRenderer != null)
            {
                meshRenderer.sortingOrder = 5500;
            }
        }

        public void Show(string text, Color color, Vector3 startPos)
        {
            if (tmp == null) Awake();

            transform.position = new Vector3(startPos.x, startPos.y + 70f, -4f);
            transform.localScale = Vector3.one;
            tmp.text = text;
            tmp.color = color;

            if (meshRenderer != null)
            {
                meshRenderer.sortingOrder = 5500;
            }

            if (floatRoutine != null) StopCoroutine(floatRoutine);
            floatRoutine = StartCoroutine(FloatRoutine());
        }

        private IEnumerator FloatRoutine()
        {
            float duration = 1.15f;
            float elapsed = 0f;
            Vector3 start = transform.position;
            Vector3 end = start + new Vector3(0f, 85f, 0f);
            Color baseColor = tmp.color;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - Mathf.Pow(1f - t, 3f);

                transform.position = Vector3.Lerp(start, end, eased);

                if (t > 0.55f)
                {
                    float alpha = Mathf.Lerp(1f, 0f, (t - 0.55f) / 0.45f);
                    tmp.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
                }

                yield return null;
            }

            if (WorldCoinPopupManager.Instance != null)
            {
                WorldCoinPopupManager.Instance.ReturnPopup(this);
            }
        }
    }
}
