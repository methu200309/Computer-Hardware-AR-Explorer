
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class PreQuizManager : MonoBehaviour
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
    public string learningSceneName = "LearningScene";
    public string homeSceneName = "HomeScene";

    private string[] questions =
    {
        "Why is cache memory used in a CPU?",
        "What is the main advantage of a multi-core CPU?",
        "Why is RAM called volatile memory?",
        "What is the role of a memory controller?",
        "What is an important function of a motherboard chipset?",
        "Why are GPUs effective at graphics processing?",
        "What may happen when a GPU runs out of available VRAM?",
        "Why can an SSD access data faster than a traditional HDD?",
        "What does an 80 PLUS rating indicate about a PSU?",
        "What can happen if a PSU cannot provide enough power?"
    };

    private string[,] answers =
    {
        {
            "To store files permanently",
            "To reduce access time for frequently used data",
            "To increase monitor resolution",
            "To replace the operating system"
        },
        {
            "It increases hard drive capacity",
            "It removes the need for RAM",
            "It allows multiple tasks to run concurrently",
            "It increases monitor brightness"
        },
        {
            "It permanently stores user files",
            "Its stored data is lost when power is removed",
            "It does not need electricity",
            "It only stores graphics"
        },
        {
            "To display images on the monitor",
            "To cool the motherboard",
            "To manage data transfers between CPU and RAM",
            "To provide internet connectivity"
        },
        {
            "To store the operating system permanently",
            "To manage communication and connectivity",
            "To generate electricity",
            "To replace the CPU"
        },
        {
            "They contain mechanical storage disks",
            "They only execute one instruction at a time",
            "They have no need for memory",
            "They perform many graphics calculations in parallel"
        },
        {
            "Graphics performance may decrease",
            "The CPU automatically shuts down",
            "The monitor gains more resolution",
            "The SSD loses all stored files"
        },
        {
            "It uses magnetic spinning disks",
            "It requires more cooling fans",
            "It accesses data without mechanical moving parts",
            "It stores data only while powered on"
        },
        {
            "The maximum amount of RAM supported",
            "The tested power conversion efficiency",
            "The number of CPU cores",
            "The graphics card performance"
        },
        {
            "The computer always runs faster",
            "Storage capacity increases",
            "The monitor becomes brighter",
            "The system may become unstable or shut down"
        }
    };

    private int[] correctAnswers =
    {
        1, 2, 1, 2, 1, 3, 0, 2, 1, 3
    };

    private string[] explanations =
    {
        "Cache stores frequently used data close to the CPU, reducing access time.",
        "Multiple CPU cores allow tasks to run concurrently, improving multitasking.",
        "RAM is volatile because its stored data is lost when power is removed.",
        "A memory controller manages data transfers between the CPU and RAM.",
        "The chipset manages communication and connectivity between supported components.",
        "GPUs use parallel processing to perform many graphics calculations efficiently.",
        "Insufficient VRAM can reduce performance because graphics data may need slower memory.",
        "SSDs use flash memory and have no mechanical moving parts for data access.",
        "80 PLUS indicates a PSU meets tested power conversion efficiency requirements.",
        "An underpowered PSU can cause system instability, crashes, or unexpected shutdowns."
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
        PlayerPrefs.SetInt("PreQuizScore", score);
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
                    "Great job! You have a good understanding " +
                    "of computer hardware. Keep learning!";
            }
            else if (score >= 5)
            {
                resultPerformanceText.text = "Good Job!";

                resultMessageText.text =
                    "Nice effort! Review the lessons to " +
                    "improve your computer hardware knowledge.";
            }
            else
            {
                resultPerformanceText.text = "Keep Learning!";

                resultMessageText.text =
                    "Every attempt helps you improve. " +
                    "Study the lessons and try again!";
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
