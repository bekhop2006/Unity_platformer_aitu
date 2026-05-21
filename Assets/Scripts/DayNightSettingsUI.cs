using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds day/night buttons inside the pause settings panel.
/// </summary>
public class DayNightSettingsUI : MonoBehaviour
{
    static readonly Color ButtonOrange = new Color(0.557f, 0.263f, 0.141f, 1f);
    static readonly Color ButtonOrangeHighlight = new Color(0.7f, 0.38f, 0.2f, 1f);
    static readonly Color LabelOrange = new Color(0.522f, 0.263f, 0.141f, 1f);

    public DayNightController dayNightController;

    Button dayButton;
    Button nightButton;
    Sprite sharedButtonSprite;

    void Start()
    {
        if (dayNightController == null)
            dayNightController = FindObjectOfType<DayNightController>();

        BuildUi();
        RefreshButtonStates();
    }

    /// <summary>
    /// Creates label and day/night buttons under the settings panel.
    /// </summary>
    void BuildUi()
    {
        var labelGo = CreateUiObject("DayNightLabel", transform);
        var labelRect = labelGo.GetComponent<RectTransform>();
        labelRect.anchorMin = new Vector2(0.5f, 0.5f);
        labelRect.anchorMax = new Vector2(0.5f, 0.5f);
        labelRect.sizeDelta = new Vector2(320f, 40f);
        labelRect.anchoredPosition = new Vector2(0f, 35f);

        var labelTmp = labelGo.AddComponent<TextMeshProUGUI>();
        labelTmp.text = "Day / Night";
        labelTmp.fontSize = 28;
        labelTmp.alignment = TextAlignmentOptions.Center;
        labelTmp.color = LabelOrange;
        if (TMP_Settings.defaultFontAsset != null)
            labelTmp.font = TMP_Settings.defaultFontAsset;

        dayButton = CreateModeButton("DayButton", "Day", new Vector2(-70f, -10f), SetDay);
        nightButton = CreateModeButton("NightButton", "Night", new Vector2(70f, -10f), SetNight);
    }

    /// <summary>
    /// Reuses the sprite from an existing menu button so we do not rely on legacy builtin paths.
    /// </summary>
    Sprite GetSharedButtonSprite()
    {
        if (sharedButtonSprite != null)
            return sharedButtonSprite;

        var existingButton = GetComponentInParent<Canvas>()?.GetComponentInChildren<Button>(true);
        if (existingButton != null)
        {
            var existingImage = existingButton.GetComponent<Image>();
            if (existingImage != null)
                sharedButtonSprite = existingImage.sprite;
        }

        return sharedButtonSprite;
    }

    /// <summary>
    /// Creates an empty UI object with RectTransform on the given parent.
    /// </summary>
    static GameObject CreateUiObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        go.layer = parent.gameObject.layer;
        return go;
    }

    /// <summary>
    /// Creates a styled button wired to the given click handler.
    /// </summary>
    Button CreateModeButton(string name, string label, Vector2 position, UnityEngine.Events.UnityAction onClick)
    {
        var root = CreateUiObject(name, transform);
        var rect = root.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(120f, 50f);
        rect.anchoredPosition = position;

        var image = root.AddComponent<Image>();
        image.color = ButtonOrange;
        image.sprite = GetSharedButtonSprite();
        image.type = image.sprite != null ? Image.Type.Sliced : Image.Type.Simple;

        var button = root.AddComponent<Button>();
        var colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = ButtonOrangeHighlight;
        colors.pressedColor = new Color(0.45f, 0.2f, 0.1f, 1f);
        colors.selectedColor = ButtonOrangeHighlight;
        button.colors = colors;
        button.targetGraphic = image;
        button.onClick.AddListener(onClick);

        var textGo = CreateUiObject("Text", root.transform);
        var textRect = textGo.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        var tmp = textGo.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 24;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        if (TMP_Settings.defaultFontAsset != null)
            tmp.font = TMP_Settings.defaultFontAsset;

        return button;
    }

    /// <summary>
    /// Switches to day mode and updates button highlights.
    /// </summary>
    void SetDay()
    {
        if (dayNightController != null)
            dayNightController.SetDay();
        RefreshButtonStates();
    }

    /// <summary>
    /// Switches to night mode and updates button highlights.
    /// </summary>
    void SetNight()
    {
        if (dayNightController != null)
            dayNightController.SetNight();
        RefreshButtonStates();
    }

    /// <summary>
    /// Highlights the button for the active time-of-day mode.
    /// </summary>
    void RefreshButtonStates()
    {
        bool night = dayNightController != null && dayNightController.IsNight;
        SetButtonSelected(dayButton, !night);
        SetButtonSelected(nightButton, night);
    }

    /// <summary>
    /// Applies selected/normal colors to a settings button image.
    /// </summary>
    static void SetButtonSelected(Button button, bool selected)
    {
        if (button == null)
            return;

        var image = button.GetComponent<Image>();
        if (image == null)
            return;

        image.color = selected ? ButtonOrangeHighlight : ButtonOrange;
    }
}
