using System.Collections;
using Anthill.AI;
using UnityEngine;

public class NailHappyState : NailAntAIStateBase
{
    public float reactionTime = 3f;
    
    public override void Enter()
    {
        base.Enter();
        brain.TriggerReaction(Reaction.HappyFace);
        brain.MakeSound(NailSounds.Happy);
        StartCoroutine(React());
    }

    IEnumerator React()
    {
        yield return new WaitForSeconds(reactionTime);
        brain.happy = false;
    }

    public override void Exit()
    {
        base.Exit();
        brain.happy = false;
    }
}