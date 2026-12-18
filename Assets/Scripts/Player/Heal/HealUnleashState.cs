using System.Collections;
using UnityEngine;

public class HealUnleashState : HealStateBase
{
    public float unleashTime = 1f;

    public override void OnEnable()
    {
        base.OnEnable();
        healBrain.playerMovement.FlipCanMove(false);
        healBrain.playerMovement.FlipCanRotate(false);
        StartCoroutine(Unleash());
        healBrain.playerHeal.PauseScaling();
    }

    private IEnumerator Unleash()
    {
        yield return new WaitForSeconds(unleashTime);

        healBrain.healExplosion.Explode(healBrain.healCharge);

        healBrain.playerMovement.FlipCanMove(true);
        healBrain.playerMovement.FlipCanRotate(true);
        healBrain.ChangeState(HealState.Cooldown);
        
        healBrain.playerHealth.ChangeHP(healBrain.healCharge);
    }
}