using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Enemy : MonoBehaviour, IEnemy, Damagable
{
    public enum EnemyState { Idle, Patrol, Chase, Attack, Dead }

    public int health { get; set; }
    public int maxHealth = 100;

    [SerializeField] private Slider healthBar;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private Animator animator;

    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float eyeHeight = 2f;
    [SerializeField] private LayerMask detectionMask;

    [Header("Patrol Settings")]
    [SerializeField] private float idleWaitTime = 2f;

    [Header("Attack Settings")]
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private int attackDamage = 10;

    private NavMeshAgent agent;
    private int currentPatrolIndex = 0;
    private bool isWaiting = false;
    private float waitTimer = 0f;
    private float attackTimer = 0f;

    [SerializeField] private EnemyState currentState = EnemyState.Idle;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        health = maxHealth;
        UpdateHealthUI();

        if (patrolPoints.Length > 0)
        {
            ChangeState(EnemyState.Patrol);
        }
    }

    private void Update()
    {
        if (currentState == EnemyState.Dead) return;

        if (health <= 0 && currentState != EnemyState.Dead)
        {
            Die();
            return;
        }

        switch (currentState)
        {
            case EnemyState.Idle:
                HandleIdleState();
                break;
            case EnemyState.Patrol:
                HandlePatrolState();
                break;
            case EnemyState.Chase:
                HandleChaseState();
                break;
            case EnemyState.Attack:
                HandleAttackState();
                break;
        }
        float targetSpeed = 0f;
        if (currentState == EnemyState.Patrol|| currentState == EnemyState.Chase) targetSpeed = 1f;
        if (currentState == EnemyState.Patrol|| currentState == EnemyState.Chase) targetSpeed = 1f;

        float currentSpeed = animator.GetFloat("Speed");
        animator.SetFloat("Speed", Mathf.MoveTowards(currentSpeed, targetSpeed, Time.deltaTime * 5f));
    
}

    public void ChangeState(EnemyState newState)
    {
        if (currentState == newState) return;

        currentState = newState;

        if (currentState == EnemyState.Patrol)
        {
            isWaiting = false;
            if (patrolPoints.Length > 0)
            {
                agent.SetDestination(patrolPoints[currentPatrolIndex].position);
            }
        }
        else if (currentState == EnemyState.Attack)
        {
            attackTimer = attackCooldown;
        }
    }

    public void Die()
    {
        ChangeState(EnemyState.Dead);
        agent.isStopped = true;
        AudioManager.instance.PlayEnemyDeathSound();
        animator.SetTrigger("Die");
        Destroy(gameObject, 3f);
    }

    private bool CanSeePlayer()
    {
        if (playerTransform == null) return false;

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer > detectionRange) return false;

        Vector3 origin = transform.position + Vector3.up * eyeHeight;
        Vector3 targetPoint = playerTransform.position + Vector3.up * eyeHeight;
        Vector3 direction = (targetPoint - origin).normalized;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, detectionRange, detectionMask))
        {
            return hit.collider.CompareTag("Player");
        }
        return false;
    }

    private void HandleIdleState()
    {

        agent.isStopped = true;

        if (CanSeePlayer())
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                isWaiting = false;
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                ChangeState(EnemyState.Patrol);
            }
        }
    }

    public void HandlePatrolState()
    {


        if (patrolPoints.Length == 0)
        {
            ChangeState(EnemyState.Idle);
            return;
        }

        if (CanSeePlayer())
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        agent.isStopped = false;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            isWaiting = true;
            waitTimer = idleWaitTime;
            ChangeState(EnemyState.Idle);
        }
    }

    private void HandleChaseState()
    {


        if (playerTransform == null)
        {
            ChangeState(EnemyState.Patrol);
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= attackRange)
        {
            ChangeState(EnemyState.Attack);
            return;
        }

        if (CanSeePlayer())
        {
            Follow(playerTransform);
        }
        else
        {
            if (distanceToPlayer > detectionRange * 1.5f)
            {
                ChangeState(EnemyState.Patrol);
            }
            else
            {
                Follow(playerTransform);
            }
        }
    }

    public void HandleAttackState()
    {
        agent.isStopped = true;

        if (playerTransform == null)
        {
            ChangeState(EnemyState.Patrol);
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer > attackRange * 1.5f)
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            animator.SetTrigger("Attack");

            // TODO: attack logic
            Debug.Log("Enemy attacks player");
            // player.GetComponent<Damagable>().TakeDamage(attackDamage);

            attackTimer = attackCooldown;
        }
    }

    public void Follow(Transform target)
    {
        agent.isStopped = false;
        agent.SetDestination(target.position);
    }

    public void TakeDamage(int damage)
    {
        if (currentState == EnemyState.Dead) return;

        health -= damage;
        animator.SetTrigger("GetHit");
        UpdateHealthUI();

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayEnemyHitSound();
        }
        else
        {
            Debug.LogWarning("AudioManager instance null");
        }

        if (health <= 0)
        {
            Die();
        }
        else
        {
            ChangeState(EnemyState.Chase);
        }
    }

    public void Heal(int amount)
    {
        health = Mathf.Min(health + amount, maxHealth);
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = health;
        }
    }
}