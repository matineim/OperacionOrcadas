using UnityEngine;

/// <summary>
/// Colocar en un GameObject vacio en la escena.
/// Lleva la cuenta de los monolitos activados y desbloquea la puerta.
/// </summary>
public class MonolithManager : MonoBehaviour
{
    public static MonolithManager Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    [Header("Configuracion")]
    [SerializeField] private int totalMonoliths = 4;

    [Header("Puerta a desbloquear")]
    [SerializeField] private MonolithDoor door;

    [Header("Efectos globales")]
    [SerializeField] private AudioClip allActivatedSound; // sonido al completar todos

    private int activatedCount = 0;

    public void OnMonolithActivated()
    {
        activatedCount++;
        Debug.Log($"Monolitos activados: {activatedCount}/{totalMonoliths}");

        if (activatedCount >= totalMonoliths)
            AllMonolithsActivated();
    }

    void AllMonolithsActivated()
    {
        Debug.Log("Todos los monolitos activados! Abriendo puerta...");

        if (allActivatedSound != null)
            AudioSource.PlayClipAtPoint(allActivatedSound, Camera.main.transform.position);

        if (door == null)
            Debug.LogWarning("MonolithManager: no hay ninguna MonolithDoor asignada en el Inspector.");

        door?.Unlock();
    }

    public int GetActivatedCount() => activatedCount;
    public int GetTotalMonoliths() => totalMonoliths;
    public bool AllActivated() => activatedCount >= totalMonoliths;
}