using UnityEngine;
using System;

/// <summary>
/// Agregar a cualquier GameObject que pueda recibir da�o (enemigos, jugador).
/// </summary>
public class Health : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("Sanidad")]
    [SerializeField] private float maxSanity = 100f;
    private float currentSanity;

    [Header("Restauracion de sanidad")]
    [SerializeField] private float sanityRecoverRate = 5f;

    [Header("Drenaje por oscuridad")]
    [SerializeField] private float darknessDrainRate = 2f;

    private float pendingSanityDrain;

    [Header("Audio de sanidad baja")]
    [SerializeField] private AudioClip lowSanityClip;
    [SerializeField] private float lowSanityThreshold = 0.5f;
    [SerializeField][Range(0f, 2f)] private float lowSanityVolume = 0.6f;
    [SerializeField] private float lowSanityMinPitch = 1f;
    [SerializeField] private float lowSanityMaxPitch = 2f;
    private AudioSource sanityAudio;

    public event Action OnDeath;
    public event Action OnInsanity;

    void Start()
    {
        currentHealth = maxHealth;
        currentSanity = maxSanity;

        if (lowSanityClip != null)
        {
            sanityAudio = gameObject.AddComponent<AudioSource>();
            sanityAudio.clip = lowSanityClip;
            sanityAudio.loop = true;
            sanityAudio.playOnAwake = false;
            sanityAudio.volume = 0f;
        }

        OnDeath += () =>
        {
            if (GameManager.instance != null)
                GameManager.instance.TriggerGameOver();
        };
    }

    void Update()
    {
        float previousSanity = currentSanity;

        if (IsNearLight())
        {
            pendingSanityDrain = 0f;
            if (currentSanity < maxSanity)
            {
                currentSanity = Mathf.Min(currentSanity + sanityRecoverRate * Time.deltaTime, maxSanity);
            }
        }
        else
        {
            pendingSanityDrain = Mathf.Max(pendingSanityDrain, darknessDrainRate * Time.deltaTime);
        }

        ApplySanityDrain();

        if (currentSanity != previousSanity)
        {
            string direction = currentSanity > previousSanity ? "subio" : "bajo";
            Debug.Log($"Sanidad {direction}: {currentSanity}/{maxSanity}");
        }

        UpdateSanityAudio();
    }

    private void UpdateSanityAudio()
    {
        if (sanityAudio == null) return;

        float sanityPercent = GetSanityPercent();

        if (sanityPercent < lowSanityThreshold)
        {
            float severity = 1f - (sanityPercent / lowSanityThreshold);
            float targetVol = severity * lowSanityVolume;
            float targetPitch = Mathf.Lerp(lowSanityMinPitch, lowSanityMaxPitch, severity);
            sanityAudio.volume = Mathf.Lerp(sanityAudio.volume, targetVol, Time.deltaTime * 3f);
            sanityAudio.pitch = Mathf.Lerp(sanityAudio.pitch, targetPitch, Time.deltaTime * 3f);

            if (!sanityAudio.isPlaying)
                sanityAudio.Play();
        }
        else
        {
            sanityAudio.volume = Mathf.Lerp(sanityAudio.volume, 0f, Time.deltaTime * 3f);
            sanityAudio.pitch = Mathf.Lerp(sanityAudio.pitch, lowSanityMinPitch, Time.deltaTime * 3f);

            if (sanityAudio.isPlaying && sanityAudio.volume < 0.01f)
                sanityAudio.Stop();
        }
    }

    public void TakeDamage(float amount)
    {
        if (currentHealth <= 0f) return; //muerto

        currentHealth -= amount;
        Debug.Log($"{gameObject.name} recibio {amount} de daño. Vida: {currentHealth}/{maxHealth}");

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            OnDeath?.Invoke();
        }
    }

    public void DrainSanity(float amount)
    {
        pendingSanityDrain = Mathf.Max(pendingSanityDrain, amount);
    }

    private void ApplySanityDrain()
    {
        if (pendingSanityDrain <= 0f || currentSanity <= 0f)
        {
            pendingSanityDrain = 0f;
            return;
        }

        currentSanity -= pendingSanityDrain;

        if (currentSanity <= 0f)
        {
            currentSanity = 0f;
            OnInsanity?.Invoke();
        }

        pendingSanityDrain = 0f;
    }

    public float GetHealthPercent() => currentHealth / maxHealth;
    public float GetCurrentHealth() => currentHealth;
    public float GetMaxHealth() => maxHealth;

    public float GetSanityPercent() => currentSanity / maxSanity;
    public float GetCurrentSanity() => currentSanity;
    public float GetMaxSanity() => maxSanity;

    private bool IsNearLight()
    {
        if (WeaponHolder.Instance != null && WeaponHolder.Instance.IsFlareIgnited())
            return true;

        GameObject[] flares = GameObject.FindGameObjectsWithTag("Light");

        foreach (GameObject flareObj in flares)
        {
            Light flareLight = flareObj.GetComponentInChildren<Light>();
            if (flareLight == null || !flareLight.enabled) continue;

            if (Vector3.Distance(flareLight.transform.position, transform.position) <= flareLight.range)
                return true;
        }
        return false;
    }
}