using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponAttack : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference attackAction;

    [Header("Ataque")]
    [SerializeField] private float attackCooldown = 0.8f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private LayerMask attackLayer;

    [Header("Animacion del golpe")]
    [SerializeField] private float swingAngle = 50f;
    [SerializeField] private float swingSpeed = 12f;

    private float lastAttackTime = -999f;
    private bool isSwinging;
    private float swingProgress;
    private bool hasWeapon;

    private WeaponHolder weaponHolder;
    private GameObject equippedItem;

    void Start()
    {
        weaponHolder = GetComponent<WeaponHolder>();
    }

    void Update()
    {
        if (weaponHolder != null)
            equippedItem = weaponHolder.GetEquippedItem();
        else
            equippedItem = null;
        hasWeapon = equippedItem != null;

        if (!hasWeapon) return;

        if (!isSwinging)
            equippedItem.transform.localEulerAngles = weaponHolder.GetActiveHoldRotation();

        HandleInput();
        HandleSwingAnimation();
    }

    void HandleInput()
    {
        if (attackAction == null || !attackAction.action.WasPressedThisFrame()) return;

        // Si el slot activo es la bengala (slot 2), encenderla en vez de atacar
        if (weaponHolder.GetActiveSlot() == 2)
        {
            weaponHolder.IgniteFlare();
            return;
        }

        // Slot 1: ataque normal con cooldown
        bool canAttack = Time.time >= lastAttackTime + attackCooldown;
        if (canAttack && !isSwinging)
        {
            lastAttackTime = Time.time;
            isSwinging = true;
            swingProgress = 0f;
            Hit();
        }
    }

    public void Hit()
    {
        Ray ray = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, attackRange, attackLayer))
        {
            Debug.Log($"Golpeaste: {hit.collider.name}");
        }
    }

    void HandleSwingAnimation()
    {
        if (!isSwinging) return;

        swingProgress += Time.deltaTime * swingSpeed;

        float angle;
        if (swingProgress < 1f)
        {
            // Ida - golpe rapido
            angle = Mathf.Sin(swingProgress * Mathf.PI) * swingAngle;
        }
        else
        {
            // Vuelta - regreso suave
            angle = 0f;
            isSwinging = false;
            swingProgress = 0f;
        }

        Vector3 baseRot = weaponHolder.GetActiveHoldRotation();
        Vector3 newRot = baseRot + new Vector3(-angle, 0f, 0f);
        equippedItem.transform.localEulerAngles = newRot;
    }

    public float CooldownProgress()
    {
        float elapsed = Time.time - lastAttackTime;
        return Mathf.Clamp01(elapsed / attackCooldown);
    }

    public bool IsReady() => Time.time >= lastAttackTime + attackCooldown;
}
