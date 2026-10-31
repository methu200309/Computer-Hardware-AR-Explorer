
using UnityEngine;
using TMPro;

public class HardwarePartInfo : MonoBehaviour
{
    [Header("Info Panel")]
    public GameObject infoPanel;
    public GameObject infoBackButton;
    public TMP_Text partTitleText;
    public TMP_Text partDescriptionText;

    [Header("Main Lesson UI")]
    public GameObject cpuLessonTitle;
    public GameObject cpuDescription;
    public GameObject cpuFunctions;
    public GameObject mainBackButton;
    public GameObject partButtonsGroup;

    [Header("Part Information")]
    public string partTitle;

    [TextArea(3, 5)]
    public string partDescription;

    // Called when a 3D hardware part is clicked
    private void OnMouseDown()
    {
        ShowPartInfo();
    }

    // Called when a part button is clicked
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

        // Hide main lesson UI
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

        // Update selected part information
        partTitleText.text = partTitle;
        partDescriptionText.text = partDescription;

        // Show information panel
        infoPanel.SetActive(true);

        // Show small BACK button
        if (infoBackButton != null)
            infoBackButton.SetActive(true);
    }

    // Called when the info BACK button is clicked
    public void BackToMainView()
    {
        // Hide information panel
        if (infoPanel != null)
            infoPanel.SetActive(false);

        // Hide small BACK button
        if (infoBackButton != null)
            infoBackButton.SetActive(false);

        // Restore main lesson UI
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
