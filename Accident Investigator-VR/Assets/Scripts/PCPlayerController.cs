using UnityEngine;

namespace VRSim.AccidentInvestigation
{
    /// <summary>
    /// PC Controller allowing First-Person / Fly-Cam navigation with WASD, Q/E vertical control,
    /// Mouse Look, Bounded Movement (clamped inside factory limits), and Raycast Interaction.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class PCPlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [Tooltip("Normal movement speed in meters per second.")]
        public float moveSpeed = 5.0f;
        [Tooltip("Sprint speed multiplier when holding Shift.")]
        public float sprintMultiplier = 2.0f;
        [Tooltip("Vertical speed for Q (down) and E (up).")]
        public float verticalSpeed = 3.0f;

        [Header("Look Settings")]
        [Tooltip("Mouse sensitivity for freelook.")]
        public float mouseSensitivity = 2.0f;
        [Tooltip("Hold Right Mouse Button to rotate camera, or leave false to lock cursor.")]
        public bool requireRightClickToLook = true;

        [Header("Factory Boundary Limits (World Coordinates)")]
        [Tooltip("Enable clamping camera position inside factory bounds.")]
        public bool enableBoundaryLimits = true;
        [Tooltip("Minimum X, Y, Z coordinates for camera inside factory.")]
        public Vector3 minBounds = new Vector3(-30f, 1f, -50f);
        [Tooltip("Maximum X, Y, Z coordinates for camera inside factory.")]
        public Vector3 maxBounds = new Vector3(30f, 15f, 50f);

        [Header("Interaction Settings")]
        [Tooltip("Maximum distance to interact with evidence items.")]
        public float interactDistance = 5.0f;
        [Tooltip("Layer mask for interactable objects (or set to Everything).")]
        public LayerMask interactLayerMask = ~0;

        private Camera cam;
        private float rotationX = 0f;
        private float rotationY = 0f;
        private bool isCursorLocked = false;

        private void Awake()
        {
            cam = GetComponent<Camera>();
            Vector3 currentEuler = transform.eulerAngles;
            rotationX = currentEuler.y;
            rotationY = -currentEuler.x;
        }

        private void Update()
        {
            HandleLook();
            HandleMovement();
            HandleInteraction();
            HandleCursorToggle();
        }

        private void HandleLook()
        {
            bool isLooking = !requireRightClickToLook || Input.GetMouseButton(1);

            if (isLooking)
            {
                if (requireRightClickToLook && !isCursorLocked)
                {
                    Cursor.lockState = CursorLockMode.Confined;
                }

                float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
                float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

                rotationX += mouseX;
                rotationY += mouseY;
                rotationY = Mathf.Clamp(rotationY, -85f, 85f);

                transform.rotation = Quaternion.Euler(-rotationY, rotationX, 0f);
            }
            else
            {
                if (requireRightClickToLook && !isCursorLocked)
                {
                    Cursor.lockState = CursorLockMode.None;
                }
            }
        }

        private void HandleMovement()
        {
            float speed = moveSpeed * (Input.GetKey(KeyCode.LeftShift) ? sprintMultiplier : 1.0f);

            // Horizontal Movement (WASD)
            float moveX = Input.GetAxis("Horizontal"); // A/D
            float moveZ = Input.GetAxis("Vertical");   // W/S

            // Vertical Movement (Q: Down, E: Up)
            float moveY = 0f;
            if (Input.GetKey(KeyCode.E)) moveY += 1.0f;
            if (Input.GetKey(KeyCode.Q)) moveY -= 1.0f;

            Vector3 moveDirection = transform.right * moveX + transform.forward * moveZ;
            Vector3 deltaPosition = (moveDirection * speed + Vector3.up * (moveY * verticalSpeed)) * Time.deltaTime;

            Vector3 targetPos = transform.position + deltaPosition;

            // Clamp camera position inside factory boundaries
            if (enableBoundaryLimits)
            {
                targetPos.x = Mathf.Clamp(targetPos.x, minBounds.x, maxBounds.x);
                targetPos.y = Mathf.Clamp(targetPos.y, minBounds.y, maxBounds.y);
                targetPos.z = Mathf.Clamp(targetPos.z, minBounds.z, maxBounds.z);
            }

            transform.position = targetPos;
        }

        private void HandleInteraction()
        {
            // Left click or F key to interact
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F))
            {
                Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
                
                // If cursor is free, raycast from mouse position
                if (!isCursorLocked && requireRightClickToLook && !Input.GetMouseButton(1))
                {
                    ray = cam.ScreenPointToRay(Input.mousePosition);
                }

                if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayerMask))
                {
                    EvidenceItem evidence = hit.collider.GetComponentInParent<EvidenceItem>();
                    if (evidence != null)
                    {
                        evidence.Interact();
                    }
                }
            }
        }

        private void HandleCursorToggle()
        {
            // Toggle cursor lock with Tab
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                isCursorLocked = !isCursorLocked;
                Cursor.lockState = isCursorLocked ? CursorLockMode.Locked : CursorLockMode.None;
                Cursor.visible = !isCursorLocked;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (enableBoundaryLimits)
            {
                Gizmos.color = Color.green;
                Vector3 center = (minBounds + maxBounds) * 0.5f;
                Vector3 size = maxBounds - minBounds;
                Gizmos.DrawWireCube(center, size);
            }
        }
    }
}
