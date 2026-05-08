using UnityEngine;
[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Renderer))]
public class PlataformaTrampa : MonoBehaviour
{ 

    [Header("Tiempos")]
    public float glowDuration = 1f;   // Duraci�n del brillo
    public float waitDuration = 1f;   // Espera antes de caer
    public float respawnDelay = 1f;  // Tiempo hasta reaparecer

    [Header("Brillo")]
    public Color glowColor = Color.red;
    public float glowIntensity = 5f;

    private Renderer rend;
    private Collider col;
    private Rigidbody rb;

    private Color emisionBase;
    private bool activada = false;
    private float timer = 0f;

    private Vector3 posicionOriginal;
    private Quaternion rotacionOriginal;

    private enum Fase { Inactiva, Glow, Espera, Cayendo, Invisible }
    private Fase faseActual = Fase.Inactiva;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        col = GetComponent<Collider>();
        rb = GetComponent<Rigidbody>();

        // Crea una copia del material exclusiva para esta plataforma
        rend.material = new Material(rend.sharedMaterial);

        posicionOriginal = transform.position;
        rotacionOriginal = transform.rotation;

        emisionBase = Color.black;
        rend.material.EnableKeyword("_EMISSION");
        rend.material.SetColor("_EmissionColor", emisionBase);

        rb.isKinematic = true;
    }


    void OnCollisionEnter(Collision colision)
    {
        if (!activada && colision.gameObject.CompareTag("Player"))
        {
            activada = true;
            timer = 0f;
            faseActual = Fase.Glow;
            SetEmision(glowColor * glowIntensity);
        }
    }

    void Update()
    {
        if (!activada) return;

        timer += Time.deltaTime;

        switch (faseActual)
        {
            case Fase.Glow:
                // Pulso de brillo para que sea más notorio
                float pulso = Mathf.Abs(Mathf.Sin(timer * 8f));
                SetEmision(glowColor * glowIntensity * pulso);

                if (timer >= glowDuration)
                {
                    SetEmision(emisionBase);
                    faseActual = Fase.Espera;
                    timer = 0f;
                }
                break;

            case Fase.Espera:
                if (timer >= waitDuration)
                {
                    // Suelta la física: la plataforma cae
                    rb.isKinematic = false;
                    faseActual = Fase.Cayendo;
                    timer = 0f;
                }
                break;

            case Fase.Cayendo:
                if (timer >= respawnDelay)
                {
                    Respawn();
                }
                break;
        }
    }
    void Respawn()
    {
        // Vuelve a su posición original y congela la física
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        transform.position = posicionOriginal;
        transform.rotation = rotacionOriginal;

        SetEmision(emisionBase);
        activada = false;
        faseActual = Fase.Inactiva;
        timer = 0f;
    }

    void SetEmision(Color color)
    {
        rend.material.SetColor("_EmissionColor", color);
    }
}

