using UnityEngine;

public interface IEnemy
{
    public void HandleAttackState();
    
    public void HandlePatrolState();

    public void Follow(Transform playerTransform);
}
