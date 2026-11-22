
using UnityEngine;

public class LessonNarrationManager : MonoBehaviour
{
    public AudioSource narrationAudio;
    public UIGradient speakerGradient;

    private bool wasPlaying;

    private readonly Color activeTop =
        new Color32(73, 230, 247, 255);

    private readonly Color activeBottom =
        new Color32(8, 121, 178, 255);

    private readonly Color normalColor =
        new Color32(16, 44, 73, 255);

    private void Start()
    {
        UpdateSpeakerButton();
    }

    private void Update()
    {
        if (narrationAudio == null)
            return;

        if (wasPlaying != narrationAudio.isPlaying)
        {
            UpdateSpeakerButton();
        }
    }

    public void ToggleNarration()
    {
        if (narrationAudio == null)
            return;

        bool soundEnabled =
            PlayerPrefs.GetInt("SoundEffects", 1) == 1;

        if (!soundEnabled)
        {
            narrationAudio.Stop();
        }
        else if (narrationAudio.isPlaying)
        {
            narrationAudio.Stop();
        }
        else
        {
            narrationAudio.Play();
        }

        UpdateSpeakerButton();
    }

    private void UpdateSpeakerButton()
    {
        if (narrationAudio == null ||
            speakerGradient == null)
            return;

        bool isPlaying = narrationAudio.isPlaying;

        if (isPlaying)
        {
            speakerGradient.topColor = activeTop;
            speakerGradient.bottomColor = activeBottom;
        }
        else
        {
            speakerGradient.topColor = normalColor;
            speakerGradient.bottomColor = normalColor;
        }

        // Refresh the gradient
        speakerGradient.enabled = false;
        speakerGradient.enabled = true;

        wasPlaying = isPlaying;
    }
}
