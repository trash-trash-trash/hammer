using System;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointController : MonoBehaviour
{
    public Checkpoint currentCheckpoint;

    public List<Checkpoint> levelCheckpoints = new List<Checkpoint>();

    public PlayerSpawn playerSpawn;

    public event Action<Checkpoint> AnnounceCheckpointActivated;

    public event Action AnnounceLevelBeaten;

    private int currentCheckpointIndex = 0;

    private void Start()
    {
        playerSpawn.AnnouncePlayerSpawned += SetStartingCheckpoint;

        foreach (Checkpoint checkpoint in levelCheckpoints)
        {
            checkpoint.AnnouncePlayerHitCheckpoint += UpdateCheckpoints;
        }
    }

    private void SetStartingCheckpoint(PlayerBrain playerObj)
    {
        currentCheckpointIndex = 0;

        UpdateCheckpointStates();
    }

    private void UpdateCheckpoints(Checkpoint checkpoint)
    {
        if (currentCheckpointIndex >= levelCheckpoints.Count - 1)
            return;

        if (checkpoint != levelCheckpoints[currentCheckpointIndex + 1])
            return;

        currentCheckpointIndex++;

        UpdateCheckpointStates();
        int count = levelCheckpoints.Count - 1;
        Debug.Log("Checkpoint " + currentCheckpointIndex + "/" + count);

        if (currentCheckpointIndex == levelCheckpoints.Count - 1)
        {
            Debug.Log("LEVEL COMPLETE");
            AnnounceLevelBeaten?.Invoke();
        }
    }

    private void UpdateCheckpointStates()
    {
        for (int i = 0; i < levelCheckpoints.Count; i++)
        {
            if (i == currentCheckpointIndex)
            {
                levelCheckpoints[i].ChangeCheckpointState(
                    CheckpointState.MarkedForPlayerSpawn);

                currentCheckpoint = levelCheckpoints[i];
            }
            else if (i == currentCheckpointIndex + 1)
            {
                levelCheckpoints[i].ChangeCheckpointState(
                    CheckpointState.Active);
            }
            else
            {
                levelCheckpoints[i].ChangeCheckpointState(
                    CheckpointState.Idle);
            }
        }

        AnnounceCheckpointActivated?.Invoke(levelCheckpoints[currentCheckpointIndex]);
    }
}