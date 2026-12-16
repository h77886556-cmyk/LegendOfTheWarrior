using UnityEngine;
using UnityEngine.UI;

public class GameHUDSetup2D : MonoBehaviour
{
    public Health playerHealth;
    public Vector2 referenceResolution = new Vector2(1920, 1080);

    Text questText;
    Text goldText;
    Slider healthSlider;
    QuestManager2D questManager;

    void Start()
    {
        if (!playerHealth) playerHealth = FindObjectOfType<PlayerController2D>()?.GetComponent<Health>();
        questManager = QuestManager2D.Instance;
        BuildHUD();
        if (playerHealth != null) playerHealth.Changed += UpdateHealth;
        if (questManager != null)
        {
            questManager.QuestUpdated += UpdateQuest;
            questManager.QuestCompleted += UpdateQuest;
            RefreshQuest();
        }
        GoldWallet2D.GoldChanged += UpdateGold;
        UpdateGold(GoldWallet2D.Instance != null ? GoldWallet2D.Instance.Balance : 0);
        if (playerHealth != null) UpdateHealth(playerHealth.CurrentHealth, playerHealth.maxHealth);
    }

    void OnDestroy()
    {
        if (playerHealth != null) playerHealth.Changed -= UpdateHealth;
        if (questManager != null)
        {
            questManager.QuestUpdated -= UpdateQuest;
            questManager.QuestCompleted -= UpdateQuest;
        }
        GoldWallet2D.GoldChanged -= UpdateGold;
    }

    void BuildHUD()
    {
        GameObject canvasObject = new GameObject("Game HUD Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = referenceResolution;
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        healthSlider = CreateSlider(canvas.transform, "Player Health", new Vector2(0.18f, 0.93f), new Vector2(430, 34));
        questText = CreateText(canvas.transform, "Quest Status", new Vector2(0.19f, 0.84f), new Vector2(600, 90), 27, TextAnchor.UpperLeft);
        goldText = CreateText(canvas.transform, "Gold Counter", new Vector2(0.88f, 0.93f), new Vector2(300, 55), 30, TextAnchor.MiddleRight);
    }

    Slider CreateSlider(Transform parent, string name, Vector2 anchor, Vector2 size)
    {
        GameObject root = new GameObject(name, typeof(RectTransform), typeof(Slider), typeof(Image));
        root.transform.SetParent(parent, false);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
        Image bg = root.GetComponent<Image>();
        bg.color = new Color(0.12f, 0.12f, 0.16f, 0.85f);

        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(root.transform, false);
        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(4, 4);
        fillRect.offsetMax = new Vector2(-4, -4);
        fill.GetComponent<Image>().color = new Color(0.15f, 0.8f, 0.3f, 1);

        Slider slider = root.GetComponent<Slider>();
        slider.minValue = 0;
        slider.maxValue = 1;
        slider.value = 1;
        slider.fillRect = fillRect;
        slider.targetGraphic = bg;
        slider.interactable = false;
        return slider;
    }

    Text CreateText(Transform parent, string name, Vector2 anchor, Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
        Text text = obj.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.alignment = alignment;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    void UpdateHealth(int current, int max)
    {
        if (healthSlider != null) healthSlider.value = max > 0 ? (float)current / max : 0;
    }

    void UpdateGold(int amount)
    {
        if (goldText != null) goldText.text = "GOLD: " + amount;
    }

    void UpdateQuest(QuestData2D quest) { RefreshQuest(); }

    void RefreshQuest()
    {
        if (questText == null) return;
        if (questManager == null) { questText.text = "QUEST: No active quest"; return; }
        QuestData2D active = questManager.quests.Find(q => q != null && q.started && !q.completed);
        if (active != null)
            questText.text = active.title + "\n" + active.currentAmount + " / " + active.requiredAmount;
        else
        {
            QuestData2D done = questManager.quests.FindLast(q => q != null && q.completed);
            questText.text = done != null ? "COMPLETED: " + done.title : "QUEST: Find your mission";
        }
    }
}
