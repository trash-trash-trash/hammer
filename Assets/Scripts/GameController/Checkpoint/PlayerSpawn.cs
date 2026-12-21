using System;
using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    public GameObject playerPrefab;
    public GameObject playerObj = null;

    public CheckpointController checkpointController;

    public event Action<PlayerBrain> AnnouncePlayerSpawned;

    public Transform physicalBody;
    public PlayerBrain playerBrain;

    //track Scene

    //on scene load / main menu play

    public void SpawnPlayer()
    {
        if (playerObj == null)
        {
            playerObj = Instantiate(playerPrefab);
        }

        playerBrain = playerObj.GetComponentInParent<PlayerBrain>();

        if (playerBrain == null)
            playerBrain = playerObj.GetComponentInChildren<PlayerBrain>(true);

        physicalBody = playerBrain.physicalBody;

        physicalBody.position = checkpointController.currentCheckpoint.transform.position;
        physicalBody.rotation = checkpointController.currentCheckpoint.transform.rotation;

        Health health = physicalBody.GetComponentInParent<Health>();

        if (health == null)
            health = physicalBody.GetComponentInChildren<Health>(true);

        if (health == null)
        {
            Debug.LogError("Health component not found!");
            return;
        }

        health.AnnounceIsAlive -= Die;
        health.AnnounceIsAlive += Die;

        AnnouncePlayerSpawned?.Invoke(playerBrain);
        Debug.Log("Spawned " + playerObj);
    }

    public void Reset()
    {
        physicalBody.position = checkpointController.currentCheckpoint.transform.position;
        physicalBody.rotation = checkpointController.currentCheckpoint.transform.rotation;
        playerBrain.ChangeState(PlayerStates.Spawn);
        AnnouncePlayerSpawned?.Invoke(playerBrain);
        Debug.Log("Respawned " + playerObj);
    }

    private void Die(bool isAlive)
    {
        if (!isAlive)
        {
        }
    }
}