using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    public bool activated = false;

    public ITalk talker;
    public GameController gameController;

    public Checkpoint checkpoint;

    public virtual void Start()
    {
        gameController = GameController.Instance;

        if (gameController.TutorialOn)
            activated = true;

        checkpoint.AnnouncePlayerHitCheckpoint += TurnOff;
    }

    private void TurnOff(Checkpoint obj)
    {
        FlipActivated(false);
    }

    public void FlipActivated(bool input)
    {
        activated = input;
    }

    public virtual void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || !activated)
            return;
        
        FlipActivated(false);
        talker.StartTalkingAutomatically();
    }
}