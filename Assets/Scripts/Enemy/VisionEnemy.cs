using UnityEngine;

public class VisionEnemy : EnemyAI
{
    [Header("Deteccion Visual")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float losePlayerRange = 15f;
    [SerializeField] private float fieldOfView = 90f;
    private Transform player;

    [Header("Huida de bengala")]
    [SerializeField] private float flareDetectionRadius = 8f;
    [SerializeField] private float fleeSpeed = 5f;
    [SerializeField] private string flareTag = "Light";

   
    [Header("Components")]
    [SerializeField] private Animator animator;

    private bool fleeing;

    // Hashes para no usar strings en cada Update (más eficiente)
    private static readonly int HashWalking = Animator.StringToHash("IsWalking");
    private static readonly int HashRunning = Animator.StringToHash("IsRunning");
    private static readonly int HashAttacking = Animator.StringToHash("IsAttacking");

    protected override void Start()
    {
        base.Start();
        player = target;
    }

    protected override void Update()
    {
        if (player == null) return;

        Flare flare = NearLight();

        if (flare != null)
        {
            fleeing = true;
            SetAnimationState(walking: true, running: false, attacking: false);
            UpdateFlee(flare.transform);
            return; 
        }
        else if (fleeing)
        {
            fleeing = false;
            ChangeState(State.Chase);
        }

        base.Update();
        UpdateAnimations(); // ← acá va
    }

    // Actualiza las animaciones según el estado actual de EnemyAI
    private void UpdateAnimations()
    {
        Debug.Log($"State: {state}"); // agregá esto temporalmente

        switch (state)
        {
            case State.Patrol:
                bool isMoving = agent.velocity.sqrMagnitude > 0.1f;
                SetAnimationState(walking: isMoving, running: false, attacking: false);
                break;

            case State.Chase:
                SetAnimationState(walking: false, running: true, attacking: false);
                break;

            case State.Attack:
                SetAnimationState(walking: false, running: false, attacking: true);
                break;

            default:
                SetAnimationState(walking: false, running: false, attacking: false);
                break;
        }
    }

    // Método centralizado para setear los bools del Animator
    private void SetAnimationState(bool walking, bool running, bool attacking)
    {
        animator.SetBool(HashWalking, walking);
        animator.SetBool(HashRunning, running);
        animator.SetBool(HashAttacking, attacking);
    }

    protected override bool DetectTarget(out Vector3 detectedPosition)
    {
        detectedPosition = Vector3.zero;
        if (player == null) return false;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > detectionRange) return false;

        Vector3 dirToPlayer = (player.position - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, dirToPlayer);
        if (angle > fieldOfView / 2f) return false;

        if (!HasLineOfSight()) return false;

        detectedPosition = player.position;
        return true;
    }

    private bool HasLineOfSight()
    {
        Vector3 dir = (player.position - transform.position).normalized;
        if (Physics.Raycast(transform.position + Vector3.up, dir, out RaycastHit hit, detectionRange))
            return hit.collider.CompareTag("Player");
        return false;
    }

    public void UpdateFlee(Transform flareTransform)
    {
        agent.speed = fleeSpeed;
        Vector3 dirAway = (transform.position - flareTransform.position).normalized;
        Vector3 fleeTarget = transform.position + dirAway * 5f;
        if (UnityEngine.AI.NavMesh.SamplePosition(fleeTarget, out UnityEngine.AI.NavMeshHit hit, 5f, UnityEngine.AI.NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    protected override Flare NearLight()
    {
        GameObject[] flares = GameObject.FindGameObjectsWithTag(flareTag);
        Flare nearest = null;
        float minDist = flareDetectionRadius;

        foreach (GameObject flareObj in flares)
        {
            Flare f = flareObj.GetComponent<Flare>();

            // Solo considera la bengala si está encendida
            if (f == null || !f.IsLit) continue;

            float dist = Vector3.Distance(transform.position, flareObj.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = f;
            }
        }
        return nearest;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, losePlayerRange);
        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(transform.position, flareDetectionRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}