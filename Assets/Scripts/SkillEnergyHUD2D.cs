using UnityEngine;
using UnityEngine.UI;

public class SkillEnergyHUD2D : MonoBehaviour
{
    public PlayerSkills2D skills;
    Slider energySlider;
    Text energyText;

    void Start()
    {
        if (!skills) skills = FindObjectOfType<PlayerSkills2D>();
        Canvas canvas = FindObjectOfType<Canvas>();
        if (!canvas)
        {
            GameObject canvasObject = new GameObject("Skill HUD Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        energySlider = CreateSlider(canvas.transform);
        energyText = CreateText(canvas.transform);
    }

    void Update()
    {
        if (!skills) return;
        energySlider.value = skills.EnergyNormalized;
        energyText.text = "ENERGY " + Mathf.RoundToInt(skills.Energy) + " / " + Mathf.RoundToInt(skills.energyMax);
    }

    Slider CreateSlider(Transform parent)
    {
        GameObject root = new GameObject("Skill Energy Bar", typeof(RectTransform), typeof(Image), typeof(Slider));
        root.transform.SetParent(parent, false);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.08f);
        rect.sizeDelta = new Vector2(380, 28);
        Image bg = root.GetComponent<Image>();
        bg.color = new Color(0.05f, 0.05f, 0.08f, 0.85f);

        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(root.transform, false);
        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(3, 3);
        fillRect.offsetMax = new Vector2(-3, -3);
        fill.GetComponent<Image>().color = new Color(0.1f, 0.65f, 1f, 1f);

        Slider slider = root.GetComponent<Slider>();
        slider.minValue = 0;
        slider.maxValue = 1;
        slider.value = 1;
        slider.fillRect = fillRect;
        slider.targetGraphic = bg;
        slider.interactable = false;
        return slider;
    }

    Text CreateText(Transform parent)
    {
        GameObject obj = new GameObject("Energy Label", typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.125f);
        rect.sizeDelta = new Vector2(400, 35);
        Text text = obj.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 22;
        text.fontStyle = FontStyle.Bold;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        return text;
    }
}
