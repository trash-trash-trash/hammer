using System;
using System.Collections;
using UnityEngine;

public class HealCooldownState : HealStateBase
{
    public float cancelChargeCooldown = 3f;

    public float unleashChargecooldown = 5f;

    public override void OnEnable()
    {
        base.OnEnable();
        
        healBrain.playerMovement.FlipIsChargingHeal(false);
        
        float cooldownTime = 0f;

        if (healBrain.cancelledCharge)
            cooldownTime = cancelChargeCooldown;
        else
            cooldownTime = unleashChargecooldown;
        
        StartCoroutine(Cooldown(cooldownTime));
        
        healBrain.playerHeal.Shrink();
    }

    IEnumerator Cooldown(float cooldownTime)
    {
        yield return new WaitForSeconds(cooldownTime); 
        
        healBrain.playerHeal.FlipCanChargeHeal(true);
        healBrain.playerAttack.FlipCanAttack(true);
        
        healBrain.playerHealth.FlipReduceDamage(false);
        
        healBrain.ChangeState(HealState.Idle);
    }
}