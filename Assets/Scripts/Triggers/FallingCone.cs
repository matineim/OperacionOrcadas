using UnityEngine;

// Scrip del Cono
public class FallingCone : MonoBehaviour
{
    [Tooltip("Da�o que hace el cono")]
    public float damage = 50f;

    [Tooltip("Velocidad de caida")]
    public float extraGravity = 20f;

    [Tooltip("Sonido Antes de Caer")] //Un crujido para que el jugador se de cuenta.
    public AudioClip soundBefroFall;

    [Tooltip("Sonido al Impactar")]
    public AudioClip soundOnImpact;

    private Rigidbody rb;
    private bool hasFallen = false;
    private AudioSource audioSource;
    private bool hasHitGround = false; //Para que suene una vez que impacta



    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (soundBefroFall != null)
        {
            audioSource.clip = soundBefroFall;
            audioSource.loop = true;
            audioSource.spatialBlend = 3f;   // 1 = 100% 3D espacial
            audioSource.maxDistance = 30f;   // A partir de esta distancia no se escucha nada
            audioSource.minDistance = 10f;    // Hasta esta distancia suena al volumen máximo
            audioSource.rolloffMode = AudioRolloffMode.Linear; // Fade gradual entre min y max
            audioSource.Play();
        }
    }

    void Update()
    {
        // Velocidad de caida
        if (hasFallen && !hasHitGround)
        {
            rb.AddForce(Vector3.down * extraGravity, ForceMode.Acceleration);
        }
    }


    public void Fall()
    {
        if (hasFallen) return;
        hasFallen = true;
        rb.isKinematic = false;
    }


    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && !hasHitGround)
        {
            Health health = collision.gameObject.GetComponent<Health>();
            if (health != null)
                health.TakeDamage(damage);
        }

        if (!hasHitGround)
        {
            hasHitGround = true;

            audioSource.loop = false;
            audioSource.Stop();

            if (soundOnImpact != null)
                audioSource.PlayOneShot(soundOnImpact);
        }
    }

}

