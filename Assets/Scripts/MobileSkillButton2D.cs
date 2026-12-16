using UnityEngine;
using UnityEngine.EventSystems;

public class MobileSkillButton2D : MonoBehaviour, IPointerDownHandler
{
    public PlayerSkills2D playerSkills;
    public bool dragonStrike;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!playerSkills) playerSkills = FindObjectOfType<PlayerSkills2D>();
        if (!playerSkills) return;

        if (dragonStrike) playerSkills.CastDragonStrike();
        else playerSkills.CastFlameBurst();
    }
}
