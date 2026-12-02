using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace RoiRit.World
{
    public class CameraPanningController : MonoBehaviour
    {
        [Header("Movement Speed")]
        public float moveSpeed = 1200f;
        public float dragSpeed = 1.0f;
        public float smoothTime = 0.08f;

        [Header("Zoom Settings")]
        public float minZoom = 350f;
        public float maxZoom = 1400f;
        public float zoomSpeed = 100f;

        [Header("Bounds Box (Collider)")]
        public Collider2D boundsCollider;

        private Camera cam;
        private Vector3 targetPos;
        private Vector3 currentVelocity;
        private Vector3 dragOriginWorld;
        private Vector2 pointerDownScreenPos;
        private bool isPointerDraggingCamera = false;
        private bool pointerStartedOverUI = false;
        private const float LEFT_DRAG_THRESHOLD_PX = 12f;

        private float minX, maxX, minY, maxY;

        private void Awake()
        {
            cam = GetComponent<Camera>();
            if (cam == null) cam = Camera.main;
            targetPos = transform.position;
        }

        private void Start()
        {
            if (boundsCollider == null)
            {
                GameObject cb = GameObject.Find("Camera_Bounds");
                if (cb != null) boundsCollider = cb.GetComponent<Collider2D>();
            }
            UpdateBounds();
        }

        public void UpdateBounds()
        {
            if (boundsCollider == null || cam == null) return;

            float camHalfHeight = cam.orthographicSize;
            float camHalfWidth = camHalfHeight * cam.aspect;

            Bounds b = boundsCollider.bounds;

            if (b.size.x > camHalfWidth * 2f)
            {
                minX = b.min.x + camHalfWidth;
                maxX = b.max.x - camHalfWidth;
            }
            else
            {
                minX = maxX = b.center.x;
            }

            if (b.size.y > camHalfHeight * 2f)
            {
                minY = b.min.y + camHalfHeight;
                maxY = b.max.y - camHalfHeight;
            }
            else
            {
                minY = maxY = b.center.y;
            }
        }

        private void Update()
        {
            if (cam == null) return;

            HandleKeyboardInput();
            HandleMouseDragInput();
            HandleZoomInput();

            Vector3 clampedPos = targetPos;
            if (boundsCollider != null)
            {
                clampedPos.x = Mathf.Clamp(targetPos.x, minX, maxX);
                clampedPos.y = Mathf.Clamp(targetPos.y, minY, maxY);
            }
            clampedPos.z = transform.position.z;

            transform.position = Vector3.SmoothDamp(transform.position, clampedPos, ref currentVelocity, smoothTime);
        }

        private void HandleKeyboardInput()
        {
            float h = 0f;
            float v = 0f;

#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null)
            {
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) h -= 1f;
                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) h += 1f;
                if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) v -= 1f;
                if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) v += 1f;
            }
#else
            h = Input.GetAxisRaw("Horizontal");
            v = Input.GetAxisRaw("Vertical");
#endif

            if (h != 0f || v != 0f)
            {
                Vector3 move = new Vector3(h, v, 0f).normalized * moveSpeed * Time.unscaledDeltaTime;
                targetPos += move;
            }
        }

        private void HandleMouseDragInput()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current == null) return;

            Vector2 screenPos = Mouse.current.position.ReadValue();
            bool anyDown = Mouse.current.rightButton.wasPressedThisFrame ||
                           Mouse.current.middleButton.wasPressedThisFrame ||
                           Mouse.current.leftButton.wasPressedThisFrame;

            if (anyDown)
            {
                pointerStartedOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                pointerDownScreenPos = screenPos;
                dragOriginWorld = cam.ScreenToWorldPoint(screenPos);
                isPointerDraggingCamera = false;
            }

            if (!pointerStartedOverUI)
            {
                bool rightOrMiddleHeld = Mouse.current.rightButton.isPressed || Mouse.current.middleButton.isPressed;
                bool leftHeld = Mouse.current.leftButton.isPressed;

                if (rightOrMiddleHeld || (leftHeld && Vector2.Distance(screenPos, pointerDownScreenPos) > LEFT_DRAG_THRESHOLD_PX))
                {
                    if (!isPointerDraggingCamera)
                    {
                        isPointerDraggingCamera = true;
                        dragOriginWorld = cam.ScreenToWorldPoint(screenPos);
                    }
                    else
                    {
                        Vector3 currentMouseWorld = cam.ScreenToWorldPoint(screenPos);
                        Vector3 diff = dragOriginWorld - currentMouseWorld;
                        targetPos += diff * dragSpeed;
                    }
                }
            }

            if (!Mouse.current.rightButton.isPressed && !Mouse.current.middleButton.isPressed && !Mouse.current.leftButton.isPressed)
            {
                isPointerDraggingCamera = false;
                pointerStartedOverUI = false;
            }
#endif
        }

        private void HandleZoomInput()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            float scroll = 0f;
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null)
                scroll = Mouse.current.scroll.ReadValue().y;
#else
            scroll = Input.GetAxis("Mouse ScrollWheel");
#endif

            if (Mathf.Abs(scroll) > 0.01f)
            {
                float targetSize = cam.orthographicSize - Mathf.Sign(scroll) * zoomSpeed;
                cam.orthographicSize = Mathf.Clamp(targetSize, minZoom, maxZoom);
                UpdateBounds();
            }
        }
    }
}
