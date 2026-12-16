using UnityEngine;

public class MobileInputBridge : MonoBehaviour
{
    public PlayerController2D player;
    public void MoveLeft() { if (player) player.SetMobileMove(-1); }
    public void MoveRight() { if (player) player.SetMobileMove(1); }
    public void StopMove() { if (player) player.SetMobileMove(0); }
    public void Jump() { if (player) player.MobileJump(); }
}