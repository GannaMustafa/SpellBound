using System;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class Enemy : MonoBehaviour, IEnemy, Damagable
{
    public enum EnemyState
    {
        Idle,
        Patrol,
        Chase,
        Attack,
        Dead
    }
    public int health { get; set; }
    public int maxHealth = 100;

    [SerializeField] private Slider healthBar;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform[] patrolPoints;

    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float eyeHeight = 2f;
    [SerializeField] private LayerMask DetectionMask;

    [Header("Patrol Settings")]
    [SerializeField] private float idleWaitTime = 2f;

    private NavMeshAgent agent;
    private int currentPatrolIndex = 0;
    private bool isWaiting = false;
    private float waitTimer = 0f;

    [SerializeField] private EnemyState currentState = EnemyState.Idle;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        health = maxHealth;
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = health;
        }
    }

    private void Update()
    {
        if(currentState==EnemyState.Dead) return;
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
    }

    public void ChangeState(EnemyState newState)
    {
        currentState = newState;
    }

    public void Die()
    {
        ChangeState(EnemyState.Dead);
        agent.isStopped = true;
        Destroy(gameObject,2f);
    }

    public void HandleAttackState()
    {
        agent.isStopped = true;
    }

    private void HandleChaseState()
    {
        Vector3 origin = transform.position + Vector3.up * eyeHeight;
        Vector3 targetPoint = playerTransform.position + Vector3.up * eyeHeight;
        Vector3 direction = (targetPoint - origin).normalized;

        RaycastHit hit;

        if (Physics.Raycast(origin, direction, out hit, detectionRange, DetectionMask))
        {
            if (hit.collider.CompareTag("Player"))
            {
                float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
                if (distanceToPlayer <= attackRange)
                {
                    ChangeState(EnemyState.Attack);
                }
                else
                {
                    Follow(playerTransform);
                }
            }
            else
            {
                ChangeState(EnemyState.Patrol);
            }
        }
        else
        {
            ChangeState(EnemyState.Patrol);
        }

    }

    public void HandlePatrolState()
    {
        agent.isStopped=false;
        if(patrolPoints.Length==0) return;

        agent.SetDestination(patrolPoints[currentPatrolIndex].position);

        if(!agent.pathPending && agent.remainingDistance<0.5f)
        {
            isWaiting=true;
            waitTimer = idleWaitTime;
            ChangeState(EnemyState.Idle);
        }

    }

    public void HandleIdleState()
    {
        agent.isStopped=true;

        if(isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if(waitTimer<=0f)
            {
                isWaiting=false;
                currentPatrolIndex=(currentPatrolIndex+1)%patrolPoints.Length;
                ChangeState(EnemyState.Patrol);
            }
        }
    }
    public void Follow(Transform playerTransform)
    {
        agent.isStopped = false;
        agent.SetDestination(playerTransform.position);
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

    public void UpdateHealthUI()
    {
        if (healthBar != null)
        {
            healthBar.value = health;
        }
    }

    public void Heal(int amount)
    {
        health += amount;
    }


}


