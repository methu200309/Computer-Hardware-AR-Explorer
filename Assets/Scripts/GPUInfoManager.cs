
using UnityEngine;
using TMPro;

public class GPUInfoManager : MonoBehaviour
{
    public GameObject infoPanel;
    public TMP_Text partTitleText;
    public TMP_Text partDescriptionText;

    [Header("GPU Lesson UI")]
    public GameObject gpuDescriptionText;
    public GameObject gpuFunctionsText;
    public GameObject gpuChipButton;
    public GameObject gpuFansButton;
    public GameObject gpuVRAMButton;

    void Start()
    {
        infoPanel.SetActive(false);
        ShowLessonUI(true);
    }

    public void ShowGPUChip()
    {
        ShowInfo("GPU CHIP",
            "The GPU chip processes graphics and visual data. " +
            "It renders images, videos, games, and 3D graphics.");
    }

    public void ShowFans()
    {
        ShowInfo("COOLING FANS",
            "Cooling fans remove heat from the graphics card. " +
            "They help prevent overheating.");
    }

    public void ShowVRAM()
    {
        ShowInfo("VRAM",
            "Video RAM stores graphics data such as textures " +
            "and images while the GPU is working.");
    }

    void ShowInfo(string title, string description)
    {
        partTitleText.text = title;
        partDescriptionText.text = description;

        ShowLessonUI(false);
        infoPanel.SetActive(true);
    }

    public void CloseInfo()
    {
        infoPanel.SetActive(false);
        ShowLessonUI(true);
    }

    void ShowLessonUI(bool show)
    {
        gpuDescriptionText.SetActive(show);
        gpuFunctionsText.SetActive(show);
        gpuChipButton.SetActive(show);
        gpuFansButton.SetActive(show);
        gpuVRAMButton.SetActive(show);
    }
}
