using UnityEngine;
using UnityEngine.UI;

public class EnemyDamage : MonoBehaviour,Damagable
{
    public int maxHealth = 100;
    public int health { get; set; } 
    [SerializeField] private Slider healthSlider;


    void Start()
    {
        health = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.minValue = 0;
            UpdateHealthUI(); 
        }
    }
    public void Die()
    {
        Destroy(gameObject);
        
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        UpdateHealthUI();
        AudioManager.instance.PlayEnemyHitSound();
        if (health <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        health += amount;
    }

    public void UpdateHealthUI() {
        if (healthSlider != null) 
        {  
            healthSlider.value = health; 
        }
    }

}
