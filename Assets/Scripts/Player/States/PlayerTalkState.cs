using UnityEngine;

public class PlayerTalkState : PlayerStateBase
{
    private DialogueManager dialogueManager;

    public override void OnEnable()
    {
        base.OnEnable();
        playerBrain.TurnOffInputs();
    }

    void OnDisable()
    {
        playerBrain.TurnOnInputs();
    }
}