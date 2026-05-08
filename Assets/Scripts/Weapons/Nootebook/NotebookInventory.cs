using UnityEngine;
using UnityEngine.InputSystem;

public class NotebookInventory : MonoBehaviour
{
    public static NotebookInventory Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    [Header("Input")]
    [SerializeField] private InputActionReference openAction;

    private bool hasNotebook = false;
    private WeaponHolder weaponHolder;
    private NotebookUI ui;

    void Start()
    {
        weaponHolder = GetComponent<WeaponHolder>();
        ui = NotebookUI.Instance;

        if (PlayerState.initialized && PlayerState.hasNotebook)
            AddNotebook();
    }

    public void AddNotebook()
    {
        hasNotebook = true;
        PlayerState.hasNotebook = true;
        PlayerState.initialized = true;
        weaponHolder?.EquipNotebookVisual();
    }

    public bool HasNotebook() => hasNotebook;

    void Update()
    {
        if (!hasNotebook) return;
        if (weaponHolder == null || weaponHolder.GetActiveSlot() != 3) return;

        if (openAction == null) return;
        bool pressed = openAction.action.WasPressedThisFrame();

        if (pressed) ui?.Open();
    }
}
