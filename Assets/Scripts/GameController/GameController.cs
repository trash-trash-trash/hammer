using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    public PlayerInputs playerInputs;
    public TimeManager timeManager;
    public NailProjectilePool nailProjectilePool;
    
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