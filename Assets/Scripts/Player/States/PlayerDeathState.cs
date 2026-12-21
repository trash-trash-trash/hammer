using UnityEngine;

public class PlayerDeathState : PlayerStateBase
{
    public override void OnEnable()
    {
        base.OnEnable();
        playerBrain.TurnOffInputs();
    }

    void OnDisable()
    {
    }
}