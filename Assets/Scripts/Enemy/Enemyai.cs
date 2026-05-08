using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class EnemyAI : MonoBehaviour
{
    public enum State { Patrol, Chase, Attack }

    protected State state = State.Patrol;
    [SerializeField] protected Transform[] patrolPoints;
    [SerializeField] protected float patrolSpeed = 1.5f;
    [SerializeField] protected float chaseSpeed = 4f;
    [SerializeField] protected float attackRange = 1.8f;
    [SerializeField] protected float attackDamage = 10f;
    [SerializeField] protected float attackCooldown = 1.5f;

    protected NavMeshAgent agent;
    protected Transform target;

    private int currentPatrolIndex = 0;
    private float waitAtPoint = 2f;
    private float waitTimer = 0f;
    private bool waiting = false;
    private float lastAttackTime = -999f;

    [Header("Efectos (opcional)")]
    [SerializeField] private AudioClip alertSound;
    [SerializeField] private AudioClip attackSound;
    private AudioSource audioSource;

    protected virtual void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        audioSource = GetComponent<AudioSource>();

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
            target = playerObj.transform;

        GoToNextPatrolPoint();
    }

    protected virtual void Update()
    {
        if (target == null) return;

        float distToTarget = Vector3.Distance(transform.position, target.position);

        Flare nearFlare = NearLight();
        if (nearFlare != null)
        {
            OnLoseTarget();
        }

        switch (state)
        {
            case State.Patrol:
                UpdatePatrol(distToTarget);
                break;
            case State.Chase:
                UpdateChase(distToTarget);
                break;
            case State.Attack:
                UpdateAttack(distToTarget);
                break;
        }
    }

    public void UpdatePatrol()
    {
        float dist = target != null ? Vector3.Distance(transform.position, target.position) : float.MaxValue;
        UpdatePatrol(dist);
    }

    void UpdatePatrol(float distToTarget)
    {
        agent.speed = patrolSpeed;

        Vector3 detectedPos;
        if (DetectTarget(out detectedPos))
        {
            ChangeState(State.Chase);
            return;
        }

        if (patrolPoints == null || patrolPoints.Length == 0) return;

        if (waiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0f)
            {
                waiting = false;
                GoToNextPatrolPoint();
            }
            return;
        }

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            waiting = true;
            waitTimer = waitAtPoint;
        }
    }

    public void UpdateChase()
    {
        float dist = target != null ? Vector3.Distance(transform.position, target.position) : float.MaxValue;
        UpdateChase(dist);
    }

    void UpdateChase(float distToTarget)
    {
        agent.speed = chaseSpeed;

        Vector3 detectedPos;
        if (!DetectTarget(out detectedPos))
        {
            OnLoseTarget();
            ChangeState(State.Patrol);
            return;
        }

        if (distToTarget <= attackRange)
        {
            ChangeState(State.Attack);
            return;
        }

        agent.SetDestination(target.position);
    }

    public void UpdateAttack()
    {
        float dist = target != null ? Vector3.Distance(transform.position, target.position) : float.MaxValue;
        UpdateAttack(dist);
    }

    void UpdateAttack(float distToTarget)
    {
        agent.SetDestination(transform.position);

        if (target != null)
        {
            Vector3 dir = (target.position - transform.position).normalized;
            dir.y = 0f;
            if (dir != Vector3.zero)
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(dir),
                    Time.deltaTime * 8f);
        }

        if (distToTarget > attackRange * 1.2f)
        {
            ChangeState(State.Chase);
            return;
        }

        if (Time.time >= lastAttackTime + attackCooldown)
            Attack();
    }

    public void Attack()
    {
        lastAttackTime = Time.time;

        if (audioSource != null && attackSound != null)
            audioSource.PlayOneShot(attackSound);

        if (target != null)
        {
            Health targetHealth = target.GetComponentInParent<Health>();
            if (targetHealth != null)
                targetHealth.TakeDamage(attackDamage);
        }
    }

    public void ChangeState(State newState)
    {
        if (newState == State.Chase && state == State.Patrol)
            if (audioSource != null && alertSound != null)
                audioSource.PlayOneShot(alertSound);

        if (newState == State.Patrol)
            GoToNextPatrolPoint();

        state = newState;
    }

    void GoToNextPatrolPoint()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        agent.SetDestination(patrolPoints[currentPatrolIndex].position);
        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
    }

    protected abstract bool DetectTarget(out Vector3 detectedPosition);

    protected virtual void OnLoseTarget()
    {
        ChangeState(State.Patrol);
    }

    protected virtual Flare NearLight()
    {
        return null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (patrolPoints == null) return;
        Gizmos.color = Color.blue;
        for (int i = 0; i < patrolPoints.Length; i++)
        {
            if (patrolPoints[i] == null) continue;
            Gizmos.DrawSphere(patrolPoints[i].position, 0.2f);
            if (i + 1 < patrolPoints.Length && patrolPoints[i + 1] != null)
                Gizmos.DrawLine(patrolPoints[i].position, patrolPoints[i + 1].position);
        }
    }
}
