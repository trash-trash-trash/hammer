using System;
using UnityEngine;

public class HammerShockwave : MonoBehaviour
{
    public float shockwaveRadius = 50f;
    public LayerMask shockwaveLayers;

    public float shockwaveForce = 5f;

    public HammerAttack hammerAttack;
    public HealExplosion healExplosion;
    
    void Start()
    {
        hammerAttack.AnnounceHammerHit += ActivateShockwave;
        healExplosion.AnnounceHealExplosion += ActivateShockwave;
    }

    public void ActivateShockwave()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, shockwaveRadius, shockwaveLayers);

        foreach (Collider hit in hits)
        {
            IGetHammered hammered = hit.GetComponentInParent<IGetHammered>();
            Rigidbody rb = hit.GetComponentInParent<Rigidbody>();

            if (hammered == null || rb == null)
            {
                Debug.Log($"{hit.name} | IGetHammered: {hammered != null} | Rigidbody: {rb != null}");
                continue;
            }

            if(hammered.CanGetHammered())
                rb.AddForce(Vector3.up * shockwaveForce, ForceMode.Impulse);

            Debug.Log("shockwave hit " + hit.name);
        }
    }

    private void OnDestroy()
    {
        hammerAttack.AnnounceHammerHit -= ActivateShockwave;
        healExplosion.AnnounceHealExplosion  -= ActivateShockwave;
    }
}