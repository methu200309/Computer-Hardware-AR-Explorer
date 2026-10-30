
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PreQuizManager : MonoBehaviour
{
    public TMP_Text questionText;
    public TMP_Text questionNumberText;
    public Button[] answerButtons;

    private string[] questions =
    {
        "What is the main function of a CPU?",
        "What is RAM used for?",
        "What is the main purpose of a motherboard?",
        "Which component is known as the brain of the computer?",
        "What happens to RAM data when the computer is turned off?"
    };

    private string[,] answers =
    {
        {
            "Process instructions and data",
            "Store files permanently",
            "Display images on screen",
            "Connect to the internet"
        },
        {
            "Print documents",
            "Provide power",
            "Store temporary data",
            "Display videos"
        },
        {
            "Store photos",
            "Connect computer components",
            "Play sounds",
            "Cool the CPU"
        },
        {
            "RAM",
            "Hard Drive",
            "Monitor",
            "CPU"
        },
        {
            "It is saved permanently",
            "It is lost",
            "It is printed",
            "It moves to the monitor"
        }
    };

    // Correct answers: A, C, B, D, B
    private int[] correctAnswers = { 0, 2, 1, 3, 1 };

    private int currentQuestion = 0;

    void Start()
    {
        ShowQuestion();
    }

    void ShowQuestion()
    {
        questionText.text = questions[currentQuestion];

        questionNumberText.text =
            "Question " + (currentQuestion + 1) +
            " of " + questions.Length;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int answerIndex = i;

            answerButtons[i].GetComponentInChildren<TMP_Text>().text =
                ((char)('A' + i)) + ". " +
                answers[currentQuestion, i];

            answerButtons[i].onClick.RemoveAllListeners();

            answerButtons[i].onClick.AddListener(
                () => SelectAnswer(answerIndex)
            );
        }
    }

    public void SelectAnswer(int answerIndex)
    {
        // Check whether the selected answer is correct
        if (answerIndex == correctAnswers[currentQuestion])
        {
            Debug.Log("Correct Answer!");
        }
        else
        {
            Debug.Log("Wrong Answer!");
        }

        // Move to the next question
        currentQuestion++;

        if (currentQuestion < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            questionText.text = "Pre-Quiz Completed!";
            questionNumberText.text = "Well Done!";

            foreach (Button button in answerButtons)
            {
                button.gameObject.SetActive(false);
            }
        }
    }
}
