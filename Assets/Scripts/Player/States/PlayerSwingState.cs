using System.Collections;
using UnityEngine;

public class PlayerSwingState : PlayerStateBase
{
    public override void OnEnable()
    {
        base.OnEnable();
        playerBrain.playerHeal.FlipCanChargeHeal(false);
        playerBrain.playerMovement.FlipCanMove(false);
        playerBrain.playerHeal.FlipCanChargeHeal(false);
        StartCoroutine(CooldownTilPlayerCanMoveAgain());
    }
    
    IEnumerator CooldownTilPlayerCanMoveAgain()
    {
        yield return new WaitForSeconds(playerBrain.playerAttack.hammerBrain.hammerSwing.slamDuration);
        yield return new WaitForSeconds(playerBrain.playerAttack.hammerBrain.hammerSwing.swingCooldown/2);
        
        playerBrain.ChangeState(PlayerStates.Idle);
    }

    void OnDisable()
    {
        playerBrain.playerHeal.FlipCanChargeHeal(true);
        playerBrain.playerMovement.FlipCanMove(true);
    }
}
