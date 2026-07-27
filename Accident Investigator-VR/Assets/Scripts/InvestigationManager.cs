using System.Collections.Generic;
using UnityEngine;

namespace VRSim.AccidentInvestigation
{
    /// <summary>
    /// Core Investigation Manager: Tracks evidence discovery progress, prevents early completion,
    /// validates final accident cause submissions, and supports retry flow.
    /// </summary>
    public class InvestigationManager : MonoBehaviour
    {
        public static InvestigationManager Instance { get; private set; }

        [Header("Investigation Requirements")]
        [Tooltip("Minimum number of evidence items user must inspect before completing investigation.")]
        public int minRequiredEvidence = 4;
        [Tooltip("Index of the correct accident cause (0-indexed). 0: Electrical Short Circuit.")]
        public int correctCauseIndex = 0;

        [Header("Accident Cause Options")]
        public string[] causeOptions = new string[]
        {
            "Electrical Short Circuit in Damaged Power Box",
            "Chemical Leak from Corroded Barrels",
            "Structural Collapse from Heavy Debris",
            "Operator Error / Unsafe Machinery Operation"
        };

        [Header("Current Progress (Read Only)")]
        public int totalEvidenceCount = 0;
        public int identifiedEvidenceCount = 0;

        private List<EvidenceItem> sceneEvidenceItems = new List<EvidenceItem>();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            FindAllEvidenceInScene();
        }

        public void FindAllEvidenceInScene()
        {
            sceneEvidenceItems.Clear();
            EvidenceItem[] items = FindObjectsOfType<EvidenceItem>();
            sceneEvidenceItems.AddRange(items);

            totalEvidenceCount = sceneEvidenceItems.Count;
            RecalculateProgress();

            Debug.Log($"[InvestigationManager] Found {totalEvidenceCount} evidence items in scene.");
        }

        public void OnEvidenceIdentified(EvidenceItem item, bool isFirstTime)
        {
            RecalculateProgress();
        }

        private void RecalculateProgress()
        {
            int count = 0;
            foreach (var item in sceneEvidenceItems)
            {
                if (item != null && item.isIdentified)
                {
                    count++;
                }
            }
            identifiedEvidenceCount = count;

            // Update UI HUD
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdateProgressHUD(identifiedEvidenceCount, totalEvidenceCount, minRequiredEvidence);
            }
        }

        /// <summary>
        /// Validates submission of the final accident report.
        /// </summary>
        /// <param name="selectedCauseIndex">Chosen index from dropdown/radio buttons</param>
        public void SubmitInvestigationReport(int selectedCauseIndex)
        {
            // Requirement Check: Prevent early completion without sufficient interaction
            if (identifiedEvidenceCount < minRequiredEvidence)
            {
                string warningMsg = $"Insufficient Evidence Collected!\nYou have identified {identifiedEvidenceCount}/{totalEvidenceCount} items. Minimum required: {minRequiredEvidence}. Please inspect more scene evidence before submitting.";
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ShowWarningModal(warningMsg);
                }
                return;
            }

            // Check if decision is correct
            if (selectedCauseIndex == correctCauseIndex)
            {
                string successTitle = "INVESTIGATION COMPLETED SUCCESSFULLY!";
                string successMsg = $"Correct Conclusion!\nCause: {causeOptions[selectedCauseIndex]}\n\nYou identified {identifiedEvidenceCount} pieces of evidence and solved the accident scenario.";
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ShowResultModal(successTitle, successMsg, isSuccess: true);
                }
            }
            else
            {
                string failTitle = "INCORRECT CONCLUSION";
                string failMsg = $"The evidence does not support '{causeOptions[selectedCauseIndex]}'.\nReview the inspected clues (especially electrical systems and scorch marks) and try again.";
                if (UIManager.Instance != null)
                {
                    UIManager.Instance.ShowResultModal(failTitle, failMsg, isSuccess: false);
                }
            }
        }

        public bool CanSubmitReport()
        {
            return identifiedEvidenceCount >= minRequiredEvidence;
        }
    }
}
