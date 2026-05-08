using UnityEngine;

public class Flare : MonoBehaviour
{
    [Header("Luz")]
    [SerializeField] private float lightRadius = 12f;
    [SerializeField] private float lightIntensity = 8f;
    [SerializeField] private Color lightColor = new Color(1f, 0.5f, 0.1f);
    [SerializeField] private Transform lightAnchor;

    [Header("Duracion")]
    [SerializeField] private float duration = 60f;
    [SerializeField] private float fadeOutTime = 5f;

    [Header("Audio")]
    [SerializeField] private AudioClip flareLoopClip;
    [SerializeField][Range(0f, 2f)] private float flareVolume = 0.5f;
    private AudioSource flareAudio;

    private Light flareLight;
    private ParticleSystem smoke;
    private float timer;
    private bool isActive;
    private bool heldInHand;

    public bool IsLit => isActive;

    void Update()
    {
        if (!isActive) return;

        timer -= Time.deltaTime;

        if (timer <= fadeOutTime)
        {
            float t = Mathf.Max(0f, timer / fadeOutTime);
            flareLight.intensity = lightIntensity * t;
        }

        if (timer <= 0f)
        {
            flareLight.enabled = false;
            if (smoke != null) smoke.Stop();
            if (flareAudio != null) flareAudio.Stop();
            isActive = false;

            if (heldInHand)
            {
                WeaponHolder holder = GetComponentInParent<WeaponHolder>();
                if (holder != null)
                    holder.OnHeldFlareExpired();
            }

            Destroy(gameObject, 1f);
            return;
        }
    }

    public void Activate()
    {
        isActive = true;
        timer = duration;

        flareLight = GetComponentInChildren<Light>();
        if (flareLight == null)
        {
            GameObject lightObj = new GameObject("FlareLight");
            Transform flareTip = lightAnchor != null ? lightAnchor : transform;
            lightObj.transform.SetParent(flareTip);
            lightObj.transform.localPosition = Vector3.zero;
            flareLight = lightObj.AddComponent<Light>();
        }

        flareLight.type = LightType.Point;
        flareLight.range = lightRadius;
        flareLight.intensity = lightIntensity;
        flareLight.color = lightColor;
        flareLight.enabled = true;

        smoke = GetComponentInChildren<ParticleSystem>();
        if (smoke != null) smoke.Play();

        if (flareLoopClip != null)
        {
            flareAudio = gameObject.AddComponent<AudioSource>();
            flareAudio.clip = flareLoopClip;
            flareAudio.loop = true;
            flareAudio.volume = flareVolume;
            flareAudio.spatialBlend = 1f;
            flareAudio.Play();
        }
    }

    public void PickUp(Transform parent, Vector3 localPos, Vector3 localRot)
    {
        heldInHand = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) { rb.isKinematic = true; rb.detectCollisions = false; }

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        FlarePickup pickup = GetComponent<FlarePickup>();
        if (pickup != null) pickup.enabled = false;

        transform.SetParent(parent);
        transform.localPosition = localPos;
        transform.localEulerAngles = localRot;
    }

    public void Release(Vector3 velocity)
    {
        heldInHand = false;
        transform.SetParent(null);

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.detectCollisions = true;
            rb.linearVelocity = velocity;
        }

        FlarePickup pickup = GetComponent<FlarePickup>();
        if (pickup != null)
        {
            pickup.enabled = true;
            pickup.ResetInteraction();
        }
    }

    void OnCollisionEnter(Collision col)
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.linearVelocity *= 0.3f;
    }

}
