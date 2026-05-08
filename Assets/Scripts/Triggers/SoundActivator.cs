using UnityEngine;

[RequireComponent(typeof(Collider))]
public class SoundActivator : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioClip clip;
    [SerializeField] private Transform soundPosition;

    [Header("Configuracion")]
    [SerializeField] private bool playOnce = true;
    [SerializeField] private Color gizmoColor = new Color(0.5f, 0f, 0.5f, 0.3f);

    private bool played = false;

    void OnTriggerEnter(Collider other)
    {
        if (playOnce && played) return;
        if (!other.CompareTag("Player")) return;

        if (clip == null) return;

        Vector3 pos;
        if (soundPosition != null)
        {
            pos = soundPosition.position;
        }
        else
        {
            pos = transform.position;
        }

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayAtPosition(clip, pos);
        }

        played = true;
    }

    void OnDrawGizmos()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (box == null) return;

        Gizmos.color = gizmoColor;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(box.center, box.size);
    }
}
