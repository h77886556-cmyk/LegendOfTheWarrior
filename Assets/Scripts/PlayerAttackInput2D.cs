using UnityEngine;

public class PlayerAttackInput2D : MonoBehaviour
{
    public KeyCode attackKey = KeyCode.J;
    public float cooldown = 0.35f;
    EnemyCombat2D combat;
    float nextAttack;

    void Awake() { combat = GetComponent<EnemyCombat2D>(); }

    void Update()
    {
        if (combat && Input.GetKeyDown(attackKey) && Time.time >= nextAttack)
        {
            combat.Attack();
            nextAttack = Time.time + cooldown;
        }
    }
}
