using RoiRit.Puppets;
using RoiRit.Managers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggablePuppetCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Dữ liệu con rối")]
    public PuppetData puppetData;

    private Canvas rootCanvas;
    private GameObject ghostPreview;
    private RectTransform ghostRect;

    void Awake()
    {
        rootCanvas = GetComponentInParent<Canvas>();
        if (rootCanvas != null) rootCanvas = rootCanvas.rootCanvas;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (puppetData == null || rootCanvas == null) return;

        ghostPreview = new GameObject("Ghost_Puppet", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        ghostPreview.transform.SetParent(rootCanvas.transform, false);
        ghostPreview.transform.SetAsLastSibling();

        ghostRect = ghostPreview.GetComponent<RectTransform>();
        ghostRect.sizeDelta = new Vector2(160, 160);

        Image img = ghostPreview.GetComponent<Image>();
        img.sprite = puppetData.puppetAvatar;
        img.raycastTarget = false;

        UpdateGhostPosition(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (ghostPreview != null) UpdateGhostPosition(eventData);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (ghostPreview != null) Destroy(ghostPreview);

        Camera cam = Camera.main;
        if (cam == null) cam = FindObjectOfType<Camera>();

        PuppetSlot[] allSlots = FindObjectsOfType<PuppetSlot>();
        PuppetSlot closestSlot = null;
        float minScreenDistance = 150f; 

        Vector2 dropPos = eventData.position;

        // Tìm bục gần vị trí thả chuột nhất
        foreach (PuppetSlot slot in allSlots)
        {
            if (slot == null) continue;

            Vector2 slotScreenPos;
            if (cam != null) slotScreenPos = cam.WorldToScreenPoint(slot.transform.position);
            else slotScreenPos = slot.transform.position;

            float dist = Vector2.Distance(dropPos, slotScreenPos);
            if (dist < minScreenDistance)
            {
                minScreenDistance = dist;
                closestSlot = slot;
            }
        }

        // BÁO CÁO QUA MANAGER ĐỂ XỬ LÝ LOGIC (SỬA LỖI TẠI ĐÂY)
        if (closestSlot != null && puppetData != null)
        {
            if (PuppetStageManager.Instance != null)
            {
                PuppetStageManager.Instance.TryDeployPuppet(puppetData, closestSlot);
            }
            else
            {
                Debug.LogError("Chưa có PuppetStageManager trong màn chơi!");
            }
        }
    }

    private void UpdateGhostPosition(PointerEventData eventData)
    {
        if (rootCanvas == null || ghostRect == null) return;
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rootCanvas.transform as RectTransform,
            eventData.position,
            rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera,
            out localPoint
        );
        ghostRect.localPosition = localPoint;
    }
}