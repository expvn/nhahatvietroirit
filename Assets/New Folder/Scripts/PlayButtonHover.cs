using UnityEngine;
using UnityEngine.EventSystems;

public class PlayButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Bóng thoại chữ Chơi nào")]
    public GameObject speechBubble;

    public bool usePopAnimation = true;
    public float popSpeed = 12f;

    private Vector3 targetScale = Vector3.zero;
    private Vector3 originalScale = Vector3.one;

    void Start()
    {
        if (speechBubble != null)
        {
            originalScale = speechBubble.transform.localScale;
            targetScale = Vector3.zero;
            speechBubble.transform.localScale = Vector3.zero;
            speechBubble.SetActive(false);
        }
    }

    void Update()
    {
        if (usePopAnimation && speechBubble != null && speechBubble.activeSelf)
        {
            speechBubble.transform.localScale = Vector3.Lerp(
                speechBubble.transform.localScale, 
                targetScale, 
                Time.unscaledDeltaTime * popSpeed
            );

            if (targetScale == Vector3.zero && speechBubble.transform.localScale.x <= 0.05f)
            {
                speechBubble.transform.localScale = Vector3.zero;
                speechBubble.SetActive(false);
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (speechBubble != null)
        {
            speechBubble.SetActive(true);
            if (usePopAnimation)
                targetScale = originalScale;
            else
                speechBubble.transform.localScale = originalScale;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (speechBubble != null)
        {
            if (usePopAnimation)
                targetScale = Vector3.zero;
            else
                speechBubble.SetActive(false);
        }
    }
}