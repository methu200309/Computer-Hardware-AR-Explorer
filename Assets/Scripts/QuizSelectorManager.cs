using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class QuizSelectorManager : MonoBehaviour
{
    [Header("Assign Your Home Canvas & Quiz Buttons")]
    public Canvas homeCanvas;
    public Button takeQuizButton;
    public Button menuQuizButton;

    [Header("Scene Names")]
    public string preQuizSceneName = "PreQuizScene";
    public string postQuizSceneName = "PostQuizScene";

    private GameObject quizPopupPanel;

    void Start()
    {
        if (homeCanvas == null)
            homeCanvas = FindFirstObjectByType<Canvas>();

        CreateQuizPopup();
        quizPopupPanel.SetActive(false);

        if (takeQuizButton != null)
        {
            takeQuizButton.onClick.RemoveAllListeners();
            takeQuizButton.onClick.AddListener(OpenQuizSelector);
        }

        if (menuQuizButton != null)
        {
            menuQuizButton.onClick.RemoveAllListeners();
            menuQuizButton.onClick.AddListener(OpenQuizSelector);
        }
    }

    public void OpenQuizSelector()
    {
        quizPopupPanel.SetActive(true);
    }

    public void CloseQuizSelector()
    {
        quizPopupPanel.SetActive(false);
    }

    private void CreateQuizPopup()
    {
        // Full screen semi-transparent overlay
        quizPopupPanel = new GameObject("QuizSelectorPopup");
        quizPopupPanel.transform.SetParent(homeCanvas.transform, false);
        RectTransform overlayRect = quizPopupPanel.AddComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;

        Image overlayImg = quizPopupPanel.AddComponent<Image>();
        overlayImg.color = new Color32(5, 15, 30, 235);

        // Larger Center Card
        GameObject card = new GameObject("PopupCard");
        card.transform.SetParent(quizPopupPanel.transform, false);
        RectTransform cardRect = card.AddComponent<RectTransform>();
        cardRect.anchoredPosition = Vector2.zero;
        cardRect.sizeDelta = new Vector2(355, 370);

        Image cardImg = card.AddComponent<Image>();
        cardImg.color = new Color32(15, 38, 68, 255);

        // Larger Title
        CreateText(card.transform, "Title", "SELECT QUIZ TYPE", 23, FontStyles.Bold,
            new Color32(73, 211, 247, 255), new Vector2(0, 132), new Vector2(320, 45));

        // Larger Pre-Quiz Button
        CreateButton(card.transform, "PreQuizBtn", "PRE-QUIZ\n<size=13>(Test Knowledge Before Learning)</size>",
            new Color32(14, 135, 195, 255), new Vector2(0, 45), new Vector2(315, 82),
            () => SceneManager.LoadScene(preQuizSceneName));

        // Larger Post-Quiz Button
        CreateButton(card.transform, "PostQuizBtn", "POST-QUIZ\n<size=13>(Test Knowledge After Lessons)</size>",
            new Color32(23, 130, 95, 255), new Vector2(0, -52), new Vector2(315, 82),
            () => SceneManager.LoadScene(postQuizSceneName));

        // Larger Cancel / Close Button
        CreateButton(card.transform, "CancelBtn", "CANCEL",
            new Color32(70, 85, 105, 255), new Vector2(0, -135), new Vector2(180, 46),
            CloseQuizSelector);
    }

    private void CreateButton(Transform parent, string name, string label, Color32 bgColor,
        Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction action)
    {
        GameObject btnObj = new GameObject(name);
        btnObj.transform.SetParent(parent, false);
        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        Image img = btnObj.AddComponent<Image>();
        img.color = bgColor;

        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(action);

        CreateText(btnObj.transform, "Text", label, 18, FontStyles.Bold, Color.white, Vector2.zero, size);
    }

    private void CreateText(Transform parent, string name, string content, float size,
        FontStyles style, Color color, Vector2 pos, Vector2 boxSize)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchoredPosition = pos;
        rect.sizeDelta = boxSize;

        TextMeshProUGUI tmp = obj.AddComponent<TextMeshProUGUI>();
        tmp.text = content;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
    }
}
