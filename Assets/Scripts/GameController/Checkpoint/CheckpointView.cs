using UnityEngine;

public class CheckpointView : MonoBehaviour
{
    public Color markedForPlayerSpawn = Color.cyan;
    public Color active = Color.gold;
    public Color idle = Color.darkRed;

    public Checkpoint checkpoint;

    public MeshRenderer meshRenderer;

    void Start()
    {
        checkpoint.AnnounceCheckpointState += SetColor;
    }

    private void SetColor(CheckpointState newState)
    {
        switch (newState)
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
        checkpoint.AnnounceCheckpointState -= SetColor;
    }
}