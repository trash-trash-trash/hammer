using System;
using Unity.Cinemachine;
using UnityEngine;

public class CinemachineCameraManager : MonoBehaviour
{
    public CinemachineCamera followCamera;

    public PlayerSpawn playerSpawn;

    void Awake()
    {
        playerSpawn.AnnouncePlayerSpawned += SetFollowCameraTarget;
    }

    private void SetFollowCameraTarget(PlayerBrain playerBrain)
    {
        Debug.Log("SetFollowCameraTarget");
        followCamera.Target.TrackingTarget = playerBrain.physicalBody;
    }

    private void OnDestroy()
    {
        playerSpawn.AnnouncePlayerSpawned -= SetFollowCameraTarget;
    }
}