
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CPUTabManager : MonoBehaviour
{
    [Header("Tab Buttons")]
    public Button[] tabButtons;
    public UIGradient[] tabGradients;

    [Header("Content Panels")]
    public GameObject overviewContentPanel;
    public GameObject functionsContentPanel;
    public GameObject partsContentPanel;
    public GameObject applicationsContentPanel;

    [Header("Selected Tab Colors")]
    public Color activeTopColor =
        new Color32(73, 230, 247, 255);

    public Color activeBottomColor =
        new Color32(8, 121, 178, 255);

    [Header("Normal and Hover Colors")]
    public Color normalColor =
        new Color32(16, 44, 73, 255);

    public Color hoverColor =
        new Color32(30, 110, 150, 255);

    private int activeTab = 0;

    void Start()
    {
        for (int i = 0; i < tabButtons.Length; i++)
        {
            int index = i;

            if (tabButtons[i] == null)
                continue;

            tabButtons[i].transition =
                Selectable.Transition.None;

            tabButtons[i].onClick.AddListener(
                () => SelectTab(index)
            );

            EventTrigger trigger =
                tabButtons[i].GetComponent<EventTrigger>();

            if (trigger == null)
            {
                trigger = tabButtons[i].gameObject
                    .AddComponent<EventTrigger>();
            }

            AddEvent(
                trigger,
                EventTriggerType.PointerEnter,
                () => OnHover(index)
            );

            AddEvent(
                trigger,
                EventTriggerType.PointerExit,
                () => OnExit(index)
            );
        }

        SelectTab(0);
    }

    void AddEvent(
        EventTrigger trigger,
        EventTriggerType eventType,
        UnityEngine.Events.UnityAction action)
    {
        EventTrigger.Entry entry =
            new EventTrigger.Entry();

        entry.eventID = eventType;

        entry.callback.AddListener(
            (data) => action()
        );

        trigger.triggers.Add(entry);
    }

    public void SelectTab(int index)
    {
        if (index < 0 || index >= tabButtons.Length)
            return;

        activeTab = index;

        // Update tab colors
        for (int i = 0; i < tabButtons.Length; i++)
        {
            UpdateTab(i, i == activeTab);
        }

        // Show only the selected content panel
        if (overviewContentPanel != null)
            overviewContentPanel.SetActive(index == 0);

        if (functionsContentPanel != null)
            functionsContentPanel.SetActive(index == 1);

        if (partsContentPanel != null)
            partsContentPanel.SetActive(index == 2);

        if (applicationsContentPanel != null)
            applicationsContentPanel.SetActive(index == 3);
    }

    void UpdateTab(int index, bool selected)
    {
        if (tabButtons[index] == null)
            return;

        Image image =
            tabButtons[index].GetComponent<Image>();

        if (image == null)
            return;

        UIGradient gradient = null;

        if (tabGradients != null &&
            index < tabGradients.Length)
        {
            gradient = tabGradients[index];
        }

        if (selected)
        {
            image.color = Color.white;

            if (gradient != null)
            {
                gradient.enabled = true;

                gradient.SetGradient(
                    activeTopColor,
                    activeBottomColor
                );
            }
        }
        else
        {
            if (gradient != null)
                gradient.enabled = false;

            image.color = normalColor;
        }

        image.SetVerticesDirty();
    }

    void OnHover(int index)
    {
        if (index == activeTab)
            return;

        if (tabButtons[index] == null)
            return;

        Image image =
            tabButtons[index].GetComponent<Image>();

        if (image != null)
        {
            image.color = hoverColor;
            image.SetVerticesDirty();
        }
    }

    void OnExit(int index)
    {
        if (index == activeTab)
            return;

        if (tabButtons[index] == null)
            return;

        Image image =
            tabButtons[index].GetComponent<Image>();

        if (image != null)
        {
            image.color = normalColor;
            image.SetVerticesDirty();
        }
    }
}
