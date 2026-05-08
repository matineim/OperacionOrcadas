using UnityEngine;

public class EnemyActivator : MonoBehaviour
{
    [SerializeField] private GameObject[] enemies;
    private BoxCollider boxCollider;

    private bool activated;

    void OnTriggerEnter(Collider other)
    {
        if (activated) return;
        if (!other.CompareTag("Player")) return;

        activated = true;

        foreach (GameObject enemy in enemies)
        {
            if (enemy != null)
                enemy.SetActive(true);
        }
    }
    void OnDrawGizmos()
    {
        if (boxCollider == null) boxCollider = GetComponent<BoxCollider>();
        if (boxCollider == null) return;

        Gizmos.color = new Color(2f, 0.5f, 2f, 5f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(boxCollider.center, boxCollider.size);
    }
}
