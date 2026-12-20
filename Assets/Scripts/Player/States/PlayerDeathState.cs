using UnityEngine;

public class PlayerDeathState : PlayerStateBase
{
    public override void OnEnable()
    {
        base.OnEnable();
        playerBrain.TurnOffInputs();

        playerBrain.playerHealth.AnnounceIsAlive += Res;
    }

    private void Res(bool isAlive)
    {
        if (isAlive)
        {
            playerBrain.TurnOnInputs();

            playerBrain.ChangeState(PlayerStates.Spawn);
        }
    }

    void OnDisable()
    {
        playerBrain.playerHealth.AnnounceIsAlive -= Res;
    }
}