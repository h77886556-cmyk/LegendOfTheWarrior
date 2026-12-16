using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class WeaponShopUI2D : MonoBehaviour
{
    public WeaponShop2D shop;
    public bool openOnStart = false;

    GameObject panel;
    Text goldLabel;
    Text statusLabel;
    Text armorLabel;

    void Start()
    {
        if (!shop) shop = FindObjectOfType<WeaponShop2D>();
        if (!shop)
        {
            Debug.LogWarning("WeaponShopUI2D: Add WeaponShop2D to the scene first.");
            return;
        }

        EnsureEventSystem();
        Canvas canvas = FindObjectOfType<Canvas>();
        if (!canvas)
        {
            GameObject canvasObject = new GameObject("Shop Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        CreateShop(canvas.transform);
        panel.SetActive(openOnStart);
        GoldWallet2D.GoldChanged += UpdateGold;
        UpdateGold(GoldWallet2D.Instance != null ? GoldWallet2D.Instance.Balance : 0);
        Refresh();
    }

    void OnDestroy()
    {
        GoldWallet2D.GoldChanged -= UpdateGold;
    }

    void EnsureEventSystem()
    {
        if (FindObjectOfType<EventSystem>()) return;
        GameObject eventObject = new GameObject("EventSystem");
        eventObject.AddComponent<EventSystem>();
        eventObject.AddComponent<StandaloneInputModule>();
    }

    void CreateShop(Transform canvas)
    {
        CreateButton(canvas, "SHOP", new Vector2(0.91f, 0.12f), new Vector2(190, 76), ToggleShop);

        panel = new GameObject("Weapon Shop Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas, false);
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(650, 650);
        panelRect.anchoredPosition = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.035f, 0.055f, 0.09f, 0.96f);

        CreateText(panel.transform, "WEAPON SHOP", new Vector2(0.5f, 0.92f), new Vector2(560, 65), 38, TextAnchor.MiddleCenter);
        goldLabel = CreateText(panel.transform, "GOLD: 0", new Vector2(0.5f, 0.83f), new Vector2(560, 48), 28, TextAnchor.MiddleCenter);
        statusLabel = CreateText(panel.transform, "Choose your weapon", new Vector2(0.5f, 0.17f), new Vector2(560, 50), 22, TextAnchor.MiddleCenter);
        armorLabel = CreateText(panel.transform, "ARMOR", new Vector2(0.5f, 0.28f), new Vector2(560, 48), 24, TextAnchor.MiddleCenter);

        float y = 0.70f;
        foreach (ShopWeapon2D weapon in shop.weapons)
        {
            if (weapon == null) continue;
            string id = weapon.weaponId;
            CreateButton(panel.transform, weapon.displayName + "  |  " + weapon.price + " GOLD  |  DMG " + weapon.damage,
                new Vector2(0.5f, y), new Vector2(550, 72), () => BuyOrEquip(id));
            y -= 0.115f;
        }

        CreateButton(panel.transform, "UPGRADE ARMOR", new Vector2(0.5f, 0.34f), new Vector2(550, 70), BuyArmor);
        CreateButton(panel.transform, "CLOSE", new Vector2(0.5f, 0.08f), new Vector2(250, 60), ToggleShop);
    }

    void ToggleShop()
    {
        if (panel == null) return;
        panel.SetActive(!panel.activeSelf);
        Refresh();
    }

    void BuyOrEquip(string weaponId)
    {
        bool success = shop.IsWeaponOwned(weaponId) ? shop.EquipWeapon(weaponId) : shop.BuyWeapon(weaponId);
        statusLabel.text = success ? "Purchase / equipment successful!" : "Not enough gold or item unavailable.";
        Refresh();
    }

    void BuyArmor()
    {
        bool success = shop.BuyArmorUpgrade();
        statusLabel.text = success ? "Armor upgraded!" : "Not enough gold or armor is max level.";
        Refresh();
    }

    void Refresh()
    {
        if (!shop || panel == null) return;
        if (armorLabel) armorLabel.text = "ARMOR LEVEL: " + shop.ArmorLevel + " / " + shop.maxArmorLevel;
        if (statusLabel && string.IsNullOrEmpty(statusLabel.text)) statusLabel.text = "Choose your weapon";
    }

    void UpdateGold(int amount)
    {
        if (goldLabel) goldLabel.text = "GOLD: " + amount;
    }

    Button CreateButton(Transform parent, string label, Vector2 anchor, Vector2 size, UnityEngine.Events.UnityAction action)
    {
        GameObject obj = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
        Image image = obj.GetComponent<Image>();
        image.color = new Color(0.12f, 0.22f, 0.34f, 0.98f);
        Button button = obj.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        Text text = CreateText(obj.transform, label, new Vector2(0.5f, 0.5f), size - new Vector2(16, 8), 22, TextAnchor.MiddleCenter);
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = new Vector2(8, 4);
        text.rectTransform.offsetMax = new Vector2(-8, -4);
        text.raycastTarget = false;
        return button;
    }

    Text CreateText(Transform parent, string value, Vector2 anchor, Vector2 size, int fontSize, TextAnchor alignment)
    {
        GameObject obj = new GameObject("Text", typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;
        Text text = obj.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.alignment = alignment;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }
}
