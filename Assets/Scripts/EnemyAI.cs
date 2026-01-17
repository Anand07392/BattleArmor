using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Android;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    [SerializeField] EnemyShooter enemyShooter;

    [Header("Patrol Points")] 
    [SerializeField] Transform pointA;
    [SerializeField] Transform pointB;
    private Vector3 startPosition;

    [Header("Ranges")]
    [SerializeField] float chaseRange = 30f;
    [SerializeField] float attackRange = 15f;
    private float lostSightTimer = 0f;

/*    [Header("Attack Settings")]
    [SerializeField] float attackCooldown = 2f;
    [SerializeField] float attackDamage = 100f;*/
    //private float lastAttackTime = 0f;

    [Header("Audio")]
    [SerializeField] public AudioSource audioSource;
    [SerializeField] public AudioClip chaseClip;
    [SerializeField] public AudioClip attackClip;

    NavMeshAgent agent;
    Transform currentPatrolTarget;

    enum EnemyState
    {
        Entering,
        Patrolling,
        Chasing,
        Attacking,
        Returning
    }
    EnemyState state= EnemyState.Entering;
    void EnterPatrol()
    {
        agent.isStopped = false;
        currentPatrolTarget = pointA;
        agent.SetDestination(currentPatrolTarget.position);
        StopSound();
        state = EnemyState.Patrolling;
    }

    void EnterChase()
    {
        agent.isStopped = false;
        PlayChaseSound();
        state = EnemyState.Chasing;
    }

    void EnterAttack()
    {
        agent.isStopped = true; // stop moving
        PlayAttackSound();
        state = EnemyState.Attacking;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        startPosition = transform.position;

        currentPatrolTarget = pointA;
        agent.SetDestination(currentPatrolTarget.position);
        EnterPatrol();
    }

    // Update is called once per frame
    void Update()
    {
        float distToPlayer = Vector3.Distance(player.position, transform.position);

        switch (state)
        {
            case EnemyState.Patrolling:
                PatrolBehaviour(distToPlayer);
                break;

            case EnemyState.Chasing:
                ChaseBehaviour(distToPlayer);
                PlayChaseSound();
                break;

            case EnemyState.Attacking:
                AttackBehaviour(distToPlayer);
                break;

            case EnemyState.Returning:
                ReturnBehaviour();
                break;
        }
    }
    void PatrolBehaviour(float distToPlayer)
    {
        // If player enters chase range → chase
        if (distToPlayer <= chaseRange)
        {
            EnterChase();
            return;
        }

        // Move between A ↔ B in loop
        if (Vector3.Distance(transform.position, currentPatrolTarget.position) < 1f)
        {
            currentPatrolTarget = (currentPatrolTarget == pointA) ? pointB : pointA;
            agent.SetDestination(currentPatrolTarget.position);
        }
    }
    void ChaseBehaviour(float distToPlayer)
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);

        RotateTowardsPlayer(); // 🔥 NEW (IMPORTANT)

        if (distToPlayer <= attackRange)
        {
            agent.isStopped = true;
            PlayAttackSound();
            state = EnemyState.Attacking;
            return;
        }

        if (distToPlayer > chaseRange)
        {
            lostSightTimer += Time.deltaTime;
            if (lostSightTimer >= 5f)
            {
                agent.SetDestination(startPosition);
                StopSound();
                state = EnemyState.Returning;
            }
        }
        else
        {
            lostSightTimer = 0f;
        }

    }
    void AttackBehaviour(float distToPlayer)
    {
        RotateTowardsPlayer(); // 🔥 REQUIRED

        if (distToPlayer > attackRange)
        {
            PlayChaseSound();
            agent.isStopped = false;
            state = EnemyState.Chasing;
            return;
        }

        // Shoot only when facing player
        Vector3 toPlayer = (player.position - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, toPlayer);

        if (angle < 10f) // facing player
        {
            enemyShooter.TryShoot();
        }
    }
    void ReturnBehaviour()
    {
        agent.SetDestination(startPosition);

        if (Vector3.Distance(transform.position, startPosition) < 1f)
        {
            EnterPatrol();
        }
    }
    void RotateTowardsPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f; // keep tank flat

        if (direction.sqrMagnitude < 0.01f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * 5f
        );
    }
    void PlayChaseSound()
    {
        if (audioSource.clip != chaseClip)
        {
            audioSource.clip = chaseClip;
            audioSource.Play();
        }
    }
    void PlayAttackSound()
    {
        if (audioSource.clip != attackClip)
        {
            audioSource.clip = attackClip;
            audioSource.Play();
        }
    }
    void StopSound()
    {
        audioSource.Stop();
    }
}
