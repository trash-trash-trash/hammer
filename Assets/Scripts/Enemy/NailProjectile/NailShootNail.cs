using UnityEngine;

public class NailShootNail : MonoBehaviour
{
    public float shootForce = 50f;

    public NailProjectilePool nailProjectilePool;

    public Transform shootPoint;

    void Start()
    {
        nailProjectilePool = GameController.Instance.nailProjectilePool;
    }

    public void ShootNail()
    {
        GameObject projectile = nailProjectilePool.SpawnProjectile(shootPoint.position);

        projectile.transform.rotation = shootPoint.rotation * Quaternion.Euler(-90f, 0f, 0f);

        Rigidbody rb = projectile.GetComponent<Rigidbody>();

        rb.AddForce(shootPoint.forward * shootForce, ForceMode.Impulse);
    }
}