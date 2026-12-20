using UnityEngine;

public class CheckpointView : MonoBehaviour
{
    public Color markedForPlayerSpawn = Color.gold;
    public Color active = Color.lightBlue;
    public Color idle = Color.lightCoral;

    public Checkpoint checkpoint;

    public MeshRenderer meshRenderer;
    public TurnOffMeshRendererOnPlay turnOffMeshRenderer;

    void Start()
    {
        checkpoint.AnnouncePlayerHitCheckpoint += SetColor;
    }

    private void SetColor(Checkpoint newCheckpoint)
    {
        switch (newCheckpoint.currentState)
        {
            case CheckpointState.MarkedForPlayerSpawn:
                meshRenderer.material.color = markedForPlayerSpawn;
                break;
            case CheckpointState.Active:
                meshRenderer.material.color = active;
                break;
            case CheckpointState.Idle:
                meshRenderer.material.color = idle;
                break;
        }
    }

    void OnDestroy()
    {
        checkpoint.AnnouncePlayerHitCheckpoint -= SetColor;
    }
}