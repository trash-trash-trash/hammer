using Anthill.AI;
using UnityEngine;

public class NailJumpAttackState : NailAntAIStateBase
{
    public override void Enter()
    {
        base.Enter();
        brain.TriggerReaction(Reaction.AggroExclamation);
    }
}
