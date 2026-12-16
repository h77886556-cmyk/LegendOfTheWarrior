using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Connect this component to a UI Button or UI object with an EventSystem.</summary>
public class MobileComboButton2D : MonoBehaviour, IPointerDownHandler
{
    public ComboCombat2D playerCombo;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (playerCombo) playerCombo.Attack();
    }

    public void Press()
    {
        if (playerCombo) playerCombo.Attack();
    }
}