using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    public Slider hpSlider;
    public PlayerHealth playerHealth;
    public Slider dashSlider;
    public PlayerMovement playerMovement;

    void Start()
    {
        if (playerHealth == null)
        {
            playerHealth = FindFirstObjectByType<PlayerHealth>();
        }

        if (playerHealth != null && hpSlider != null)
        {
            hpSlider.minValue = 0f;
            hpSlider.maxValue = playerHealth.GetMaxHealth();
            hpSlider.value = playerHealth.GetCurrentHealth();

            playerHealth.OnHealthChanged += UpdateHealthBar;
        }

        if (dashSlider != null)
        {
            dashSlider.minValue = 0f;
            dashSlider.maxValue = 1f;
            dashSlider.value = 1f;
        }

        if (playerMovement == null)
        {
            playerMovement = FindFirstObjectByType<PlayerMovement>();
        }
    }

    void Update()
    {
        if (playerMovement != null && dashSlider != null)
        {
            dashSlider.value = playerMovement.DashCooldownProgress;
        }
    }

    private void UpdateHealthBar(float current, float max)
    {
        if (hpSlider != null)
        {
            hpSlider.value = current;
        }
    }

    void OnDestroy()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthBar;
        }
    }
}