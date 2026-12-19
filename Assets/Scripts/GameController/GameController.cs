using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    public NailProjectilePool nailProjectilePool;
    public PlayerInputs playerInputs;
    public Quit quit;
    public TimeManager timeManager;
    
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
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
        playerInputs.AnnounceEscape -= TogglePause;
    }
}