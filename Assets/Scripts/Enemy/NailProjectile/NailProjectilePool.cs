using System.Collections.Generic;
using UnityEngine;

public class NailProjectilePool : MonoBehaviour
{
    public GameObject projectilePrefab;

    public List<GameObject> spawnedNotInUse = new List<GameObject>();
    public List<GameObject> spawnedInUse = new List<GameObject>();

    public GameObject SpawnProjectile(Vector3 spawnPosition)
    {
        GameObject projectile;

        if (spawnedNotInUse.Count > 0)
        {
            projectile = spawnedNotInUse[0];
            spawnedNotInUse.RemoveAt(0);
        }
        else
        {
            projectile = Instantiate(projectilePrefab);
        }

        spawnedInUse.Add(projectile);

        projectile.transform.position = spawnPosition;
        projectile.transform.rotation = Quaternion.identity;

        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        NailProjectile nailProjectile = projectile.GetComponent<NailProjectile>();
        nailProjectile.damagedPlayer = false;

        projectile.SetActive(true);

        return projectile;
    }

    public void NailUsedAddToPool(GameObject usedProjectile)
    {
        if (spawnedInUse.Contains(usedProjectile))
        {
            spawnedInUse.Remove(usedProjectile);
            spawnedNotInUse.Add(usedProjectile);

            usedProjectile.SetActive(false);
        }
    }
}