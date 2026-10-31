
using UnityEngine;
using TMPro;

public class HardwarePartInfo : MonoBehaviour
{
    public GameObject infoPanel;
    public TMP_Text partTitleText;
    public TMP_Text partDescriptionText;

    public GameObject cpuLessonTitle;
    public GameObject cpuDescription;
    public GameObject cpuFunctions;
    public GameObject mainBackButton;
    public GameObject partButtonsGroup;

    public string partTitle;

    [TextArea(3, 5)]
    public string partDescription;

    // Click on a 3D hardware part
    private void OnMouseDown()
    {
        ShowPartInfo();
    }

    // Called by UI buttons
    public void ShowPartInfo()
    {
        if (infoPanel == null ||
            partTitleText == null ||
            partDescriptionText == null)
        {
            Debug.LogWarning(
                "Hardware Part Info references are missing!"
            );
            return;
        }

        // Hide main lesson elements
        if (cpuLessonTitle != null)
            cpuLessonTitle.SetActive(false);

        if (cpuDescription != null)
            cpuDescription.SetActive(false);

        if (cpuFunctions != null)
            cpuFunctions.SetActive(false);

        if (mainBackButton != null)
            mainBackButton.SetActive(false);

        if (partButtonsGroup != null)
            partButtonsGroup.SetActive(false);

        // Show selected part information
        partTitleText.text = partTitle;
        partDescriptionText.text = partDescription;

        infoPanel.SetActive(true);
    }

    // Return to main lesson view
    public void BackToMainView()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);

        if (cpuLessonTitle != null)
            cpuLessonTitle.SetActive(true);

        if (cpuDescription != null)
            cpuDescription.SetActive(true);

        if (cpuFunctions != null)
            cpuFunctions.SetActive(true);

        if (mainBackButton != null)
            mainBackButton.SetActive(true);

        if (partButtonsGroup != null)
            partButtonsGroup.SetActive(true);
    }
}
