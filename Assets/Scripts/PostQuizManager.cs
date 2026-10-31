
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PostQuizManager : MonoBehaviour
{
    [Header("Quiz UI")]
    public TMP_Text questionText;
    public TMP_Text questionNumberText;
    public Button[] answerButtons;
    public Button submitButton;
    public Button nextButton;
    public TMP_Text feedbackText;
    public Button backToLearningButton;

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
    private int selectedAnswer = -1;
    private int score = 0;
    private bool answerSubmitted = false;

    private Color normalColor = new Color32(28, 100, 170, 255);
    private Color selectedColor = new Color32(0, 170, 200, 255);

    void Start()
    {
        submitButton.onClick.AddListener(SubmitAnswer);
        nextButton.onClick.AddListener(NextQuestion);

        backToLearningButton.gameObject.SetActive(false);
        backToLearningButton.onClick.AddListener(BackToLearning);

        ShowQuestion();
    }

    void ShowQuestion()
    {
        selectedAnswer = -1;
        answerSubmitted = false;

        questionText.text = questions[currentQuestion];

        questionNumberText.text =
            "Question " + (currentQuestion + 1) +
            " of " + questions.Length;

        feedbackText.text = "";

        submitButton.gameObject.SetActive(true);
        nextButton.gameObject.SetActive(false);
        backToLearningButton.gameObject.SetActive(false);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int answerIndex = i;

            answerButtons[i].gameObject.SetActive(true);
            answerButtons[i].interactable = true;

            answerButtons[i].GetComponentInChildren<TMP_Text>().text =
                ((char)('A' + i)) + ". " +
                answers[currentQuestion, i];

            answerButtons[i].image.color = normalColor;

            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(
                () => SelectAnswer(answerIndex)
            );
        }
    }

    public void SelectAnswer(int answerIndex)
    {
        if (answerSubmitted)
            return;

        selectedAnswer = answerIndex;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].image.color =
                (i == selectedAnswer)
                ? selectedColor
                : normalColor;
        }
    }

    public void SubmitAnswer()
    {
        if (answerSubmitted)
            return;

        if (selectedAnswer == -1)
        {
            feedbackText.color = Color.white;
            feedbackText.text = "Please select an answer.";
            return;
        }

        answerSubmitted = true;

        if (selectedAnswer == correctAnswers[currentQuestion])
        {
            score++;
            feedbackText.text = "Correct Answer!";
            feedbackText.color = Color.green;
        }
        else
        {
            feedbackText.text = "Incorrect Answer!";
            feedbackText.color = Color.red;
        }

        foreach (Button button in answerButtons)
        {
            button.interactable = false;
        }

        submitButton.gameObject.SetActive(false);
        nextButton.gameObject.SetActive(true);
    }

    public void NextQuestion()
    {
        if (!answerSubmitted)
            return;

        currentQuestion++;

        if (currentQuestion < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            ShowResults();
        }
    }

    void ShowResults()
    {
        PlayerPrefs.SetInt("PostQuizScore", score);
        PlayerPrefs.Save();

        questionNumberText.text = "POST-QUIZ COMPLETED";

        questionText.text =
            "Your Final Score: " + score + " / " + questions.Length;

        feedbackText.text = "";

        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(false);
        }

        submitButton.gameObject.SetActive(false);
        nextButton.gameObject.SetActive(false);

        backToLearningButton.gameObject.SetActive(true);
    }

    public void BackToLearning()
    {
        SceneManager.LoadScene("LearningScene");
    }
}
