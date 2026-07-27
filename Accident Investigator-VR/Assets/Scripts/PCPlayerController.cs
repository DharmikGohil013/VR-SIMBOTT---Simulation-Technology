using UnityEngine;

namespace VRSim.AccidentInvestigation
{
    /// <summary>
    /// PC Fly-Camera Controller:
    /// - Continuous Mouse Freelook (no right-click needed by default) to turn camera 360°.
    /// - Movement relative to current camera heading (WASD moves in looking direction).
    /// - Vertical height control with Q (Down) and E (Up) or Space/Ctrl.
    /// - Supports both Unity New Input System and Legacy Input.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class PCPlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [Tooltip("Movement speed in meters per second.")]
        public float moveSpeed = 10.0f;
        [Tooltip("Sprint speed multiplier when holding Shift.")]
        public float sprintMultiplier = 2.0f;
        [Tooltip("Vertical speed for Q (down) and E (up).")]
        public float verticalSpeed = 6.0f;

        [Header("Look Settings")]
        [Tooltip("Mouse sensitivity for freelook.")]
        public float mouseSensitivity = 3.0f;
        [Tooltip("Set false so mouse directly rotates camera view without holding Right-Click.")]
        public bool requireRightClickToLook = false;

        [Header("Factory Boundary Limits (World Coordinates)")]
        public bool enableBoundaryLimits = false;
        public Vector3 minBounds = new Vector3(-80f, 0.5f, -120f);
        public Vector3 maxBounds = new Vector3(80f, 30f, 120f);

        [Header("Interaction Settings")]
        public float interactDistance = 15.0f;
        public LayerMask interactLayerMask = ~0;

        private Camera cam;
        private float rotationX = 0f;
        private float rotationY = 0f;
        private bool isUsingNewInputSystem = false;

        private void Awake()
        {
            cam = GetComponent<Camera>();

            Vector3 currentEuler = transform.eulerAngles;
            rotationX = currentEuler.y;
            rotationY = currentEuler.x;
            if (rotationY > 180f) rotationY -= 360f;

#if ENABLE_INPUT_SYSTEM
            isUsingNewInputSystem = true;
#endif

            // Auto-disable VR TrackedPoseDriver components so camera rotates freely
            MonoBehaviour[] components = GetComponents<MonoBehaviour>();
            foreach (var comp in components)
            {
                if (comp != null && comp != this && comp.GetType().Name.Contains("TrackedPoseDriver"))
                {
                    comp.enabled = false;
                    Debug.Log($"[PCPlayerController] Disabled {comp.GetType().Name} for free PC camera look.");
                }
            }
        }

        private void Start()
        {
            Debug.Log("[PCPlayerController] Freelook Fly-Cam active! Move mouse to look around factory, WASD to move in view direction, Q/E for up/down.");
        }

        private void Update()
        {
            try
            {
                HandleLook();
                HandleMovement();
                HandleInteraction();
            }
            catch (System.InvalidOperationException ex)
            {
                isUsingNewInputSystem = true;
                Debug.LogWarning($"[PCPlayerController] Input Exception: {ex.Message}");
            }
        }

        private void HandleLook()
        {
            float mouseX = 0f;
            float mouseY = 0f;
            bool shouldLook = !requireRightClickToLook;

#if ENABLE_INPUT_SYSTEM
            var mouse = UnityEngine.InputSystem.Mouse.current;
            var keyboard = UnityEngine.InputSystem.Keyboard.current;

            if (mouse != null)
            {
                if (requireRightClickToLook && mouse.rightButton.isPressed)
                {
                    shouldLook = true;
                }

                if (shouldLook)
                {
                    Vector2 delta = mouse.delta.ReadValue();
                    mouseX = delta.x * mouseSensitivity * 0.15f;
                    mouseY = delta.y * mouseSensitivity * 0.15f;
                }
            }

            if (keyboard != null)
            {
                if (keyboard.rightArrowKey.isPressed) mouseX += mouseSensitivity * 0.8f;
                if (keyboard.leftArrowKey.isPressed) mouseX -= mouseSensitivity * 0.8f;
                if (keyboard.upArrowKey.isPressed) mouseY += mouseSensitivity * 0.8f;
                if (keyboard.downArrowKey.isPressed) mouseY -= mouseSensitivity * 0.8f;
            }
#else
            if (!isUsingNewInputSystem)
            {
                if (requireRightClickToLook && Input.GetMouseButton(1))
                {
                    shouldLook = true;
                }

                if (shouldLook)
                {
                    mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
                    mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
                }

                if (Input.GetKey(KeyCode.RightArrow)) mouseX += mouseSensitivity * 0.8f;
                if (Input.GetKey(KeyCode.LeftArrow)) mouseX -= mouseSensitivity * 0.8f;
                if (Input.GetKey(KeyCode.UpArrow)) mouseY += mouseSensitivity * 0.8f;
                if (Input.GetKey(KeyCode.DownArrow)) mouseY -= mouseSensitivity * 0.8f;
            }
#endif

            if (mouseX != 0f || mouseY != 0f)
            {
                rotationX += mouseX;
                rotationY -= mouseY;
                rotationY = Mathf.Clamp(rotationY, -89f, 89f);

                transform.rotation = Quaternion.Euler(rotationY, rotationX, 0f);
            }
        }

        private void HandleMovement()
        {
            float moveX = 0f;
            float moveZ = 0f;
            float moveY = 0f;
            bool isSprinting = false;

#if ENABLE_INPUT_SYSTEM
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.wKey.isPressed) moveZ += 1.0f;
                if (keyboard.sKey.isPressed) moveZ -= 1.0f;
                if (keyboard.dKey.isPressed) moveX += 1.0f;
                if (keyboard.aKey.isPressed) moveX -= 1.0f;

                if (keyboard.eKey.isPressed || keyboard.spaceKey.isPressed) moveY += 1.0f;
                if (keyboard.qKey.isPressed || keyboard.leftCtrlKey.isPressed) moveY -= 1.0f;

                if (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed) isSprinting = true;
            }
#else
            if (!isUsingNewInputSystem)
            {
                if (Input.GetKey(KeyCode.W)) moveZ += 1.0f;
                if (Input.GetKey(KeyCode.S)) moveZ -= 1.0f;
                if (Input.GetKey(KeyCode.D)) moveX += 1.0f;
                if (Input.GetKey(KeyCode.A)) moveX -= 1.0f;

                if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.Space)) moveY += 1.0f;
                if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.LeftControl)) moveY -= 1.0f;

                if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) isSprinting = true;
            }
#endif

            float speed = moveSpeed * (isSprinting ? sprintMultiplier : 1.0f);

            // Move relative to current camera orientation (Fly-Cam mode)
            Vector3 forward = transform.forward;
            Vector3 right = transform.right;

            Vector3 moveDirection = (right * moveX + forward * moveZ).normalized;
            Vector3 deltaPosition = (moveDirection * speed + Vector3.up * (moveY * verticalSpeed)) * Time.deltaTime;

            Vector3 targetPos = transform.position + deltaPosition;

            if (enableBoundaryLimits && maxBounds.x > minBounds.x && maxBounds.y > minBounds.y && maxBounds.z > minBounds.z)
            {
                targetPos.x = Mathf.Clamp(targetPos.x, minBounds.x, maxBounds.x);
                targetPos.y = Mathf.Clamp(targetPos.y, minBounds.y, maxBounds.y);
                targetPos.z = Mathf.Clamp(targetPos.z, minBounds.z, maxBounds.z);
            }

            transform.position = targetPos;
        }

        private void HandleInteraction()
        {
            bool interactPressed = false;
            Vector2 mouseScreenPos = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
            var mouse = UnityEngine.InputSystem.Mouse.current;
            var keyboard = UnityEngine.InputSystem.Keyboard.current;

            if (mouse != null)
            {
                mouseScreenPos = mouse.position.ReadValue();
                if (mouse.leftButton.wasPressedThisFrame) interactPressed = true;
            }
            if (keyboard != null && keyboard.fKey.wasPressedThisFrame)
            {
                interactPressed = true;
            }
#else
            if (!isUsingNewInputSystem)
            {
                mouseScreenPos = Input.mousePosition;
                if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F)) interactPressed = true;
            }
#endif

            if (interactPressed)
            {
                Ray ray = cam.ScreenPointToRay(mouseScreenPos);

                if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayerMask))
                {
                    EvidenceItem evidence = hit.collider.GetComponentInParent<EvidenceItem>();
                    if (evidence != null)
                    {
                        evidence.Interact();
                    }
                    else
                    {
                        Debug.Log($"[PCPlayerController] Raycast hit object: '{hit.collider.name}'");
                    }
                }
            }
        }
    }
}
