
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
    public Button previousButton;

    [Header("Feedback UI")]
    public GameObject feedbackPanel;
    public TMP_Text feedbackText;
    public TMP_Text explanationText;

    [Header("Progress Bar")]
    public RectTransform progressFill;
    public float progressFullWidth = 320f;

    [Header("Answer Colors")]
    public Color normalColor = new Color32(28, 100, 170, 255);
    public Color hoverColor = new Color32(45, 140, 185, 255);
    public Color selectedColor = new Color32(0, 210, 235, 255);
    public Color correctColor = new Color32(23, 106, 81, 255);
    public Color incorrectColor = new Color32(148, 59, 74, 255);

    [Header("Quiz Screen Objects")]
    public GameObject[] quizOnlyObjects;

    [Header("Results Screen")]
    public GameObject quizResultsPanel;
    public TMP_Text resultScoreText;
    public TMP_Text resultPerformanceText;
    public TMP_Text resultMessageText;

    [Header("Navigation Buttons")]
    public Button backButton;
    public Button retryButton;
    public Button homeButton;

    [Header("Scene Names")]
    public string learningSceneName = "ComponentsMenuScene";
    public string homeSceneName = "HomeScene";

    // POST-QUIZ QUESTIONS
    private string[] questions =
    {
        "Which CPU feature improves performance by storing frequently accessed data close to the processor?",

        "How does a multi-core CPU improve computer performance?",

        "What happens to the contents of RAM when the computer loses power?",

        "What is the main purpose of the memory controller in a computer?",

        "Which motherboard component helps manage communication between connected hardware?",

        "Why is a GPU more suitable than a CPU for many graphics rendering tasks?",

        "What is a possible effect of insufficient GPU VRAM during gaming?",

        "Which technology allows SSDs to access data without mechanical movement?",

        "What does a higher 80 PLUS efficiency certification generally indicate about a PSU?",

        "What is a likely consequence of using a PSU that cannot supply sufficient power?"
    };

    // ANSWER OPTIONS
    private string[,] answers =
    {
        {
            "Virtual Memory",
            "Cache Memory",
            "External Storage",
            "Optical Memory"
        },
        {
            "By increasing monitor resolution",
            "By removing the need for memory",
            "By executing multiple tasks in parallel",
            "By increasing storage capacity"
        },
        {
            "Data is permanently stored",
            "Data is lost",
            "Data moves to the GPU",
            "Data is automatically saved to SSD"
        },
        {
            "To display graphics",
            "To manage network connections",
            "To control data communication with RAM",
            "To provide electrical power"
        },
        {
            "Power Supply",
            "Chipset",
            "Cooling Fan",
            "Storage Drive"
        },
        {
            "It uses mechanical disks",
            "It has unlimited memory",
            "It replaces the operating system",
            "It processes many calculations in parallel"
        },
        {
            "Reduced graphics performance",
            "Increased CPU clock speed",
            "Higher monitor resolution",
            "Increased SSD capacity"
        },
        {
            "Magnetic Disk Technology",
            "Optical Disc Technology",
            "Flash Memory Technology",
            "Mechanical Read Heads"
        },
        {
            "Higher storage capacity",
            "Better power conversion efficiency",
            "More processor cores",
            "Higher graphics performance"
        },
        {
            "The computer becomes faster",
            "The SSD stores more data",
            "The monitor becomes brighter",
            "System instability or unexpected shutdowns"
        }
    };

    // CORRECT ANSWER INDEXES
    // A = 0, B = 1, C = 2, D = 3
    private int[] correctAnswers =
    {
        1, 2, 1, 2, 1, 3, 0, 2, 1, 3
    };

    // ANSWER EXPLANATIONS
    private string[] explanations =
    {
        "Cache memory stores frequently accessed data close to the CPU, reducing access time.",

        "Multiple CPU cores can execute tasks concurrently, improving multitasking and parallel processing.",

        "RAM is volatile memory, meaning stored data is lost when electrical power is removed.",

        "The memory controller manages data communication between the CPU and RAM.",

        "The motherboard chipset helps manage communication and connectivity between supported hardware components.",

        "GPUs contain many processing units designed to perform graphics calculations in parallel.",

        "Insufficient VRAM can reduce graphics performance because some data may need to use slower system memory.",

        "SSDs use flash memory, allowing data access without mechanical moving parts.",

        "A higher 80 PLUS efficiency tier generally indicates better tested power conversion efficiency.",

        "An insufficient PSU may cause system instability, crashes, or unexpected shutdowns."
    };

    private int currentQuestion = 0;
    private int score = 0;

    private int[] selectedAnswers;
    private bool[] submittedAnswers;

    void Start()
    {
        submitButton.onClick.AddListener(SubmitAnswer);
        nextButton.onClick.AddListener(NextQuestion);
        previousButton.onClick.AddListener(PreviousQuestion);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;

            answerButtons[i].onClick.AddListener(
                () => SelectAnswer(index)
            );
        }

        if (backButton != null)
        {
            backButton.onClick.AddListener(GoBack);
        }

        if (retryButton != null)
        {
            retryButton.onClick.AddListener(RetryQuiz);
        }

        if (homeButton != null)
        {
            homeButton.onClick.AddListener(GoHome);
        }

        RetryQuiz();
    }

    void ShowQuestion()
    {
        questionText.text = questions[currentQuestion];

        questionNumberText.text =
            "Question " + (currentQuestion + 1) +
            " of " + questions.Length;

        UpdateProgressBar();

        bool submitted = submittedAnswers[currentQuestion];

        for (int i = 0; i < answerButtons.Length; i++)
        {
            Button button = answerButtons[i];

            button.gameObject.SetActive(true);
            button.interactable = !submitted;

            button.GetComponentInChildren<TMP_Text>().text =
                ((char)('A' + i)) + ". " +
                answers[currentQuestion, i];

            button.transition = Selectable.Transition.ColorTint;

            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = hoverColor;
            colors.selectedColor = Color.white;
            colors.pressedColor = hoverColor;
            colors.disabledColor = Color.white;
            colors.colorMultiplier = 1f;

            button.colors = colors;
            button.image.color = normalColor;
        }

        RefreshAnswerColors();

        submitButton.gameObject.SetActive(!submitted);
        feedbackPanel.SetActive(submitted);

        nextButton.gameObject.SetActive(submitted);
        previousButton.gameObject.SetActive(submitted);

        previousButton.interactable = currentQuestion > 0;

        if (submitted)
        {
            ShowFeedback();
        }
    }

    void RefreshAnswerColors()
    {
        int selected = selectedAnswers[currentQuestion];
        bool submitted = submittedAnswers[currentQuestion];

        for (int i = 0; i < answerButtons.Length; i++)
        {
            Color color = normalColor;

            if (submitted)
            {
                if (i == correctAnswers[currentQuestion])
                {
                    color = correctColor;
                }
                else if (i == selected)
                {
                    color = incorrectColor;
                }
            }
            else if (i == selected)
            {
                color = selectedColor;
            }

            answerButtons[i].image.color = color;
        }
    }

    public void SelectAnswer(int index)
    {
        if (submittedAnswers[currentQuestion])
        {
            return;
        }

        selectedAnswers[currentQuestion] = index;
        RefreshAnswerColors();
    }

    public void SubmitAnswer()
    {
        if (submittedAnswers[currentQuestion])
        {
            return;
        }

        int selected = selectedAnswers[currentQuestion];

        if (selected == -1)
        {
            feedbackPanel.SetActive(true);
            feedbackText.text = "Please select an answer.";
            feedbackText.color = Color.white;
            explanationText.text = "";
            return;
        }

        submittedAnswers[currentQuestion] = true;

        if (selected == correctAnswers[currentQuestion])
        {
            score++;
        }

        ShowQuestion();
    }

    void ShowFeedback()
    {
        int selected = selectedAnswers[currentQuestion];
        int correct = correctAnswers[currentQuestion];

        feedbackText.richText = true;

        if (selected == correct)
        {
            feedbackText.text =
                "<color=#00BFA6>Correct Answer!</color>";

            feedbackText.color = Color.white;
        }
        else
        {
            char correctLetter = (char)('A' + correct);

            feedbackText.text =
                "<color=#F25F7A>Incorrect!</color>\n" +
                "<color=#00BFA6>Correct Answer: " +
                correctLetter + "</color>";

            feedbackText.color = Color.white;
        }

        explanationText.text = explanations[currentQuestion];

        explanationText.color =
            new Color32(215, 234, 245, 255);
    }

    public void NextQuestion()
    {
        if (!submittedAnswers[currentQuestion])
        {
            return;
        }

        if (currentQuestion < questions.Length - 1)
        {
            currentQuestion++;
            ShowQuestion();
        }
        else
        {
            ShowResults();
        }
    }

    public void PreviousQuestion()
    {
        if (currentQuestion > 0)
        {
            currentQuestion--;
            ShowQuestion();
        }
    }

    void UpdateProgressBar()
    {
        if (progressFill == null)
        {
            return;
        }

        float progress =
            (float)(currentQuestion + 1) / questions.Length;

        progressFill.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            progressFullWidth * progress
        );
    }

    void ShowResults()
    {
        // SAVE POST-QUIZ SCORE
        PlayerPrefs.SetInt("PostQuizScore", score);
        PlayerPrefs.Save();

        foreach (GameObject obj in quizOnlyObjects)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }

        submitButton.gameObject.SetActive(false);
        nextButton.gameObject.SetActive(false);
        previousButton.gameObject.SetActive(false);
        feedbackPanel.SetActive(false);

        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(false);
        }

        if (quizResultsPanel != null)
        {
            quizResultsPanel.SetActive(true);
        }

        if (resultScoreText != null)
        {
            resultScoreText.text =
                score + " / " + questions.Length;
        }

        if (resultPerformanceText != null &&
            resultMessageText != null)
        {
            if (score >= 8)
            {
                resultPerformanceText.text = "Excellent Work!";

                resultMessageText.text =
                    "Excellent! You have developed a strong " +
                    "understanding of computer hardware.";
            }
            else if (score >= 5)
            {
                resultPerformanceText.text = "Good Job!";

                resultMessageText.text =
                    "Good progress! Review the hardware lessons " +
                    "to strengthen your knowledge.";
            }
            else
            {
                resultPerformanceText.text = "Keep Learning!";

                resultMessageText.text =
                    "Keep practicing! Review the lessons " +
                    "and try the post-quiz again.";
            }
        }
    }

    public void RetryQuiz()
    {
        currentQuestion = 0;
        score = 0;

        selectedAnswers = new int[questions.Length];
        submittedAnswers = new bool[questions.Length];

        for (int i = 0; i < selectedAnswers.Length; i++)
        {
            selectedAnswers[i] = -1;
        }

        if (quizResultsPanel != null)
        {
            quizResultsPanel.SetActive(false);
        }

        foreach (GameObject obj in quizOnlyObjects)
        {
            if (obj != null)
            {
                obj.SetActive(true);
            }
        }

        ShowQuestion();
    }

    public void GoHome()
    {
        SceneManager.LoadScene(homeSceneName);
    }

    public void GoBack()
    {
        SceneManager.LoadScene(learningSceneName);
    }
}
