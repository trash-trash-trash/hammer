using UnityEngine;

public class PlayerDeathState : PlayerStateBase
{
    public override void OnEnable()
    {
        base.OnEnable();
        playerBrain.playerAttack.FlipCanAttack(false);
        playerBrain.playerCoinToss.FlipCanToss(false);
        playerBrain.playerMovement.FlipCanMove(false);
        playerBrain.playerMovement.FlipCanRotate(false);
        playerBrain.playerHeal.FlipCanChargeHeal(false);

        playerBrain.playerHealth.AnnounceIsAlive += Res;
    }

    private void Res(bool isAlive)
    {
        if (isAlive)
        {
            playerBrain.playerAttack.FlipCanAttack(true);
            playerBrain.playerCoinToss.FlipCanToss(true);
            playerBrain.playerMovement.FlipCanMove(true);
            playerBrain.playerMovement.FlipCanRotate(true);
            playerBrain.playerHeal.FlipCanChargeHeal(true);

            playerBrain.ChangeState(PlayerStates.Idle);
        }
    }

    void OnDisable()
    {
        playerBrain.playerHealth.AnnounceIsAlive -= Res;
    }
}