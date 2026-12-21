using System.Collections;
using UnityEngine;

public class Tutorial00CutsceneOnPlayerSpawn : TutorialTrigger
{
    public PlayerSpawn playerSpawn;

    public override void Start()
    {
        base.Start();

        activated = false;
        playerSpawn = GameController.Instance.playerSpawn;
        GameController.Instance.AnnounceReady += ActivateTutorial00Cutscene;
    }

    private void ActivateTutorial00Cutscene()
    {
        GameController.Instance.AnnounceReady -= ActivateTutorial00Cutscene;
        talker.StartTalkingAutomatically();
        PlayerBrain playerBrain = GameController.Instance.playerBrain;
        playerBrain.ChangeState(PlayerStates.Talk);
        playerSpawn.AnnouncePlayerSpawned += Reset;
    }

    private void Reset(PlayerBrain obj)
    {
        //should be impossible
        if(activated)
          ActivateTutorial00Cutscene();
    }
}