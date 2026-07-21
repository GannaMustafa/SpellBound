using UnityEngine;

public interface IEnemy
{
    void HandleAttackState();
    
    void HandlePatrolState();

    void Follow(Transform playerTransform);

}
