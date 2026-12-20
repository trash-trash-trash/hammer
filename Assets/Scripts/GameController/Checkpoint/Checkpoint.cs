using System;
using UnityEngine;

[Serializable]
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

    public void ChangeCheckpointState(CheckpointState newState)
    {
        currentState = newState;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player" && currentState == CheckpointState.Active)
        {
            ChangeCheckpointState(CheckpointState.MarkedForPlayerSpawn);
            AnnouncePlayerHitCheckpoint?.Invoke(this);
        }
    }
}