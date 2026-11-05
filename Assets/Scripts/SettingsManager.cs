
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("Audio Settings")]
    public Toggle backgroundMusicToggle;
    public Toggle soundEffectsToggle;

    [Header("AR Controls")]
    public Toggle autoRotateToggle;
    public Slider rotationSpeedSlider;

    private void Start()
    {
        LoadSettings();
    }

    // Load saved settings
    public void LoadSettings()
    {
        backgroundMusicToggle.isOn =
            PlayerPrefs.GetInt("BackgroundMusic", 1) == 1;

        soundEffectsToggle.isOn =
            PlayerPrefs.GetInt("SoundEffects", 1) == 1;

        autoRotateToggle.isOn =
            PlayerPrefs.GetInt("AutoRotate", 1) == 1;

        rotationSpeedSlider.value =
            PlayerPrefs.GetFloat("RotationSpeed", 50f);
    }

    // Save settings
    public void SaveSettings()
    {
        PlayerPrefs.SetInt("BackgroundMusic",
            backgroundMusicToggle.isOn ? 1 : 0);

        PlayerPrefs.SetInt("SoundEffects",
            soundEffectsToggle.isOn ? 1 : 0);

        PlayerPrefs.SetInt("AutoRotate",
            autoRotateToggle.isOn ? 1 : 0);

        PlayerPrefs.SetFloat("RotationSpeed",
            rotationSpeedSlider.value);

        PlayerPrefs.Save();

        Debug.Log("Settings Saved Successfully!");
    }

    // Reset settings to default values
    public void ResetSettings()
    {
        backgroundMusicToggle.isOn = true;
        soundEffectsToggle.isOn = true;
        autoRotateToggle.isOn = true;
        rotationSpeedSlider.value = 50f;

        SaveSettings();

        Debug.Log("Settings Reset to Default!");
    }
}
