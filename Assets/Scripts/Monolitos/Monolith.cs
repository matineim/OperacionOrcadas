using UnityEngine;

public class Monolith : InteractableBase
{
    [Header("Activacion")]
    [SerializeField] private float activationTime = 2.5f;

    [Header("Luz al activarse")]
    [SerializeField] private Color inactiveColor = new Color(0.1f, 0.1f, 0.2f);
    [SerializeField] private Color activeColor = new Color(0.4f, 0.0f, 0.8f);
    [SerializeField] private float lightIntensity = 3f;
    [SerializeField] private float lightRadius = 4f;

    [Header("Efectos")]
    [SerializeField] private AudioClip activateSound;
    [SerializeField] private AudioClip chargingSound;

    private float progress = 0f;
    private bool activated = false;
    private Renderer rend;
    private Light monolithLight;
    private AudioSource audioSource;

    private MonolithManager manager;

    public static Monolith CurrentTarget;
    public bool isActivated => activated;

    protected override void Start()
    {
        base.Start();
        promptText = "E - Activar Monolito";

        rend = GetComponent<Renderer>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        manager = MonolithManager.Instance;

        GameObject lightObj = new GameObject("MonolithLight");
        lightObj.transform.SetParent(transform);
        lightObj.transform.localPosition = Vector3.zero;
        monolithLight = lightObj.AddComponent<Light>();
        monolithLight.type = LightType.Point;
        monolithLight.range = lightRadius;
        monolithLight.intensity = 0.3f;
        monolithLight.color = inactiveColor;

        if (rend != null)
            rend.material.color = inactiveColor;
    }

    protected override void Update()
    {
        if (activated) return;

        bool playerLooking = IsPlayerLooking();

        if (playerLooking)
        {
            progress += Time.deltaTime / activationTime;
            progress = Mathf.Clamp01(progress);
            CurrentTarget = this;

            if (chargingSound != null && !audioSource.isPlaying)
                audioSource.PlayOneShot(chargingSound);

            float pulse = 0.3f + Mathf.Sin(Time.time * 6f) * 0.2f;
            monolithLight.intensity = pulse * (1f + progress * 3f);

            if (rend != null)
                rend.material.color = Color.Lerp(inactiveColor, activeColor, progress);

            if (progress >= 1f) Activate();
        }
        else
        {
            progress = Mathf.Max(0f, progress - Time.deltaTime / activationTime * 0.5f);

            if (CurrentTarget == this) CurrentTarget = null;

            monolithLight.intensity = 0.3f + Mathf.Sin(Time.time * 1.5f) * 0.1f;

            if (rend != null)
                rend.material.color = Color.Lerp(inactiveColor, activeColor, progress);
        }

        base.Update();
    }

    protected override void OnInteract()
    {
        Activate();
    }

    public void Activate()
    {
        if (activated) return;
        activated = true;
        CurrentTarget = null;
        progress = 1f;

        monolithLight.intensity = lightIntensity;
        monolithLight.color = activeColor;

        if (rend != null)
            rend.material.color = activeColor;

        if (activateSound != null)
            AudioSource.PlayClipAtPoint(activateSound, transform.position);

        manager?.OnMonolithActivated();
    }

    public float GetProgress() => progress;

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.5f, 0f, 1f, 0.3f);
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
}
