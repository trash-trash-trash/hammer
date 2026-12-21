using System;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    public NailProjectilePool nailProjectilePool;
    public PlayerBrain playerBrain;
    public PlayerInputs playerInputs;
    public PlayerSpawn playerSpawn;
    public Quit quit;
    public TimeManager timeManager;

    private bool tutorialOn = true;

    public event Action AnnounceReady;

    public bool TutorialOn
    {
        get { return tutorialOn; }
        set { tutorialOn = value; }
    }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        playerSpawn.AnnouncePlayerSpawned += SetPlayerInputs;
    }

    public void StartLevel()
    {
        playerSpawn.SpawnPlayer();
    }

    private void SetPlayerInputs(PlayerBrain brain)
    {
        playerBrain = brain;
        brain.AnnouncePlayerState += Idle;
    }

    private void Idle(PlayerStates obj)
    {
        if (obj == PlayerStates.Idle)
        {
            playerBrain.AnnouncePlayerState -= Idle;
            playerInputs = playerBrain.playerInputs;
            playerInputs.AnnounceEscape += TogglePause;
            AnnounceReady?.Invoke();
        }
    }

    private void TogglePause(bool input)
    {
        if (input)
        {
            if (!timeManager.paused)
                timeManager.StopTime();
            else
                timeManager.StartTime();
        }
    }

    void OnDestroy()
    {
        if(playerInputs != null)
            playerInputs.AnnounceEscape -= TogglePause;
        
        playerSpawn.AnnouncePlayerSpawned -= SetPlayerInputs;
    }
}