using UnityEngine;

public class HealChargingState : HealStateBase
{
    public override void OnEnable()
    {
        base.OnEnable();
        healBrain.playerMovement.FlipIsChargingHeal(true);
        healBrain.playerHeal.FlipCanChargeHeal(false);
        healBrain.playerAttack.FlipCanAttack(false);
        healBrain.cancelledCharge = false;
        healBrain.timeSpentCharging = 0f;

        healBrain.playerHeal.Grow();
    }

    void Update()
    {
        healBrain.timeSpentCharging += Time.deltaTime;

        UpdateHealCharge(healBrain.playerHealth.currentHP, healBrain.playerHealth.maxHP);

        if (healBrain.timeSpentCharging >= healBrain.minChargeTime && !healBrain.playerHealth.damageReduced)
        {
            healBrain.playerHealth.FlipReduceDamage(true);
        }
    }
    
    public void UpdateHealCharge(int currentHP, int maxHP)
    {
        if (maxHP <= 0)
        {
            healBrain.healCharge = 0;
            return;
        }

        healBrain.healCharge = Mathf.RoundToInt(
            ((float)(maxHP - currentHP) / maxHP) * 100f
        );
    }

    void OnDisable()
    {
        healBrain.timeSpentCharging = 0f;
    }
}