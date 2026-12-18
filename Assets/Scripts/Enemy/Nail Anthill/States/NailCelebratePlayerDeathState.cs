using System.Collections;
using Anthill.AI;
using UnityEngine;

public class NailCelebratePlayerDeathState : NailAntAIStateBase
{
    [SerializeField] private float rotationSpeed = 360f;

    public override void Enter()
    {
        base.Enter();
        brain.TriggerReaction(Reaction.HappyFace);
        brain.MakeSound(NailSounds.Happy);
    }

    public override void Execute(float aDeltaTime, float aTimeScale)
    {
        base.Execute(aDeltaTime, aTimeScale);
        TurnTowardsPlayer(aDeltaTime);
    }

    private void TurnTowardsPlayer(float deltaTime)
    {
        Vector3 direction = brain.playerTransform.position - brain.transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude == 0f)
            return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        brain.transform.rotation = Quaternion.RotateTowards(
            brain.transform.rotation,
            targetRotation,
            rotationSpeed * deltaTime
        );
    }

    public override void Exit()
    {
        base.Exit();
    }
}