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
        
        markedForPlayerSpawn = new Color (markedForPlayerSpawn.r,markedForPlayerSpawn.g,markedForPlayerSpawn.b,.5f);
        active = new Color (active.r,active.g,active.b,.5f);
        idle = new Color (idle.r,idle.g,idle.b,.5f);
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