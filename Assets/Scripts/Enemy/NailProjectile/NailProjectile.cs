using UnityEngine;

public class NailProjectile : MonoBehaviour
{
    public NailProjectilePool nailProjectilePool;

    public bool damagedPlayer = false;

    public int damage = -10;

    public Rigidbody rb;

    void Start()
    {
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

            NailAttachmentPoints attachmentPoints =
                playerHealth.GetComponent<NailAttachmentPoints>();

            if (attachmentPoints != null)
            {
                attachmentPoints.AttachNail(gameObject);
            }
            else
            {
                nailProjectilePool.NailUsedAddToPool(gameObject);
            }
        }
    }
}