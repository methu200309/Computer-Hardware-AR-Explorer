
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class PreQuizManager : MonoBehaviour
{
    [Header("Quiz UI")]
    public TMP_Text questionText;
    public TMP_Text questionNumberText;
    public Button[] answerButtons;
    public Button submitButton;
    public Button nextButton;
    public TMP_Text feedbackText;
    public Button backToLearningButton;

    [Header("Progress Bar")]
    public QuizProgressBar progressBar;

    [Header("Answer Colors")]
    public Color normalColor = new Color32(30, 83, 130, 255);
    public Color hoverColor = new Color32(39, 141, 194, 255);
    public Color selectedColor = new Color32(25, 216, 244, 255);
    public Color correctColor = new Color32(23, 106, 81, 255);
    public Color incorrectColor = new Color32(148, 59, 74, 255);

    private string[] questions =
    {
        "Why is cache memory used in a CPU?",
        "What is the main advantage of a multi-core processor?",
        "Why is RAM classified as volatile memory?",
        "What is the main function of the memory controller?",
        "What is the primary role of the motherboard chipset?",
        "Why is a dedicated GPU useful for 3D rendering?",
        "What can happen when GPU VRAM is insufficient for a graphics workload?",
        "Why are SSDs generally faster than traditional HDDs for random data access?",
        "What is the purpose of the 80 PLUS efficiency certification for a PSU?",
        "What is a likely consequence of using an underpowered PSU?"
    };

    private string[,] answers =
    {
        {
            "To store files permanently",
            "To reduce the time needed to access frequently used data",
            "To increase the monitor resolution",
            "To replace the operating system"
        },
        {
            "It increases hard disk capacity",
            "It eliminates the need for RAM",
            "It allows multiple processing tasks to run concurrently",
            "It automatically increases internet speed"
        },
        {
            "Its data is lost when power is removed",
            "It can only store graphics",
            "It permanently stores the operating system",
            "It cannot be modified"
        },
        {
            "To control screen brightness",
            "To manage data transfers between the processor and main memory",
            "To cool the motherboard",
            "To store BIOS passwords"
        },
        {
            "To render 3D images",
            "To store application files",
            "To manage communication and connectivity among supported hardware components",
            "To convert AC power into DC power"
        },
        {
            "It replaces all CPU instructions",
            "It permanently stores textures",
            "It prevents all overheating",
            "It performs many graphics computations in parallel"
        },
        {
            "The CPU stops functioning permanently",
            "Performance may decrease because data must be transferred from slower memory",
            "The monitor resolution always increases",
            "The motherboard automatically adds more VRAM"
        },
        {
            "They use more cooling fans",
            "They require a dedicated graphics card",
            "They have no mechanical read/write head movement",
            "They store all data in CPU registers"
        },
        {
            "To indicate its electrical conversion efficiency at specified loads",
            "To guarantee a particular gaming frame rate",
            "To measure SSD read speed",
            "To indicate the number of CPU cores"
        },
        {
            "RAM capacity automatically doubles",
            "The GPU becomes more efficient",
            "The SSD gains extra storage",
            "The computer may become unstable or shut down under heavy load"
        }
    };

    private int[] correctAnswers =
    {
        1, 2, 0, 1, 2,
        3, 1, 2, 0, 3
    };

    private int currentQuestion = 0;
    private int selectedAnswer = -1;
    private int score = 0;
    private bool answerSubmitted = false;

    void Start()
    {
        submitButton.onClick.AddListener(SubmitAnswer);
        nextButton.onClick.AddListener(NextQuestion);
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

        if (progressBar != null)
        {
            progressBar.UpdateProgress(currentQuestion + 1);
        }

        for (int i = 0; i < answerButtons.Length; i++)
        {
            int answerIndex = i;

            Button button = answerButtons[i];

            button.gameObject.SetActive(true);
            button.interactable = true;

            button.GetComponentInChildren<TMP_Text>().text =
                ((char)('A' + i)) + ". " +
                answers[currentQuestion, i];

            SetButtonColor(button, normalColor, hoverColor);

            button.onClick.RemoveAllListeners();

            button.onClick.AddListener(
                () => SelectAnswer(answerIndex)
            );
        }
    }

    public void SelectAnswer(int answerIndex)
    {
        if (answerSubmitted) return;

        selectedAnswer = answerIndex;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (i == selectedAnswer)
            {
                SetButtonColor(
                    answerButtons[i],
                    selectedColor,
                    selectedColor
                );
            }
            else
            {
                SetButtonColor(
                    answerButtons[i],
                    normalColor,
                    hoverColor
                );
            }
        }

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    public void SubmitAnswer()
    {
        if (answerSubmitted) return;

        if (selectedAnswer == -1)
        {
            feedbackText.color = Color.white;
            feedbackText.text = "Please select an answer!";
            return;
        }

        answerSubmitted = true;

        int correctIndex = correctAnswers[currentQuestion];

        if (selectedAnswer == correctIndex)
        {
            score++;
            feedbackText.text = "Correct Answer!";
            feedbackText.color = new Color32(65, 220, 150, 255);
        }
        else
        {
            string correctOption =
                ((char)('A' + correctIndex)).ToString();

            feedbackText.text =
                "Incorrect! Correct Answer: " + correctOption;

            feedbackText.color = new Color32(255, 130, 145, 255);
        }

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (i == correctIndex)
            {
                SetButtonColor(
                    answerButtons[i],
                    correctColor,
                    correctColor
                );
            }
            else if (i == selectedAnswer)
            {
                SetButtonColor(
                    answerButtons[i],
                    incorrectColor,
                    incorrectColor
                );
            }
            else
            {
                SetButtonColor(
                    answerButtons[i],
                    normalColor,
                    normalColor
                );
            }

            answerButtons[i].interactable = false;
        }

        submitButton.gameObject.SetActive(false);
        nextButton.gameObject.SetActive(true);
    }

    public void NextQuestion()
    {
        if (!answerSubmitted) return;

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
        PlayerPrefs.SetInt("PreQuizScore", score);
        PlayerPrefs.Save();

        questionNumberText.text = "PRE-QUIZ COMPLETED";

        questionText.text =
            "Your Final Score: " + score +
            " / " + questions.Length;

        feedbackText.text = "";

        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(false);
        }

        submitButton.gameObject.SetActive(false);
        nextButton.gameObject.SetActive(false);
        backToLearningButton.gameObject.SetActive(true);

        if (progressBar != null)
        {
            progressBar.UpdateProgress(questions.Length);
        }
    }

    void SetButtonColor(
        Button button,
        Color baseColor,
        Color highlightedColor
    )
    {
        ColorBlock colors = button.colors;

        colors.normalColor = baseColor;
        colors.highlightedColor = highlightedColor;
        colors.selectedColor = baseColor;
        colors.pressedColor = baseColor;
        colors.disabledColor = baseColor;
        colors.colorMultiplier = 1f;

        button.colors = colors;
    }

    public void BackToLearning()
    {
        SceneManager.LoadScene("LearningScene");
    }
}
