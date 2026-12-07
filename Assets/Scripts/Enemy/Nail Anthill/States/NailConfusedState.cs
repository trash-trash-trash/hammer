using System.Collections;
using Anthill.AI;
using UnityEngine;

public class NailConfusedState : NailAntAIStateBase
{
    public float reactionTime = 1f;

    public override void Enter()
    {
        base.Enter();
        brain.TriggerReaction(Reaction.Confused);
        StartCoroutine(React());
    }

    IEnumerator React()
    {
        brain.MakeSound(NailSounds.Confused);
        yield return new WaitForSeconds(reactionTime);
        brain.confused = false;
    }
}