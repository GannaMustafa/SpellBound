using UnityEngine;

public class PlayerDamage : MonoBehaviour, Damagable
{
    public int health { get; set; } = 100;


    public void Die()
    {
        GameManager.Instance.LoadScene("MainMenu");
    }

    public void Heal(int amount)
    {
        health += amount;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

}
