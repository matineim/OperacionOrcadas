using UnityEngine;
using UnityEngine.InputSystem;

public class FlareInventory : MonoBehaviour
{
    public static FlareInventory Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    [Header("Configuracion")]
    [SerializeField] private GameObject flarePrefab;
    [SerializeField] private float throwForce = 30f;
    [SerializeField] private int maxFlares = 10;
    [SerializeField] private int startFlares = 0;

    [Header("Input")]
    [SerializeField] private InputActionReference throwAction;

    private int currentFlares;
    private WeaponHolder weaponHolder;

    void Start()
    {
        currentFlares = startFlares;
        weaponHolder = GetComponent<WeaponHolder>();

        if (PlayerState.initialized)
            currentFlares = PlayerState.flareCount;

        if (currentFlares > 0)
            weaponHolder?.EquipFlareVisual();
    }

    void Update()
    {
        if (weaponHolder != null && weaponHolder.GetActiveSlot() != 2) return;

        if (throwAction == null) return;
        bool pressed = throwAction.action.WasPressedThisFrame();

        if (pressed) ThrowFlare();
    }

    public void ThrowFlare()
    {
        if (currentFlares <= 0) return;

        Vector3 velocity = transform.forward * throwForce + transform.up * 2f;

        GameObject flareObj = weaponHolder?.ReleaseHeldFlare();

        if (flareObj != null)
        {
            Flare flare = flareObj.GetComponent<Flare>();
            if (flare != null)
            {
                flare.Release(velocity);
                if (!flare.IsLit) flare.Activate();
            }
        }
        else if (flarePrefab != null)
        {
            Vector3 spawnPos = transform.position + transform.forward * 0.5f;
            flareObj = Instantiate(flarePrefab, spawnPos, transform.rotation);

            Rigidbody rb = flareObj.GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = velocity;

            Flare flare = flareObj.GetComponent<Flare>();
            if (flare != null) flare.Activate();
        }

        currentFlares--;

        if (currentFlares <= 0)
            weaponHolder?.SwitchToSlot(1);
        else
            weaponHolder?.EquipFlareVisual();
    }

    public void PickUpWorldFlare(GameObject worldFlare)
    {
        if (currentFlares >= maxFlares) return;

        currentFlares++;
        weaponHolder?.EquipWorldFlare(worldFlare);
    }

    public int GetCurrentFlares() => currentFlares;

    public void AddFlares(int amount)
    {
        bool teniaCero = currentFlares == 0;
        currentFlares = Mathf.Min(currentFlares + amount, maxFlares);
        if (teniaCero && currentFlares > 0)
            weaponHolder?.EquipFlareVisual();
    }

}
