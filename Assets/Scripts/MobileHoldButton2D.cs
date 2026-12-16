using UnityEngine;
using UnityEngine.EventSystems;

public class MobileHoldButton2D : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public PlayerController2D player;
    [Range(-1f, 1f)] public float moveValue = -1f;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (player) player.SetMobileMove(moveValue);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (player) player.ClearMobileMove();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (player) player.ClearMobileMove();
    }
}