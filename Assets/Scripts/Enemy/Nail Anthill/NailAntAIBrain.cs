using System;
using Anthill.AI;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class NailAntAIBrain : MonoBehaviour, ISense
{
    //
    // public Transform player;
    // public Transform coin;
    //
    // public float detectionRange = 10f;
    // public float attackRange = 2f;
    // public float rangedAttackRange = 8f;

    public Transform playerTransform;

    public bool aggro = false;
    public bool isAlive = true;
    public bool awareOfCoin = false;
    public bool inRangeToAttack = false;
    public bool rangeAttackUser = false;
    public bool playerDead = false;
    public bool happy = false;
    public bool confused = false;
    public bool attacking = false;
    public bool celebratingPlayerDeath = false;
    
    //will focus on coins above all else
    public bool fixatedOnCoin = false;

    public CoinInventory coinInventory;
    public CoinMemory coinMemory;
    public CoinToss coinToss;
    public Health heath;
    public NailAttack nailAttack;
    public NailShootNail nailShoot;
    public NavMeshAgent navMeshAgent;
    public Rigidbody rb;

    [SerializeField] private Vector2Int randomCoinAmount = new Vector2Int(0, 3);

    //does this go here?
    public event Action<DOTWEENJump> AnnounceJump;

    public event Action<Reaction> AnnounceReactionImage;

    public event Action<NailSounds> AnnounceNailSound;


    void OnEnable()
    {
        heath.AnnounceIsAlive += SetIsAlive;
        coinMemory.AnnounceMemoryNoMemory += SetAwareOfCoin;

        //gives nails random gold coins
        int coinAmount = GetRandomCoinAmount();
        coinInventory.SpawnAndAddCoin(coinAmount, CoinType.Gold);

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        PlayerBrain playerBrain = playerObject.GetComponentInParent<PlayerBrain>();
        playerTransform = playerBrain.physicalBody;

        playerBrain.playerHealth.AnnounceIsAlive += SetCelebrate;
    }

    private void SetCelebrate(bool playerIsAlive)
    {
        Debug.Log(playerIsAlive);
        if (!playerIsAlive)
        {
            celebratingPlayerDeath = true;
            playerDead = true;
        }
        else
        {
            celebratingPlayerDeath = false;
            playerDead = false;
        }
    }

    public int GetRandomCoinAmount()
    {
        //add one to make it inclusive
        return Random.Range(randomCoinAmount.x, randomCoinAmount.y + 1);
    }

    public void CollectConditions(AntAIAgent aAgent, AntAICondition aWorldState)
    {
        aWorldState.Set(NailScenario.Aggro, aggro);
        aWorldState.Set(NailScenario.AwareOfCoin, awareOfCoin);
        aWorldState.Set(NailScenario.Alive, isAlive);
        aWorldState.Set(NailScenario.InRangeToAttack, inRangeToAttack);
        aWorldState.Set(NailScenario.RangeAttackUser, rangeAttackUser);
        aWorldState.Set(NailScenario.Confused, confused);
        aWorldState.Set(NailScenario.Happy, happy);
        aWorldState.Set(NailScenario.PlayerDead, playerDead);
        aWorldState.Set(NailScenario.Attacking, attacking);
        aWorldState.Set(NailScenario.CelebratingPlayerDeath, celebratingPlayerDeath);
    }

    public void MakeSound(NailSounds sound)
    {
        AnnounceNailSound?.Invoke(sound);
    }

    private void SetAwareOfCoin(bool input)
    {
        if (input && fixatedOnCoin)
        {
            awareOfCoin = true;
            return;
        }

     //   if (input && !aggro)
       if(input)
            awareOfCoin = true;
        else
            awareOfCoin = false;
    }

    private void SetIsAlive(bool currentLifeStatus)
    {
        isAlive = currentLifeStatus;
    }

    public void SetJump(DOTWEENJump newJump)
    {
        AnnounceJump?.Invoke(newJump);
    }

    public void TriggerReaction(Reaction reaction)
    {
        AnnounceReactionImage?.Invoke(reaction);
    }

    void OnDestroy()
    {
        heath.AnnounceIsAlive -= SetIsAlive;
        coinMemory.AnnounceMemoryNoMemory -= SetAwareOfCoin;
    }
}