using UnityEngine;

public class PlayerIdleState : PlayerStateBase
{
    public override void OnEnable()
    {
        base.OnEnable();
        playerBrain.playerHeal.FlipCanChargeHeal(true);
    }
}
