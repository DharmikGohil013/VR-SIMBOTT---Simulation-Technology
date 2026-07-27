using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace VRSim.AccidentInvestigation
{
    /// <summary>
    /// Canvas UI Manager supporting TextMeshPro (TMP_Text & TMP_Dropdown) as well as legacy UI.
    /// Controls HUD progress, evidence inspection card, final report dropdown modal, warning modal, and result modal.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("HUD Elements (TextMeshPro Supported)")]
        [Tooltip("Text displaying evidence progress (e.g. Evidence: 3 / 5).")]
        public TMP_Text progressText;
        [Tooltip("Text displaying controls and current instructions.")]
        public TMP_Text instructionText;
        [Tooltip("Button to open the final report modal.")]
        public Button openReportButton;

        [Header("Evidence Inspection Card Modal")]
        public GameObject evidenceModalPanel;
        public TMP_Text evidenceModalTitle;
        public TMP_Text evidenceModalDescription;
        public TMP_Text evidenceModalStatus;
        public Button closeEvidenceModalButton;

        [Header("Final Report Modal (TextMeshPro Supported)")]
        public GameObject finalReportPanel;
        public TMP_Dropdown causeDropdown;
        public Button submitReportButton;
        public Button cancelReportButton;

        [Header("Result / Feedback Modal")]
        public GameObject resultModalPanel;
        public TMP_Text resultModalTitle;
        public TMP_Text resultModalDescription;
        public Button retryOrCloseResultButton;

        [Header("Warning Alert Modal")]
        public GameObject warningModalPanel;
        public TMP_Text warningModalText;
        public Button closeWarningButton;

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
            SetupButtonListeners();
            HideAllModals();

            if (instructionText != null)
            {
                instructionText.text = "WASD: Move | Q/E: Elevation | Mouse: Look | Left-Click: Inspect";
            }
        }

        private void SetupButtonListeners()
        {
            if (openReportButton != null)
                openReportButton.onClick.AddListener(OpenFinalReportModal);

            if (closeEvidenceModalButton != null)
                closeEvidenceModalButton.onClick.AddListener(() => HidePanel(evidenceModalPanel));

            if (submitReportButton != null)
                submitReportButton.onClick.AddListener(OnSubmitReportClicked);

            if (cancelReportButton != null)
                cancelReportButton.onClick.AddListener(() => HidePanel(finalReportPanel));

            if (retryOrCloseResultButton != null)
                retryOrCloseResultButton.onClick.AddListener(() => HidePanel(resultModalPanel));

            if (closeWarningButton != null)
                closeWarningButton.onClick.AddListener(() => HidePanel(warningModalPanel));
        }

        public void UpdateProgressHUD(int current, int total, int required)
        {
            if (progressText != null)
            {
                progressText.text = $"Evidence Identified: {current} / {total} (Required: {required})";
            }
        }

        public void ShowEvidenceDetail(string title, string description, bool isIdentified)
        {
            if (evidenceModalPanel != null)
            {
                evidenceModalPanel.SetActive(true);
                if (evidenceModalTitle != null) evidenceModalTitle.text = title;
                if (evidenceModalDescription != null) evidenceModalDescription.text = description;
                if (evidenceModalStatus != null) evidenceModalStatus.text = isIdentified ? "Status: [IDENTIFIED EVIDENCE]" : "Status: [UNEXAMINED]";
            }
        }

        public void OpenFinalReportModal()
        {
            if (finalReportPanel != null)
            {
                // Populate TMP dropdown if causes are specified in manager
                if (causeDropdown != null && InvestigationManager.Instance != null)
                {
                    causeDropdown.ClearOptions();
                    List<string> options = new List<string>(InvestigationManager.Instance.causeOptions);
                    causeDropdown.AddOptions(options);
                }

                finalReportPanel.SetActive(true);
            }
        }

        private void OnSubmitReportClicked()
        {
            if (InvestigationManager.Instance != null && causeDropdown != null)
            {
                int selectedIndex = causeDropdown.value;
                HidePanel(finalReportPanel);
                InvestigationManager.Instance.SubmitInvestigationReport(selectedIndex);
            }
        }

        public void ShowWarningModal(string message)
        {
            if (warningModalPanel != null)
            {
                warningModalPanel.SetActive(true);
                if (warningModalText != null) warningModalText.text = message;
            }
        }

        public void ShowResultModal(string title, string message, bool isSuccess)
        {
            if (resultModalPanel != null)
            {
                resultModalPanel.SetActive(true);
                if (resultModalTitle != null)
                {
                    resultModalTitle.text = title;
                    resultModalTitle.color = isSuccess ? Color.green : Color.red;
                }
                if (resultModalDescription != null) resultModalDescription.text = message;
            }
        }

        private void HidePanel(GameObject panel)
        {
            if (panel != null)
            {
                panel.SetActive(false);
            }
        }

        private void HideAllModals()
        {
            HidePanel(evidenceModalPanel);
            HidePanel(finalReportPanel);
            HidePanel(resultModalPanel);
            HidePanel(warningModalPanel);
        }
    }
}
