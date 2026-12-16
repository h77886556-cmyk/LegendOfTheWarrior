using UnityEngine;
using UnityEngine.EventSystems;

public class MobileActionButton2D : MonoBehaviour, IPointerDownHandler
{
    public PlayerController2D player;
    public PlayerAttackInput2D attackInput;
    public bool jumpButton;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (jumpButton)
        {
            if (player) player.MobileJump();
        }
        else if (attackInput)
        {
            attackInput.TryAttack();
        }
    }
}