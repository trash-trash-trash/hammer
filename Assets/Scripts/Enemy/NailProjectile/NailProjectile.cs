using UnityEngine;

public class NailProjectile : MonoBehaviour
{
    public NailProjectilePool nailProjectilePool;

    public bool damagedPlayer = false;

    public int damage = -10;

    public Rigidbody rb;

    void Start()
    {
        //nail projectile ignores enemy and nail projectile layer
        Physics.IgnoreLayerCollision(12, 8);
        Physics.IgnoreLayerCollision(12, 12);

        nailProjectilePool = GameController.Instance.nailProjectilePool;
    }

    void OnCollisionEnter(Collision collision)
    {
        Health playerHealth = collision.collider.GetComponentInParent<Health>();

        if (playerHealth != null && !damagedPlayer)
        {
            damagedPlayer = true;
            playerHealth.ChangeHP(damage);
            nailProjectilePool.NailUsedAddToPool(gameObject);
        }
    }
}