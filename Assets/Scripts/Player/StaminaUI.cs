using UnityEngine;
using UnityEngine.UI;

public class StaminaUI : MonoBehaviour
{
    public PlayerStamina playerStamina;

    public Slider staminaSlider;

    public PlayerSpawn playerSpawn;

    void Awake()
    {
        playerSpawn.AnnouncePlayerSpawned += SetPlayerStamina;
    }

    private void SetPlayerStamina(PlayerBrain playerBrain)
    {
        if (playerStamina == null)
        {
            playerStamina = playerBrain.playerStamina;
            playerStamina.AnnounceStamina += UpdateStaminaUI;
        }
    }

    private void UpdateStaminaUI(float stamina)
    {
        staminaSlider.value = stamina;
    }

    private void OnDestroy()
    {
        playerStamina.AnnounceStamina -= UpdateStaminaUI;
    }
}