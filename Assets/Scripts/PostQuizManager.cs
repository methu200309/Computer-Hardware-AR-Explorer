
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PostQuizManager : MonoBehaviour
{
    public TMP_Text questionText;
    public TMP_Text questionNumberText;
    public Button[] answerButtons;

    private string[] questions =
    {
        "Which component executes program instructions?",
        "Why does a computer need RAM?",
        "What connects the CPU, RAM, and other components?",
        "Which component stores data temporarily?",
        "What is the main role of the CPU?"
    };

    private string[,] answers =
    {
        {
            "CPU",
            "Monitor",
            "Keyboard",
            "Printer"
        },
        {
            "To display images",
            "To print documents",
            "To hold data currently in use",
            "To provide internet access"
        },
        {
            "Hard Drive",
            "Motherboard",
            "Mouse",
            "Monitor"
        },
        {
            "Power Supply",
            "Printer",
            "Hard Drive",
            "RAM"
        },
        {
            "Process instructions",
            "Store files permanently",
            "Display images",
            "Supply electrical power"
        }
    };

    // Correct answers: A, C, B, D, A
    private int[] correctAnswers = { 0, 2, 1, 3, 0 };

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
        if (answerIndex == correctAnswers[currentQuestion])
        {
            Debug.Log("Correct Answer!");
        }
        else
        {
            Debug.Log("Wrong Answer!");
        }

        currentQuestion++;

        if (currentQuestion < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            questionText.text = "Post-Quiz Completed!";
            questionNumberText.text = "Well Done!";

            foreach (Button button in answerButtons)
            {
                button.gameObject.SetActive(false);
            }
        }
    }
}
