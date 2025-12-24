using UnityEngine;
using UnityEngine.UI;

public class AHealth : MonoBehaviour, IHealth, IDamage
{
    [SerializeField] private float maxHealth = 100f;
    public Image hpSlide;
    private float currentHealth;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    private void Awake()
    {
        ResetHealth();
    }

    private void Update()
    {
            hpSlide.fillAmount = currentHealth / maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        if(currentHealth <= 0)
        {
            Die();
        }
    }
    public void ResetHealth()
    {
        currentHealth = maxHealth;
    }
    public void Heal(float amount)
    {
        currentHealth += amount;
    }
    public void SetHealth(float value)
    {
        currentHealth = value;
    }
    public void Die()
    {
        gameObject.SetActive(false);
    }
}
