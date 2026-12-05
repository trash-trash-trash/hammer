using Anthill.AI;
using UnityEngine;
using UnityEngine.AI;

public class NailAntAIBrain : MonoBehaviour, ISense
{
    //
    // public Transform player;
    // public Transform coin;
    //
    // public float detectionRange = 10f;
    // public float attackRange = 2f;
    // public float rangedAttackRange = 8f;

    public bool aggro = false;
    public bool isAlive = true;
    public bool awareOfCoin = false;
    public bool inRangeToAttack = false;
    public bool rangeAttackUser = false;
    public bool playerDead = false;

    public CoinMemory coinMemory;
    public Health heath;
    public NavMeshAgent navMeshAgent;
    
    void Start()
    {
        heath.AnnounceIsAlive += SetIsAlive;
        coinMemory.AnnounceMemoryNoMemory += SetAwareOfCoin;
    }

    public void CollectConditions(AntAIAgent aAgent, AntAICondition aWorldState)
    {
        aWorldState.Set(NailScenario.Aggro, aggro);
        aWorldState.Set(NailScenario.AwareOfCoin, awareOfCoin);
        aWorldState.Set(NailScenario.Alive, isAlive);
        aWorldState.Set(NailScenario.InRangeToAttack, inRangeToAttack);
        aWorldState.Set(NailScenario.RangeAttackUser, rangeAttackUser);
        aWorldState.Set(NailScenario.PlayerDead, playerDead);
    }

    private void SetAwareOfCoin(bool input)
    {
        if (input)
            awareOfCoin = true;
        else 
            awareOfCoin = false;
    }

    private void SetIsAlive(bool currentLifeStatus)
    {
        isAlive = currentLifeStatus;
    }

    void OnDestroy()
    {
        heath.AnnounceIsAlive -= SetIsAlive;
        coinMemory.AnnounceMemoryNoMemory -= SetAwareOfCoin;
    }
}