using UnityEngine;

[RequireComponent(typeof(PlayerLevelSystem2D))]
public class PlayerLevelHUD2D : MonoBehaviour
{
    PlayerLevelSystem2D levels;
    PlayerSkills2D skills;
    HeroDragonTransformation2D dragonForm;
    GUIStyle style;

    void Awake()
    {
        levels = GetComponent<PlayerLevelSystem2D>();
        skills = GetComponent<PlayerSkills2D>();
        dragonForm = GetComponent<HeroDragonTransformation2D>();
    }

    void OnGUI()
    {
        if (levels == null) return;
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontSize = Mathf.Max(16, Screen.height / 38);
            style.normal.textColor = Color.white;
        }
        float width = Mathf.Min(300f, Screen.width * 0.48f);
        GUI.Box(new Rect(12, 12, width + 110, 112), GUIContent.none);
        GUI.Label(new Rect(22, 16, width - 20, 25),
            "المستوى " + levels.Level + "   XP " + levels.Experience + "/" + levels.ExperienceToNextLevel, style);
        float progress = Mathf.Clamp01((float)levels.Experience / levels.ExperienceToNextLevel);
        GUI.Box(new Rect(22, 46, width - 20, 12), GUIContent.none);
        GUI.Box(new Rect(22, 46, (width - 20) * progress, 12), GUIContent.none);
        if (skills != null)
        {
            GUI.Label(new Rect(22, 62, width + 100, 24),
                "اللهب " + skills.GetCurrentFlameDamage() + "  |  ضربة التنين " + skills.GetCurrentDragonDamage(), style);
        }
        if (dragonForm != null)
        {
            string formText = dragonForm.IsTransformed
                ? (dragonForm.ActiveForm == 2 ? "تحول التنين الكامل" : "تحول التنين الأول") + " - " + dragonForm.RemainingTime.ToString("0.0") + "ث"
                : "تحول التنين: المستوى 3 / الكامل: 7 | R";
            GUI.Label(new Rect(22, 86, width + 100, 24), formText, style);
        }
    }
}
