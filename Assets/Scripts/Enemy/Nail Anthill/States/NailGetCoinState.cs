using Anthill.AI;
using UnityEngine;

public class NailGetCoinState : NailAntAIStateBase
{
    public override void Enter()
    {
        base.Enter();

        brain.navMeshAgent.SetDestination(
            brain.coinMemory.mostRecentCoin.transform.position
        );
    }
}