using UnityEngine;
using UnityEngine.EventSystems;
using RoiRit.Core;
using RoiRit.UI;

namespace RoiRit.World
{
    public enum InteractableType
    {
        ToHeStall,
        PuppetWorkshop,
        PuppetStage,
        TicketBooth,
        SouvenirStall
    }

    [RequireComponent(typeof(Collider2D))]
    public class WorldInteractable : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Facility Type")]
        public InteractableType facilityType;
        public string facilityName = "Địa điểm";

        [Header("Visual Feedback")]
        public Transform visualTransform;
        public GameObject hoverIndicator;
        public float hoverScaleMultiplier = 1.05f;

        private Vector3 originalScale;
        public bool isHovered { get; private set; } = false;

        private void Awake()
        {
            if (visualTransform == null) visualTransform = transform;
            originalScale = visualTransform.localScale;

            if (hoverIndicator != null)
                hoverIndicator.SetActive(false);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isHovered = true;
            if (visualTransform != null)
                visualTransform.localScale = originalScale * hoverScaleMultiplier;
            if (hoverIndicator != null)
                hoverIndicator.SetActive(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            isHovered = false;
            if (visualTransform != null)
                visualTransform.localScale = originalScale;
            if (hoverIndicator != null)
                hoverIndicator.SetActive(false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            // Ignore clicks that dragged camera meaningfully
            if (Vector2.Distance(eventData.pressPosition, eventData.position) > 15f) return;

            TriggerInteraction();
        }

        public void TriggerInteraction()
        {
            string modalKey = "";
            switch (facilityType)
            {
                case InteractableType.ToHeStall:
                    modalKey = "Stall_ToHe";
                    break;
                case InteractableType.PuppetWorkshop:
                    modalKey = "Stall_PuppetWorkshop";
                    break;
                case InteractableType.SouvenirStall:
                    modalKey = "Stall_Souvenir";
                    break;
                case InteractableType.PuppetStage:
                    modalKey = "Stage";
                    break;
                case InteractableType.TicketBooth:
                    modalKey = "TicketBooth";
                    break;
            }

            if (UIManager.Instance != null)
            {
                UIManager.Instance.OpenModal(modalKey);
            }
            else
            {
                GameEvents.TriggerOpenModal(modalKey);
            }
        }
    }
}
