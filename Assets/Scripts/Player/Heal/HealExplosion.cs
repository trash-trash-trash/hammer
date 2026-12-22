
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealExplosion : MonoBehaviour
{
    [Header("References")]
    public Transform healSphere;
    public PlayerHeal playerHeal;

    [Header("Explosion Settings")]
    public float attackDuration = 0.3f;
    public LayerMask attackLayers;

    [Header("Damage")]
    public int maxDamage = 100;

    [Header("Knockback")]
    public float explosionForce = 500f;
    [SerializeField]private float explosionRadius = 5f;
    public float upwardsModifier = 1f;
    public float verticalExplosionForce = 500f;

    [Header("Hit Detection")]
    public int maxColliders = 128;

    private Collider[] hitBuffer;
    public List<GameObject> hitObjects = new List<GameObject>();

    private Coroutine explosionRoutine;

    public event Action AnnounceHealExplosion;

    private void Awake()
    {
        hitBuffer = new Collider[maxColliders];
    }

    public void Explode(int healCharge)
    {
        if (explosionRoutine != null)
            StopCoroutine(explosionRoutine);

        hitObjects.Clear();

        explosionRoutine = StartCoroutine(ExplosionRoutine(healCharge));
    }

    private IEnumerator ExplosionRoutine(int healCharge)
    {
        Vector3 explosionPosition = healSphere.position;

        // Sphere primitive has a default radius of 0.5
        float radius = Mathf.Max(
            healSphere.lossyScale.x,
            healSphere.lossyScale.y,
            healSphere.lossyScale.z
        ) * 0.5f;

        // float chargeMultiplier = Mathf.Clamp01(healCharge / 100f);
        //
        // int damage = Mathf.RoundToInt(maxDamage * chargeMultiplier);

        float timer = 0f;

        while (timer < attackDuration)
        {
            int hitCount = Physics.OverlapSphereNonAlloc(
                explosionPosition,
                radius,
                hitBuffer,
                attackLayers
            );

            for (int i = 0; i < hitCount; i++)
            {
                Collider hit = hitBuffer[i];

                if (hit == null)
                    continue;

                Health health = hit.GetComponentInParent<Health>();
                Rigidbody rb = hit.attachedRigidbody;

                GameObject target = rb != null
                    ? rb.gameObject
                    : health != null
                        ? health.gameObject
                        : hit.gameObject;

                if (hitObjects.Contains(target))
                    continue;

                hitObjects.Add(target);

                Debug.Log("Heal Explosion Hit: " + target.name);

                int damage = -100;

                // Apply damage
                if (health != null)
                    health.ChangeHP(damage);

                // Apply knockback
                if (rb != null)
                {
                    explosionRadius = healSphere.transform.localScale.x;
                    
                    rb.isKinematic = false;

                    rb.AddExplosionForce(
                        explosionForce,// * chargeMultiplier,
                        explosionPosition,
                        explosionRadius,
                        upwardsModifier,
                        ForceMode.Impulse
                    );

                    rb.AddForce(
                        Vector3.up * verticalExplosionForce,// * chargeMultiplier,
                        ForceMode.Impulse
                    );
                }
            }

            timer += Time.deltaTime;
            yield return null;
        }

        hitObjects.Clear();
        explosionRoutine = null;
        
        AnnounceHealExplosion?.Invoke();
    }
}
