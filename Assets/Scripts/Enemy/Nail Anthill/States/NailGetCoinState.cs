using System.Collections;
using Anthill.AI;
using UnityEngine;

public class NailGetCoinState : NailAntAIStateBase
{
    [SerializeField] private float minDist = 1f;
    [SerializeField] private float distFromCoin = 0f;
    [SerializeField] private float celebrateTime = 3f;
    [SerializeField] private float confusionTime = 3f;

    private Transform target;
    private CoinBrain coinBrain;
    private bool isProcessing;

    public override void Enter()
    {
        base.Enter();
        brain.TriggerReaction(Reaction.Exclamation);
        brain.coinMemory.AnnounceMemoryNoMemory += CheckForCloserCoin;
        isProcessing = false;

        SoundMemory closestMemory = brain.coinMemory.SortMemoriesByDistance();

        if (closestMemory != null)
            GoToCoin(closestMemory.coinBrain.transform);
    }

    public override void Execute(float deltaTime, float aTimeScale)
    {
        base.Execute(deltaTime, aTimeScale);

        if (isProcessing || target == null)
            return;

        float distance = Vector3.Distance(
            brain.transform.position,
            target.position
        );

        if (distance <= minDist)
            OnReachedTarget();

        distFromCoin = (brain.transform.position - target.position).magnitude;

        brain.navMeshAgent.SetDestination(target.position);
    }

    private void CheckForCloserCoin(bool addedMemory)
    {
        if (!addedMemory)
            return;

        SoundMemory closest = brain.coinMemory.SortMemoriesByDistance();

        if (closest == null || closest.coinBrain == coinBrain)
            return;

        float currentDistance = Vector3.Distance(
            brain.transform.position, target.position);

        float newDistance = Vector3.Distance(
            brain.transform.position, closest.soundPosition);

        if (newDistance < currentDistance)
        {
            coinBrain.AnnounceCollected -= SomeoneElseCollectedCoin;
            GoToCoin(closest.coinBrain.transform);
        }
    }

    private void GoToCoin(Transform newTarget)
    {
        target = newTarget;
        coinBrain = target.GetComponent<CoinBrain>();

        if (coinBrain == null)
            return;

        coinBrain.AnnounceCollected += SomeoneElseCollectedCoin;

        brain.navMeshAgent.isStopped = false;
        brain.navMeshAgent.SetDestination(target.position);
    }

    private void SomeoneElseCollectedCoin(CoinBrain coinBrain1)
    {
        if (isProcessing)
            return;

        isProcessing = true;

        coinBrain.AnnounceCollected -= SomeoneElseCollectedCoin;
        brain.navMeshAgent.isStopped = true;
        brain.confused = true;
    }

    private void OnReachedTarget()
    {
        if (isProcessing)
            return;

        isProcessing = true;

        coinBrain.AnnounceCollected -= SomeoneElseCollectedCoin;
        brain.navMeshAgent.isStopped = true;

        coinBrain.Collect(brain.coinInventory);
        brain.happy = true;
    }

    public override void Exit()
    {
        if (coinBrain != null)
            coinBrain.AnnounceCollected -= SomeoneElseCollectedCoin;

        brain.coinMemory.AnnounceMemoryNoMemory -= CheckForCloserCoin;
        base.Exit();
    }
}