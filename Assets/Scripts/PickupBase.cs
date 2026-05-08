using UnityEngine;
using UnityEngine.InputSystem;

public abstract class InteractableBase : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] protected float pickupRange = 2.5f;
    [SerializeField] protected string promptText = "E - Recoger";

    [Header("Input")]
    [SerializeField] private InputActionReference interactAction;

    protected Transform cam;
    private bool playerLooking;
    private bool done;

    private GUIStyle promptStyle;
    private bool styleReady;

    protected virtual void Start()
    {
        cam = Camera.main.transform;
    }

    protected virtual void Update()
    {
        if (done) { playerLooking = false; return; }

        if (cam == null) cam = Camera.main.transform;

        CheckPlayerLooking();

        if (interactAction == null) return;
        bool pressed = interactAction.action.WasPressedThisFrame();

        if (playerLooking && pressed)
        {
            done = true;
            OnInteract();
        }
    }

    void CheckPlayerLooking()
    {
        playerLooking = false;
        Ray ray = new Ray(cam.position, cam.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, pickupRange))
            if (hit.collider.gameObject == gameObject || hit.collider.transform.IsChildOf(transform))
                playerLooking = true;
    }

    protected abstract void OnInteract();

    public bool IsPlayerLooking() => playerLooking;
    public string GetPromptText() => promptText;

    public void ResetInteraction()
    {
        done = false;
    }

    public InputActionReference GetInteractAction() => interactAction;

    public void SetInteractAction(InputActionReference action)
    {
        interactAction = action;
    }

    void OnGUI()
    {
        if (done || !playerLooking) return;

        if (!styleReady)
        {
            promptStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            promptStyle.normal.textColor = Color.white;
            styleReady = true;
        }

        float w = 300f, h = 40f;
        float x = (Screen.width - w) / 2f;
        float y = Screen.height * 0.65f;

        GUI.color = new Color(0, 0, 0, 0.6f);
        GUI.Label(new Rect(x + 1, y + 1, w, h), promptText, promptStyle);
        GUI.color = Color.white;
        GUI.Label(new Rect(x, y, w, h), promptText, promptStyle);
    }
}
