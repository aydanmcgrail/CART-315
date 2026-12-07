using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private int health = 100;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int flowerHealthGain = 8;
    [SerializeField] private int healthLossAmount = 2;
    [SerializeField] private float healthLossInterval = 1f;

    private bool hasLoggedDeath;

    private void Start()
    {
        if (slider == null)
        {
            Debug.LogError($"HealthBar on {name} requires a Slider reference.", this);
        }
        else
        {
            slider.minValue = 0;
            slider.maxValue = maxHealth;
            slider.wholeNumbers = true;
        }

        ChangeHealth(0);
        InvokeRepeating(nameof(LoseHealth), healthLossInterval, healthLossInterval);
    }

    public void CollectFlower()
    {
        ChangeHealth(flowerHealthGain);
    }

    public void ChangeHealth(int amount)
    {
        health = Mathf.Clamp(health + amount, 0, maxHealth);

        if (slider != null)
        {
            slider.value = health;
        }

        if (health == 0 && !hasLoggedDeath)
        {
            Debug.Log("You Died");
            hasLoggedDeath = true;
        }
        else if (health > 0)
        {
            hasLoggedDeath = false;
        }
    }

    private void LoseHealth()
    {
        ChangeHealth(-healthLossAmount);
    }

    private void OnValidate()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        health = Mathf.Clamp(health, 0, maxHealth);
        flowerHealthGain = Mathf.Max(0, flowerHealthGain);
        healthLossAmount = Mathf.Max(0, healthLossAmount);
        healthLossInterval = Mathf.Max(0.1f, healthLossInterval);
    }
}
