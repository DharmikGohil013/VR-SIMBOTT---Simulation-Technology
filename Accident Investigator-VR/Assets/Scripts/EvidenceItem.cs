using UnityEngine;

namespace VRSim.AccidentInvestigation
{
    /// <summary>
    /// Attach this script to interactable objects in the factory scene (e.g. PowerBoxes, Barrels, Debris).
    /// Handles object highlight, evidence identification, and communication with InvestigationManager and UIManager.
    /// </summary>
    public class EvidenceItem : MonoBehaviour
    {
        [Header("Evidence Details")]
        [Tooltip("Unique ID for this evidence point.")]
        public string evidenceID = "EV_01";
        [Tooltip("Display name for the evidence.")]
        public string evidenceTitle = "Damaged Power Box";
        [TextArea(3, 5)]
        [Tooltip("Detailed clue description shown upon inspection.")]
        public string description = "Heavy scorch marks and melted wire insulation found near the circuit breaker. Indicates electrical short circuit.";
        [Tooltip("Is this item a direct root cause clue?")]
        public bool isKeyEvidence = true;

        [Header("Visual Feedback")]
        [Tooltip("Color to highlight object when identified.")]
        public Color identifiedColor = Color.yellow;

        [Header("State (Read Only)")]
        public bool isIdentified = false;

        private Renderer[] renderers;
        private Color[] originalColors;

        private void Awake()
        {
            renderers = GetComponentsInChildren<Renderer>();
            if (renderers != null && renderers.Length > 0)
            {
                originalColors = new Color[renderers.Length];
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i].material.HasProperty("_Color"))
                    {
                        originalColors[i] = renderers[i].material.color;
                    }
                    else
                    {
                        originalColors[i] = Color.white;
                    }
                }
            }
        }

        /// <summary>
        /// Called when player clicks or raycasts this evidence item.
        /// </summary>
        public void Interact()
        {
            bool firstTimeIdentified = !isIdentified;
            isIdentified = true;

            // Highlight the object visually
            ApplyHighlight();

            // Notify Investigation Manager & UI Manager
            if (InvestigationManager.Instance != null)
            {
                InvestigationManager.Instance.OnEvidenceIdentified(this, firstTimeIdentified);
            }

            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowEvidenceDetail(evidenceTitle, description, isIdentified);
            }

            Debug.Log($"[EvidenceItem] Interacted with: {evidenceTitle} (Identified: {isIdentified})");
        }

        private void ApplyHighlight()
        {
            if (renderers == null) return;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] != null && renderers[i].material != null && renderers[i].material.HasProperty("_Color"))
                {
                    renderers[i].material.color = identifiedColor;
                }
            }
        }
    }
}
