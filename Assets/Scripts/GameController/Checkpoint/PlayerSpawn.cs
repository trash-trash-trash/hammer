using System;
using UnityEngine;

public class PlayerSpawn : MonoBehaviour
{
    public GameObject playerPrefab;
    private GameObject playerObj = null;

    public CheckpointController checkpointController;

    public event Action<GameObject> AnnouncePlayerSpawned;

    public Transform physicalBody;
    public PlayerBrain playerBrain;

    //track Scene

    //on scene load / main menu play

    void Start()
    {
        SpawnPlayer();
    }

    public void SpawnPlayer()
    {
        if (playerObj == null)
        {
            playerObj = Instantiate(playerPrefab);
        }

        playerBrain = playerObj.GetComponentInParent<PlayerBrain>();

        if (playerBrain == null)
            playerBrain = playerObj.GetComponentInChildren<PlayerBrain>(true);

        if (playerBrain == null)
        {
            Debug.LogError("PlayerBrain not found on player!");
            return;
        }

        physicalBody = playerBrain.physicalBody;

        if (physicalBody == null)
        {
            Debug.LogError("PhysicalBody not assigned on PlayerBrain!");
            return;
        }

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

        AnnouncePlayerSpawned?.Invoke(playerObj);
    }

    private void Die(bool isAlive)
    {
        if (!isAlive)
        {
        }
    }
}