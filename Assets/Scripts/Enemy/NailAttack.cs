using UnityEngine;

public class NailAttack : MonoBehaviour
{
    public float attackRadius = 2f;
    public int damage = -10;
    public LayerMask playerLayer;

    private bool isActive;
    private bool hasDamagedPlayer;

    public void TurnAttackOn()
    {
        isActive = true;
        hasDamagedPlayer = false;
    }

    public void TurnAttackOff()
    {
        isActive = false;
    }

    private void Update()
    {
        if (!isActive || hasDamagedPlayer)
            return;

        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            attackRadius,
            playerLayer
        );

        foreach (Collider hit in hits)
        {
            Health playerHealth = hit.GetComponentInParent<Health>();

            if (playerHealth == null)
                continue;

            playerHealth.ChangeHP(damage);
            hasDamagedPlayer = true;

            Debug.Log("Nail: Player hit!");
            break;
        }
    }
}