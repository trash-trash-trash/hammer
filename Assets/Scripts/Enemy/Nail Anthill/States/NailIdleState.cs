using Anthill.AI;
using UnityEngine;

public class NailIdleState : NailAntAIStateBase
{
    public override void Enter()
    {
        base.Enter();
        brain.TriggerReaction(Reaction.None);
        brain.SetJump(DOTWEENJump.JumpRepeat);
    }
}
