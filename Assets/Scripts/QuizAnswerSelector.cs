
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class QuizAnswerSelector : MonoBehaviour
{
    public Button[] answerButtons;

    public Color normalColor = new Color32(30, 83, 130, 255);
    public Color selectedColor = new Color32(25, 216, 244, 255);
    public Color hoverColor = new Color32(39, 141, 194, 255);

    public int selectedAnswer = -1;

    public void SelectAnswer(int answerIndex)
    {
        selectedAnswer = answerIndex;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            ColorBlock colors = answerButtons[i].colors;

            colors.normalColor = (i == selectedAnswer)
                ? selectedColor
                : normalColor;

            colors.highlightedColor = (i == selectedAnswer)
                ? selectedColor
                : hoverColor;

            colors.selectedColor = (i == selectedAnswer)
                ? selectedColor
                : normalColor;

            answerButtons[i].colors = colors;
        }

        // Remove UI navigation focus after clicking.
        EventSystem.current?.SetSelectedGameObject(null);
    }
}
