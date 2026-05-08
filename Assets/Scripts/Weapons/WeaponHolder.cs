using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponHolder : MonoBehaviour
{
    public static WeaponHolder Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    [Header("Pico en mano")]
    [SerializeField] private GameObject pickaxePrefab;
    [SerializeField] private Vector3 pickaxeHoldPosition = new Vector3(0.4f, -0.3f, 0.6f);
    [SerializeField] private Vector3 pickaxeHoldRotation = new Vector3(0f, 0f, -30f);

    [Header("Bengala en mano")]
    [SerializeField] private GameObject flareInHandPrefab;
    [SerializeField] private Vector3 flareHoldPosition = new Vector3(0.3f, -0.3f, 0.6f);
    [SerializeField] private Vector3 flareHoldRotation = new Vector3(0f, 0f, 0f);

    [Header("Cuaderno en mano")]
    [SerializeField] private GameObject notebookInHandPrefab;
    [SerializeField] private Vector3 notebookHoldPosition = new Vector3(0.2f, -0.25f, 0.5f);
    [SerializeField] private Vector3 notebookHoldRotation = new Vector3(15f, -10f, 0f);

    [Header("Input")]
    [SerializeField] private InputActionReference slot1Action;
    [SerializeField] private InputActionReference slot2Action;
    [SerializeField] private InputActionReference slot3Action;
    [SerializeField] private InputActionReference moveAction;

    private GameObject slot1Item;
    private GameObject slot2Visual;
    private GameObject slot3Visual;
    private int activeSlot = 0;

    private float bobTimer;
    private Vector3 basePos;
    private bool basePosSet;

    void Update()
    {
        HandleSlotSwitch();
        HandleBobbing();
    }

    public void HandleSlotSwitch()
    {
        if (slot1Action != null && slot1Action.action.WasPressedThisFrame()) SwitchToSlot(1);
        if (slot2Action != null && slot2Action.action.WasPressedThisFrame()) SwitchToSlot(2);
        if (slot3Action != null && slot3Action.action.WasPressedThisFrame()) SwitchToSlot(3);
    }

    public void SwitchToSlot(int slot)
    {
        activeSlot = slot;
        basePosSet = false;

        if (slot1Item != null) slot1Item.SetActive(activeSlot == 1);
        if (slot2Visual != null) slot2Visual.SetActive(activeSlot == 2);
        if (slot3Visual != null) slot3Visual.SetActive(activeSlot == 3);
    }

    public void EquipItem(GameObject item)
    {
        if (slot1Item != null) slot1Item.SetActive(false);

        Vector3 originalScale = item.transform.localScale;
        slot1Item = item;

        Rigidbody rb = item.GetComponent<Rigidbody>();
        if (rb != null) { rb.isKinematic = true; rb.detectCollisions = false; }

        Collider col = item.GetComponent<Collider>();
        if (col != null) col.enabled = false;

        item.transform.SetParent(transform);
        item.transform.localPosition = pickaxeHoldPosition;
        item.transform.localEulerAngles = pickaxeHoldRotation;
        item.transform.localScale = originalScale;

        SwitchToSlot(1);
    }

    public void EquipFlareVisual()
    {
        if (slot2Visual != null) { SwitchToSlot(2); return; }
        if (flareInHandPrefab == null) return;

        slot2Visual = Instantiate(flareInHandPrefab, transform);
        slot2Visual.transform.localPosition = flareHoldPosition;
        slot2Visual.transform.localEulerAngles = flareHoldRotation;

        Rigidbody rb = slot2Visual.GetComponent<Rigidbody>();
        if (rb != null) { rb.isKinematic = true; rb.detectCollisions = false; }

        Collider col = slot2Visual.GetComponent<Collider>();
        if (col != null) col.enabled = false;

        var pickup = slot2Visual.GetComponent<FlarePickup>();
        if (pickup != null) pickup.enabled = false;

        SwitchToSlot(2);
    }

    public void EquipWorldFlare(GameObject worldFlare)
    {
        if (slot2Visual != null)
            Destroy(slot2Visual);

        slot2Visual = worldFlare;

        Flare flare = worldFlare.GetComponent<Flare>();
        if (flare != null)
            flare.PickUp(transform, flareHoldPosition, flareHoldRotation);

        SwitchToSlot(2);
    }

    public GameObject ReleaseHeldFlare()
    {
        if (slot2Visual == null) return null;

        GameObject flareObj = slot2Visual;
        slot2Visual = null;
        return flareObj;
    }

    public void EquipNotebookVisual()
    {
        if (slot3Visual != null) { SwitchToSlot(3); return; }
        if (notebookInHandPrefab == null) return;

        slot3Visual = Instantiate(notebookInHandPrefab, transform);
        slot3Visual.transform.localPosition = notebookHoldPosition;
        slot3Visual.transform.localEulerAngles = notebookHoldRotation;

        Collider col = slot3Visual.GetComponent<Collider>();
        if (col != null) col.enabled = false;

        SwitchToSlot(3);
    }

    public void IgniteFlare()
    {
        if (slot2Visual == null) return;

        Flare flare = slot2Visual.GetComponent<Flare>();
        if (flare == null || flare.IsLit) return;

        flare.Activate();
    }

    public GameObject GetEquippedItem()
    {
        if (activeSlot == 1) return slot1Item;
        if (activeSlot == 2) return slot2Visual;
        if (activeSlot == 3) return slot3Visual;
        return null;
    }

    public int GetActiveSlot() => activeSlot;
    public bool HasPickaxe() => slot1Item != null;

    public bool IsFlareIgnited()
    {
        if (slot2Visual == null) return false;
        Flare flare = slot2Visual.GetComponent<Flare>();
        return flare != null && flare.IsLit;
    }

    public void OnHeldFlareExpired()
    {
        slot2Visual = null;

        FlareInventory inventory = GetComponent<FlareInventory>();
        if (inventory != null && inventory.GetCurrentFlares() > 1)
            EquipFlareVisual();
        else
            SwitchToSlot(1);
    }

    public Vector3 GetActiveHoldRotation()
    {
        if (activeSlot == 1) return pickaxeHoldRotation;
        if (activeSlot == 2) return flareHoldRotation;
        if (activeSlot == 3) return notebookHoldRotation;
        return Vector3.zero;
    }

    void HandleBobbing()
    {
        GameObject current = null;
        if (activeSlot == 1) current = slot1Item;
        else if (activeSlot == 2) current = slot2Visual;
        else if (activeSlot == 3) current = slot3Visual;
        if (current == null) return;

        if (!basePosSet) { basePos = current.transform.localPosition; basePosSet = true; }

        bool moving = moveAction != null && moveAction.action.ReadValue<Vector2>().sqrMagnitude > 0.01f;

        if (moving)
        {
            bobTimer += Time.deltaTime * 6f;
            current.transform.localPosition = basePos +
                new Vector3(Mathf.Sin(bobTimer * 0.5f) * 0.008f,
                            Mathf.Sin(bobTimer) * 0.015f, 0);
        }
        else
        {
            current.transform.localPosition = Vector3.Lerp(
                current.transform.localPosition, basePos, Time.deltaTime * 5f);
            bobTimer = 0;
        }
    }
}
