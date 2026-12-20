using UnityEngine;
using UnityEngine.EventSystems;

public class MobileDashButton2D : MonoBehaviour, IPointerDownHandler
{
    public HeroDash2D heroDash;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!heroDash) heroDash = FindObjectOfType<HeroDash2D>();
        if (heroDash) heroDash.TryDash();
    }
}