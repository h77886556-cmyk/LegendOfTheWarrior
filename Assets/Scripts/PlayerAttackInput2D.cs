using UnityEngine;

public class PlayerAttackInput2D : MonoBehaviour
{
    public KeyCode attackKey = KeyCode.J;
    public float cooldown = 0.35f;
    EnemyCombat2D combat;
    HeroSlashEffect2D slashEffect;
    float nextAttack;

    void Awake()
    {
        combat = GetComponent<EnemyCombat2D>();
        slashEffect = GetComponent<HeroSlashEffect2D>();
    }

    void Update()
    {
        if (combat && Input.GetKeyDown(attackKey) && Time.time >= nextAttack)
        {
            TryAttack();
        }
    }

    public void TryAttack()
    {
        if (!combat || Time.time < nextAttack) return;
        combat.Attack();
        if (slashEffect) slashEffect.PlaySlash();
        nextAttack = Time.time + cooldown;
    }
}
