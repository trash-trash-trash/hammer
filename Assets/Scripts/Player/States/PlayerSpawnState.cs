using System.Collections;
using UnityEngine;

public class PlayerSpawnState : PlayerStateBase
{
    public override void OnEnable()
    {
        base.OnEnable();
        playerBrain.playerHealth.Res();
        playerBrain.playerStamina.ResetStamina();
        playerBrain.placeObjectOnGround.PlaceOnGround();
        StartCoroutine(HackWait());
    }

    IEnumerator HackWait()
    {
        yield return new WaitForFixedUpdate();
        playerBrain.ChangeState(PlayerStates.Idle);
    }

    void OnDisable()
    {
        playerBrain.TurnOnInputs();
    }
}