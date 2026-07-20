using UnityEngine;

public interface Damagable
{
    public int health { get; set; }

    public void TakeDamage(int damage);
    public void Heal(int amount);
    public void Die();




}
