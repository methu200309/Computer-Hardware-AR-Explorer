
using UnityEngine;
using TMPro;
using System;

[Serializable]
public class SubtitleCue
{
    [TextArea(2, 4)]
    public string text;

    public float startTime;
    public float endTime;
}

public class LessonNarrationManager : MonoBehaviour
{
    public AudioSource narrationAudio;
    public UIGradient speakerGradient;

    [Header("Subtitles")]
    public TMP_Text subtitleText;
    public SubtitleCue[] subtitleCues;

    private bool wasPlaying;
    private string currentSubtitle = "";

    private readonly Color activeTop =
        new Color32(73, 230, 247, 255);

    private readonly Color activeBottom =
        new Color32(8, 121, 178, 255);

    private readonly Color normalColor =
        new Color32(16, 44, 73, 255);

    private void Start()
    {
        UpdateSpeakerButton();
        ClearSubtitle();
    }

    private void Update()
    {
        if (narrationAudio == null)
            return;

        if (wasPlaying != narrationAudio.isPlaying)
        {
            UpdateSpeakerButton();
        }

        UpdateSubtitle();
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

    private void UpdateSubtitle()
    {
        if (subtitleText == null)
            return;

        if (!narrationAudio.isPlaying)
        {
            ClearSubtitle();
            return;
        }

        float currentTime = narrationAudio.time;

        foreach (SubtitleCue cue in subtitleCues)
        {
            if (currentTime >= cue.startTime &&
                currentTime < cue.endTime)
            {
                if (currentSubtitle != cue.text)
                {
                    currentSubtitle = cue.text;
                    subtitleText.text = cue.text;
                }

                return;
            }
        }

        ClearSubtitle();
    }

    private void ClearSubtitle()
    {
        currentSubtitle = "";

        if (subtitleText != null)
            subtitleText.text = "";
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

        speakerGradient.enabled = false;
        speakerGradient.enabled = true;

        wasPlaying = isPlaying;
    }
}
