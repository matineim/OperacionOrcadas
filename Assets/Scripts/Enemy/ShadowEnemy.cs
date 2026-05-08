using UnityEngine;

public class ShadowEntity : MonoBehaviour
{
    public bool spawnInDark = true;
    public float sanityDrainRate = 1f;

    [Header("Vision del player")]
    [SerializeField] private float lookThreshold = 0.5f;
    [SerializeField] private float raycastDistance = 20f;

    [Header("Duracion")]
    [SerializeField] private float activeTime = 20f;

    private Transform shadowTarget;
    private Camera playerCamera;
    private Health playerHealth;
    private float activeTimer;

    [HideInInspector] public float lastDisperseTime = -Mathf.Infinity;

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            shadowTarget = playerObj.transform;
            playerHealth = shadowTarget.GetComponent<Health>();
            playerCamera = shadowTarget.GetComponentInChildren<Camera>();
        }
    }

    void OnEnable()
    {
        activeTimer = activeTime;
    }

    void Update()
    {
        if (shadowTarget == null) return;

        activeTimer -= Time.deltaTime;
        if (activeTimer <= 0f)
        {
            Disperse();
            return;
        }

        LookAtPlayer();

        Flare flare = NearLight();
        if (flare != null)
        {
            Disperse();
            return;
        }

        bool canSee = CanSeePlayer();
        bool playerLooking = IsPlayerLooking();

        if (canSee && playerLooking)
            DrainSanity();
    }

    public bool IsPlayerLooking()
    {
        if (playerCamera == null) return false;

        Vector3 screenPos = playerCamera.WorldToViewportPoint(transform.position);

        if (screenPos.z < 0) return false;

        bool inCenter = screenPos.x > (0.5f - lookThreshold) && screenPos.x < (0.5f + lookThreshold)
                     && screenPos.y > (0.5f - lookThreshold) && screenPos.y < (0.5f + lookThreshold);

        if (!inCenter) return false;

        Vector3 dirToEnemy = transform.position - playerCamera.transform.position;
        if (Physics.Raycast(playerCamera.transform.position, dirToEnemy, out RaycastHit hit, dirToEnemy.magnitude))
        {
            if (!hit.transform.IsChildOf(transform) && hit.transform != transform)
                return false;
        }
        return true;
    }

    public void DrainSanity()
    {
        if (playerHealth != null)
            playerHealth.DrainSanity(sanityDrainRate * Time.deltaTime);
    }

    public void Disperse()
    {
        lastDisperseTime = Time.time;
        gameObject.SetActive(false);
    }

    private Flare NearLight()
    {
        GameObject[] flares = GameObject.FindGameObjectsWithTag("Light");

        foreach (GameObject flareObj in flares)
        {
            Light flareLight = flareObj.GetComponentInChildren<Light>();
            if (flareLight == null || !flareLight.enabled) continue;

            if (Vector3.Distance(flareLight.transform.position, transform.position) <= flareLight.range)
            {
                Flare f = flareObj.GetComponent<Flare>();
                if (f != null) return f;
            }
        }
        return null;
    }

    private void LookAtPlayer()
    {
        Vector3 direction = shadowTarget.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5f * Time.deltaTime);
    }

    private bool CanSeePlayer()
    {
        Vector3 eyePos = transform.position + Vector3.up * 1.5f;
        Vector3 playerCenter = shadowTarget.position + Vector3.up * 1.0f;
        Vector3 dir = (playerCenter - eyePos).normalized;

        if (Physics.Raycast(eyePos, dir, out RaycastHit hit, raycastDistance))
            return hit.transform == shadowTarget || hit.transform.IsChildOf(shadowTarget);

        return false;
    }

}
