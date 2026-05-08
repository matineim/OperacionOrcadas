using UnityEngine;

// Trigger que activa al ShadowEnemy cuando el player pasa por el area.
// Cada vez que el player entre, reactiva al enemigo (respetando el cooldown de dispersion).
// Requiere: BoxCollider con Is Trigger activado en el mismo GameObject.

public class ShadowTrigger : MonoBehaviour
{
    [Tooltip("GameObject del ShadowEnemy")]
    public GameObject shadowEnemy;

    [Tooltip("Posiciones donde puede aparecer el enemigo. Si esta vacio, aparece donde ya esta")]
    public Transform[] spawnPoints;

    [Tooltip("Segundos de cooldown despues de dispersarse antes de poder reactivarse")]
    public float reactivateCooldown = 5f;

    [SerializeField] private Color gizmoColor = new Color(0.5f, 0f, 0.5f, 0.3f);

    private ShadowEntity shadowScript;

    void Start()
    {
        // Cachear referencia al script del enemigo
        if (shadowEnemy != null)
            shadowScript = shadowEnemy.GetComponent<ShadowEntity>();
    }

    // Se ejecuta mientras el player esta dentro del collider trigger
    void OnTriggerStay(Collider other)
    {
        if (shadowEnemy == null) return;

        // Si ya esta activo no hace falta reactivarlo
        if (shadowEnemy.activeSelf) return;

        // Respetar cooldown de dispersion
        if (shadowScript != null && Time.time - shadowScript.lastDisperseTime < reactivateCooldown)
            return;

        // Solo reactivar si es el player
        if (other.CompareTag("Player"))
        {
            // Si hay spawn points, mover al enemigo a uno aleatorio antes de activarlo
            if (spawnPoints != null && spawnPoints.Length > 0)
            {
                Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
                shadowEnemy.transform.position = point.position;
                shadowEnemy.transform.rotation = point.rotation;
            }

            Debug.Log("ShadowTrigger: Player detectado, activando ShadowEnemy");
            shadowEnemy.SetActive(true);
        }
    }

    // Gizmo para visualizar el area del trigger en el editor
    void OnDrawGizmos()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (box == null) return;

        Gizmos.color = gizmoColor;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(box.center, box.size);
    }
}
