using UnityEngine;
using UnityEngine.UI;

namespace VRSim.AccidentInvestigation
{
    /// <summary>
    /// Canvas UI Manager controlling HUD progress, evidence inspection card, final report modal,
    /// warning modals, and result screens.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [Header("HUD Elements")]
        [Tooltip("Text displaying evidence progress (e.g. Evidence: 3 / 5).")]
        public Text progressText;
        [Tooltip("Text displaying controls and current instructions.")]
        public Text instructionText;
        [Tooltip("Button to open the final report modal.")]
        public Button openReportButton;

        [Header("Evidence Inspection Card Modal")]
        public GameObject evidenceModalPanel;
        public Text evidenceModalTitle;
        public Text evidenceModalDescription;
        public Text evidenceModalStatus;
        public Button closeEvidenceModalButton;

        [Header("Final Report Modal")]
        public GameObject finalReportPanel;
        public Dropdown causeDropdown;
        public Button submitReportButton;
        public Button cancelReportButton;

        [Header("Result / Feedback Modal")]
        public GameObject resultModalPanel;
        public Text resultModalTitle;
        public Text resultModalDescription;
        public Button retryOrCloseResultButton;

        [Header("Warning Alert Modal")]
        public GameObject warningModalPanel;
        public Text warningModalText;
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
                instructionText.text = "Controls: WASD (Move) | Q/E (Down/Up) | Right-Click + Drag (Look Around) | Left-Click (Interact)";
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
                // Populate dropdown if causes are specified in manager
                if (causeDropdown != null && InvestigationManager.Instance != null)
                {
                    causeDropdown.ClearOptions();
                    var options = new System.Collections.Generic.List<string>(InvestigationManager.Instance.causeOptions);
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
