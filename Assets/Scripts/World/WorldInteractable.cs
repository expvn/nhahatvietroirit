using UnityEngine;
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
    public class WorldInteractable : MonoBehaviour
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

        private void OnMouseEnter()
        {
            // Do not highlight if mouse is over UI
            if (UnityEngine.EventSystems.EventSystem.current != null && 
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                return;

            isHovered = true;
            visualTransform.localScale = originalScale * hoverScaleMultiplier;
            if (hoverIndicator != null) hoverIndicator.SetActive(true);
        }

        private void OnMouseExit()
        {
            isHovered = false;
            visualTransform.localScale = originalScale;
            if (hoverIndicator != null) hoverIndicator.SetActive(false);
        }

        private void OnMouseDown()
        {
            if (UnityEngine.EventSystems.EventSystem.current != null && 
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                return;

            TriggerInteraction();
        }

        public void TriggerInteraction()
        {
            string modalKey = "";
            switch (facilityType)
            {
                case InteractableType.ToHeStall:
                    modalKey = "ToHe";
                    break;
                case InteractableType.PuppetWorkshop:
                    modalKey = "PuppetRepair";
                    break;
                case InteractableType.PuppetStage:
                    modalKey = "Stage";
                    break;
                case InteractableType.TicketBooth:
                    modalKey = "TicketBooth";
                    break;
                case InteractableType.SouvenirStall:
                    modalKey = "Staff";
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
