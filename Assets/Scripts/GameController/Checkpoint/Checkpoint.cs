using System;
using UnityEngine;

public enum CheckpointState
{
    MarkedForPlayerSpawn,
    Active,
    Idle
}

public class Checkpoint : MonoBehaviour
{
    public CheckpointState currentState = CheckpointState.Idle;

    public event Action<Checkpoint> AnnouncePlayerHitCheckpoint;
    public event Action<CheckpointState> AnnounceCheckpointState;

    public void ChangeCheckpointState(CheckpointState newState)
    {
        currentState = newState;
        AnnounceCheckpointState?.Invoke(newState);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        if (currentState != CheckpointState.Active)
            return;

        AnnouncePlayerHitCheckpoint?.Invoke(this);
    }
}