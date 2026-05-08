using UnityEngine;

public class MonolithButton : InteractableBase
{
    [Header("Efectos")]
    [SerializeField] private AudioClip activateSound; // asignar en el inspector despues

    private AudioSource audioSource;
    private Monolith monolith;         // monolito padre: maneja visuals + notifica al manager
    private MonolithManager manager;   // fallback si no hay Monolith en el padre

    protected override void Start()
    {
        base.Start();

        promptText = "E - Activar";
        pickupRange = 3f;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        // busca Monolith en el padre directo (el monolito que contiene este boton)
        monolith = GetComponentInParent<Monolith>();

        // fallback por si este boton esta suelto sin Monolith en el padre
        if (monolith == null)
            manager = MonolithManager.Instance;
    }

    // se llama una sola vez cuando el jugador presiona E mirando al boton
    // PickupBase ya garantiza que no se repite (flag done interno)
    protected override void OnInteract()
    {
        if (activateSound != null)
            audioSource.PlayOneShot(activateSound);

        if (monolith != null)
        {
            // delega en Monolith.Activate(): el aplica efectos visuales Y notifica al manager
            // evita doble conteo si el jugador tambien hubiera mantenido E el tiempo suficiente
            monolith.Activate();
        }
        else
        {
            // camino alternativo: no hay Monolith padre, notifica al manager directamente
            manager?.OnMonolithActivated();
            int activados = 1;
            if (manager != null)
                activados = manager.GetActivatedCount();
            Debug.Log($"Monolito activado, {activados}/4 restantes");
        }
    }
}
