using UnityEngine;
using UnityEngine.UI;

public class DevTools : MonoBehaviour
{
    public PlayerSpawn playerSpawn;

    public Button resPlayerButton;
    public Button killPlayerButton;

    public Health playerHealth;

    void Start()
    {
        playerSpawn.AnnouncePlayerSpawned += SetButtons;
    }

    private void SetButtons(PlayerBrain playerBrain)
    {
        playerHealth = playerBrain.playerHealth;
        
        resPlayerButton.onClick.AddListener(ResPlayer);
        killPlayerButton.onClick.AddListener(KillPlayer);
    }

    void ResPlayer()
    {
        playerHealth.Res();
    }

    void KillPlayer()
    {
        playerHealth.Kill();
    }

    void OnDestroy()
    {
        playerSpawn.AnnouncePlayerSpawned -= SetButtons;
    }
}