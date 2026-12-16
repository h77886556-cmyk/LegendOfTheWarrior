using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MobileControlsSetup2D : MonoBehaviour
{
    public PlayerController2D player;
    public PlayerAttackInput2D attackInput;

    void Start()
    {
        if (!player) player = FindObjectOfType<PlayerController2D>();
        if (!attackInput) attackInput = FindObjectOfType<PlayerAttackInput2D>();
        if (!player) { Debug.LogWarning("MobileControlsSetup2D: PlayerController2D not found."); return; }

        Canvas canvas = FindObjectOfType<Canvas>();
        if (!canvas)
        {
            GameObject canvasObject = new GameObject("Mobile Controls Canvas");
            canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
        }

        if (!FindObjectOfType<EventSystem>())
        {
            GameObject eventObject = new GameObject("EventSystem");
            eventObject.AddComponent<EventSystem>();
            eventObject.AddComponent<StandaloneInputModule>();
        }

        CreateMoveButton(canvas.transform, "◀", new Vector2(0.10f, 0.16f), new Vector2(150, 130), -1f);
        CreateMoveButton(canvas.transform, "▶", new Vector2(0.25f, 0.16f), new Vector2(150, 130), 1f);
        CreateActionButton(canvas.transform, "JUMP", new Vector2(0.83f, 0.17f), new Vector2(170, 135), true);
        CreateActionButton(canvas.transform, "ATTACK", new Vector2(0.94f, 0.29f), new Vector2(190, 150), false);
    }

    void CreateMoveButton(Transform parent, string label, Vector2 anchor, Vector2 size, float direction)
    {
        GameObject button = CreateButton(parent, label, anchor, size);
        MobileHoldButton2D handler = button.AddComponent<MobileHoldButton2D>();
        handler.player = player;
        handler.moveValue = direction;
    }

    void CreateActionButton(Transform parent, string label, Vector2 anchor, Vector2 size, bool jump)
    {
        GameObject button = CreateButton(parent, label, anchor, size);
        MobileActionButton2D handler = button.AddComponent<MobileActionButton2D>();
        handler.player = player;
        handler.attackInput = attackInput;
        handler.jumpButton = jump;
    }

    GameObject CreateButton(Transform parent, string label, Vector2 anchor, Vector2 size)
    {
        GameObject button = new GameObject(label + " Button", typeof(RectTransform), typeof(Image));
        button.transform.SetParent(parent, false);
        RectTransform rect = button.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = size;

        Image image = button.GetComponent<Image>();
        image.color = new Color(0.08f, 0.12f, 0.2f, 0.72f);
        image.raycastTarget = true;

        GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(button.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        Text text = textObject.GetComponent<Text>();
        text.text = label;
        text.alignment = TextAnchor.MiddleCenter;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 30;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.raycastTarget = false;
        return button;
    }
}