using UnityEngine;

public class PlayerSpawnState : PlayerStateBase
{
    public override void OnEnable()
    {
        base.OnEnable();
        playerBrain.placeObjectOnGround.PlaceOnGround();
    }

    void OnDisable()
    {
        playerBrain.TurnOnInputs();
    }
}