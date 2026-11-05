
using UnityEngine;
using UnityEngine.UI;

public class ToggleSwitchUI : MonoBehaviour
{
    public Toggle toggle;
    public RectTransform knob;
    public Image backgroundImage;

    public float onPosition = 22f;
    public float offPosition = -22f;

    public Color onColor = new Color32(0, 201, 242, 255);
    public Color offColor = new Color32(49, 81, 107, 255);

    private void Start()
    {
        toggle.onValueChanged.AddListener(UpdateSwitch);
        UpdateSwitch(toggle.isOn);
    }

    public void UpdateSwitch(bool isOn)
    {
        if (knob != null)
        {
            Vector2 position = knob.anchoredPosition;
            position.x = isOn ? onPosition : offPosition;
            knob.anchoredPosition = position;
        }

        if (backgroundImage != null)
        {
            backgroundImage.color = isOn ? onColor : offColor;
        }
    }

    private void OnDestroy()
    {
        if (toggle != null)
            toggle.onValueChanged.RemoveListener(UpdateSwitch);
    }
}
