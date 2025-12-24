using Unity.VisualScripting;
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
        if (gameObject.CompareTag("Player"))
        {
            GameManager.Instance.GameOver();
        }
        else
        {
            GameManager.Instance.AddKill();
            GameManager.Instance.AddMoney(150);
            UIManager.Instance.UpdateUi();
        }
        SaveManager.Instance.SaveGame();
        gameObject.SetActive(false);
    }
}
