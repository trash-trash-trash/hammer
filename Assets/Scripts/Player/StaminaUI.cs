using UnityEngine;
using UnityEngine.UI;

public class StaminaUI : MonoBehaviour
{
    public PlayerStamina playerStamina;

    public Slider staminaSlider;

    //TODO: set when player spawns
    void Awake()
    {
        playerStamina.AnnounceStamina += UpdateStaminaUI;
    }
    
    private void UpdateStaminaUI(float stamina)
    {
        staminaSlider.value = stamina;
    }

    private void OnDisable()
    {
        playerStamina.AnnounceStamina -= UpdateStaminaUI;
    }
}