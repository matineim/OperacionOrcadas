using UnityEngine;


//Activador del ConeTrap
public class ConeTrigger : MonoBehaviour
{
    [Tooltip("Arrastrá acá el cono desde la jerarquía")]
    public FallingCone cone;

    private bool activated = false;
    private BoxCollider boxCollider;

    void Start()
    {
        boxCollider = GetComponent<BoxCollider>();
    }

    void Update()
    {
        if (activated) return; // Si ya se activó, no sigue chequeando

        // Vemos manualmente si el Player esta dentro del collider
        Collider[] hits = Physics.OverlapBox(
            transform.position + boxCollider.center,
            boxCollider.size / 2,
            transform.rotation
        );

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                activated = true;
                cone.Fall(); // Hace caer el cono
                break;
            }
        }
    }

    // Es el color del collider
    void OnDrawGizmos()
    {
        if (boxCollider == null) boxCollider = GetComponent<BoxCollider>();
        if (boxCollider == null) return;

        Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(boxCollider.center, boxCollider.size);
    }
}
