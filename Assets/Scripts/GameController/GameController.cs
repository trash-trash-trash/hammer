using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    public NailProjectilePool nailProjectilePool;
    public PlayerInputs playerInputs;
    public PlayerSpawn playerSpawn;
    public Quit quit;
    public TimeManager timeManager;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        playerSpawn.AnnouncePlayerSpawned += SetPlayerInputs;
    }

    private void SetPlayerInputs(PlayerBrain playerBrain)
    {
        playerInputs = playerBrain.playerInputs;
        playerInputs.AnnounceEscape += TogglePause;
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