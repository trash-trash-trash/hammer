using Anthill.AI;
using UnityEngine;

public class NailRangeAttackState : NailAntAIStateBase
{
    public override void Enter()
    {
        base.Enter();
        brain.TriggerReaction(Reaction.AggroExclamation);
    }
}
