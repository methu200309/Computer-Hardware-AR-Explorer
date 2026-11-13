
using UnityEngine;

public class QuizProgressBar : MonoBehaviour
{
    public RectTransform progressFill;

    public float fullWidth = 320f;
    public int totalQuestions = 10;

    public void UpdateProgress(int questionNumber)
    {
        float progress = (float)questionNumber / totalQuestions;

        progressFill.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            fullWidth * progress
        );
    }
}
