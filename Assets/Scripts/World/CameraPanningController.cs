using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace RoiRit.World
{
    /// <summary>
    /// Handles smooth camera panning via Keyboard (WASD / Arrow keys).
    /// Mouse click-and-drag panning and scroll-wheel zoom are intentionally disabled so the mouse
    /// is dedicated cleanly to clicking stalls, stage, ticket booth, and dropped bonus coins.
    /// </summary>
    public class CameraPanningController : MonoBehaviour
    {
        [Header("Movement Speed")]
        public float moveSpeed = 900f;
        [HideInInspector] public float dragSpeed = 1.0f; // Retained for Inspector serialization compatibility
        public float smoothTime = 0.08f;

        [HideInInspector] public float minZoom = 250f;
        [HideInInspector] public float maxZoom = 950f;
        [HideInInspector] public float zoomSpeed = 80f;

        [Header("Bounds Box (Collider)")]
        public Collider2D boundsCollider;

        private Camera cam;
        private Vector3 targetPos;
        private Vector3 currentVelocity;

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
    }
}
