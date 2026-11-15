using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace RoiRit.World
{
    public class CameraPanningController : MonoBehaviour
    {
        [Header("Movement Speed")]
        public float moveSpeed = 400f;
        public float dragSpeed = 1.0f;
        public float smoothTime = 0.1f;

        [Header("Zoom Settings")]
        public float minZoom = 250f;
        public float maxZoom = 900f;
        public float zoomSpeed = 80f;

        [Header("Bounds Box (Collider)")]
        public Collider2D boundsCollider;

        private Camera cam;
        private Vector3 targetPos;
        private Vector3 currentVelocity;
        private Vector3 dragOrigin;
        private bool isDragging = false;
        private float minX, maxX, minY, maxY;

        private void Awake()
        {
            cam = GetComponent<Camera>();
            targetPos = transform.position;
        }

        private void Start()
        {
            UpdateBounds();
        }

        public void UpdateBounds()
        {
            if (boundsCollider == null || cam == null) return;

            float camHalfHeight = cam.orthographicSize;
            float camHalfWidth = camHalfHeight * cam.aspect;

            Bounds b = boundsCollider.bounds;

            if (b.size.x > camHalfWidth * 2)
            {
                minX = b.min.x + camHalfWidth;
                maxX = b.max.x - camHalfWidth;
            }
            else
            {
                minX = maxX = b.center.x;
            }

            if (b.size.y > camHalfHeight * 2)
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
            HandleKeyboardInput();
            HandleMouseDragInput();
            HandleZoomInput();

            // Smooth position lerp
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
                Vector3 move = new Vector3(h, v, 0f).normalized * moveSpeed * Time.deltaTime;
                targetPos += move;
            }
        }

        private void HandleMouseDragInput()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null)
            {
                // Right click or middle click to drag
                if (Mouse.current.rightButton.wasPressedThisFrame || Mouse.current.middleButton.wasPressedThisFrame)
                {
                    dragOrigin = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                    isDragging = true;
                }
                else if (Mouse.current.rightButton.isPressed || Mouse.current.middleButton.isPressed)
                {
                    if (isDragging)
                    {
                        Vector3 currentMouseWorld = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                        Vector3 diff = dragOrigin - currentMouseWorld;
                        targetPos += diff * dragSpeed;
                        dragOrigin = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                    }
                }
                else
                {
                    isDragging = false;
                }
            }
#else
            if (Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
            {
                dragOrigin = cam.ScreenToWorldPoint(Input.mousePosition);
                isDragging = true;
            }
            else if (Input.GetMouseButton(1) || Input.GetMouseButton(2))
            {
                if (isDragging)
                {
                    Vector3 currentMouseWorld = cam.ScreenToWorldPoint(Input.mousePosition);
                    Vector3 diff = dragOrigin - currentMouseWorld;
                    targetPos += diff * dragSpeed;
                    dragOrigin = cam.ScreenToWorldPoint(Input.mousePosition);
                }
            }
            else
            {
                isDragging = false;
            }
#endif
        }

        private void HandleZoomInput()
        {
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
