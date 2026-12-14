using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MyProgressManager : MonoBehaviour
{
    [Header("Assign Your Home Canvas & Button")]
    public Canvas homeCanvas;
    public Button myProgressButton;

    private GameObject progressPanel;
    private TextMeshProUGUI preScoreText;
    private TextMeshProUGUI postScoreText;
    private TextMeshProUGUI improvementText;
    private TextMeshProUGUI overallPercentText;
    private Slider overallProgressBar;

    void Start()
    {
        if (homeCanvas == null)
            homeCanvas = FindFirstObjectByType<Canvas>();

        CreateProgressUI();
        progressPanel.SetActive(false);

        if (myProgressButton != null)
        {
            myProgressButton.onClick.AddListener(OpenProgressScreen);
        }
    }

    public void OpenProgressScreen()
    {
        UpdateProgressData();
        progressPanel.SetActive(true);
    }

    public void BackToHome()
    {
        progressPanel.SetActive(false);
    }

    private void UpdateProgressData()
    {
        int preScore = PlayerPrefs.GetInt("PreQuizScore", -1);
        int preTotal = PlayerPrefs.GetInt("PreQuizTotal", 10);

        int postScore = PlayerPrefs.GetInt("PostQuizScore", -1);
        int postTotal = PlayerPrefs.GetInt("PostQuizTotal", 10);

        // Pre-Quiz Text
        if (preScore < 0)
            preScoreText.text = "Not Attempted Yet";
        else
            preScoreText.text = $"{preScore} / {preTotal}  ({Mathf.RoundToInt((float)preScore / preTotal * 100)}%)";

        // Post-Quiz Text
        if (postScore < 0)
            postScoreText.text = "Not Attempted Yet";
        else
            postScoreText.text = $"{postScore} / {postTotal}  ({Mathf.RoundToInt((float)postScore / postTotal * 100)}%)";

        // Calculate Progress & Improvement
        if (preScore >= 0 && postScore >= 0)
        {
            float prePct = (float)preScore / preTotal * 100f;
            float postPct = (float)postScore / postTotal * 100f;
            float diff = postPct - prePct;

            if (diff > 0)
                improvementText.text = $"Knowledge Gain: +{Mathf.RoundToInt(diff)}% Improvement!";
            else if (diff == 0)
                improvementText.text = "Knowledge Gain: 0% (Try Post-Quiz again to improve!)";
            else
                improvementText.text = $"Score Change: {Mathf.RoundToInt(diff)}% (Review lessons & retry)";

            overallProgressBar.value = postPct / 100f;
            overallPercentText.text = $"Overall Mastery: {Mathf.RoundToInt(postPct)}%";
        }
        else if (preScore >= 0)
        {
            float prePct = (float)preScore / preTotal * 100f;
            improvementText.text = "Complete Lessons & Post-Quiz to see improvement!";
            overallProgressBar.value = (prePct / 100f) * 0.5f;
            overallPercentText.text = $"Course Progress: {Mathf.RoundToInt(overallProgressBar.value * 100)}%";
        }
        else
        {
            improvementText.text = "Start with 'Take Quiz' (Pre-Quiz) on Home Screen!";
            overallProgressBar.value = 0f;
            overallPercentText.text = "Course Progress: 0%";
        }
    }

    private void CreateProgressUI()
    {
        // 1. Full Screen Dark Background Panel
        progressPanel = new GameObject("MyProgressPanel");
        progressPanel.transform.SetParent(homeCanvas.transform, false);
        RectTransform panelRect = progressPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image bgImg = progressPanel.AddComponent<Image>();
        bgImg.color = new Color32(10, 25, 47, 255);

        // 2. Larger Title
        CreateText(progressPanel.transform, "Title", "MY LEARNING PROGRESS", 25, FontStyles.Bold,
            new Color32(73, 211, 247, 255), new Vector2(0, 275), new Vector2(360, 50));

        // 3. Larger Pre-Quiz Card
        GameObject preCard = CreateCard(progressPanel.transform, "PreQuizCard", new Vector2(0, 170), new Vector2(355, 105));
        CreateText(preCard.transform, "Label", "PRE-QUIZ SCORE (Before Learning)", 14, FontStyles.Bold,
            new Color32(160, 195, 225, 255), new Vector2(0, 24), new Vector2(335, 30));
        preScoreText = CreateText(preCard.transform, "Score", "Not Attempted Yet", 22, FontStyles.Bold,
            Color.white, new Vector2(0, -16), new Vector2(335, 42));

        // 4. Larger Post-Quiz Card
        GameObject postCard = CreateCard(progressPanel.transform, "PostQuizCard", new Vector2(0, 50), new Vector2(355, 105));
        CreateText(postCard.transform, "Label", "POST-QUIZ SCORE (After Learning)", 14, FontStyles.Bold,
            new Color32(160, 195, 225, 255), new Vector2(0, 24), new Vector2(335, 30));
        postScoreText = CreateText(postCard.transform, "Score", "Not Attempted Yet", 22, FontStyles.Bold,
            Color.white, new Vector2(0, -16), new Vector2(335, 42));

        // 5. Larger Overall Progress & Comparison Card
        GameObject summaryCard = CreateCard(progressPanel.transform, "SummaryCard", new Vector2(0, -95), new Vector2(355, 155));
        overallPercentText = CreateText(summaryCard.transform, "OverallText", "Course Progress: 0%", 19, FontStyles.Bold,
            new Color32(73, 211, 247, 255), new Vector2(0, 48), new Vector2(335, 35));

        overallProgressBar = CreateProgressBar(summaryCard.transform, new Vector2(0, 6), new Vector2(310, 24));

        improvementText = CreateText(summaryCard.transform, "DiffText", "Complete quizzes to track growth!", 15, FontStyles.Normal,
            new Color32(255, 215, 100, 255), new Vector2(0, -42), new Vector2(335, 48));

        // 6. Larger Back to Home Button
        GameObject backBtnObj = new GameObject("BackToHomeButton");
        backBtnObj.transform.SetParent(progressPanel.transform, false);
        RectTransform btnRect = backBtnObj.AddComponent<RectTransform>();
        btnRect.anchoredPosition = new Vector2(0, -245);
        btnRect.sizeDelta = new Vector2(280, 56);

        Image btnImg = backBtnObj.AddComponent<Image>();
        btnImg.color = new Color32(14, 135, 195, 255);

        Button backBtn = backBtnObj.AddComponent<Button>();
        backBtn.onClick.AddListener(BackToHome);

        CreateText(backBtnObj.transform, "BtnText", "BACK TO HOME", 18, FontStyles.Bold,
            Color.white, Vector2.zero, new Vector2(260, 48));
    }

    private GameObject CreateCard(Transform parent, string name, Vector2 pos, Vector2 size)
    {
        GameObject card = new GameObject(name);
        card.transform.SetParent(parent, false);
        RectTransform rect = card.AddComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        Image img = card.AddComponent<Image>();
        img.color = new Color32(18, 44, 78, 255);
        return card;
    }

    private TextMeshProUGUI CreateText(Transform parent, string name, string content, float fontSize,
        FontStyles style, Color color, Vector2 pos, Vector2 size)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);
        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        return tmp;
    }

    private Slider CreateProgressBar(Transform parent, Vector2 pos, Vector2 size)
    {
        GameObject sliderObj = new GameObject("ProgressBar");
        sliderObj.transform.SetParent(parent, false);
        RectTransform sliderRect = sliderObj.AddComponent<RectTransform>();
        sliderRect.anchoredPosition = pos;
        sliderRect.sizeDelta = size;

        Image bg = sliderObj.AddComponent<Image>();
        bg.color = new Color32(10, 22, 40, 255);

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderObj.transform, false);
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = Vector2.zero;
        fillAreaRect.anchorMax = Vector2.one;
        fillAreaRect.offsetMin = Vector2.zero;
        fillAreaRect.offsetMax = Vector2.zero;

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        RectTransform fillRect = fill.AddComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        Image fillImg = fill.AddComponent<Image>();
        fillImg.color = new Color32(73, 211, 247, 255);

        Slider slider = sliderObj.AddComponent<Slider>();
        slider.interactable = false;
        slider.fillRect = fillRect;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        return slider;
    }
}
