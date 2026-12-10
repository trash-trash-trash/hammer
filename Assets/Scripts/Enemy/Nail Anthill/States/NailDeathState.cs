using System.Collections;
using Anthill.AI;
using UnityEngine;

public class NailDeathState : NailAntAIStateBase
{
    public float timeBetweenCoins = 0.1f;

    public override void Enter()
    {
        base.Enter();
        brain.SetJump(DOTWEENJump.Stop);
        brain.navMeshAgent.enabled = false;
        Debug.Log("Nail Death State");
        brain.TriggerReaction(Reaction.None);
        brain.MakeSound(NailSounds.TakeDamage);
        //
        // if (brain.coinInventory.coinsCollected.Count > 0)
        //     StartCoroutine(TossCoinsCoro());
    }

    IEnumerator TossCoinsCoro()
    {
        foreach (CoinBrain coin in brain.coinInventory.coinsCollected)
        {
            brain.coinToss.TossRandom(coin);
            yield return new WaitForSeconds(timeBetweenCoins);
        }
    }
}