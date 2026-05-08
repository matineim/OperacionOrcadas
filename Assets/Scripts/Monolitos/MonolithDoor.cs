using UnityEngine;
using System.Collections;

/// <summary>
/// Colocar en la puerta final del laberinto.
/// Se abre con animacion de rotacion lenta al activar todos los monolitos.
/// El fin de juego lo maneja el objeto ActivadorFinal separado.
/// </summary>
public class MonolithDoor : MonoBehaviour
{
    [Header("Animacion de apertura")]
    [SerializeField] private float openAngle = 90f;      // grados que rota al abrirse
    [SerializeField] private float openDuration = 4f;    // segundos que tarda en abrirse (mas alto = mas lento)
    [SerializeField] private Vector3 rotationAxis = Vector3.up; // eje de rotacion

    [Header("Efectos")]
    [SerializeField] private AudioClip openSound;

    private bool unlocked = false;
    private bool open = false;

    public bool IsOpen => open;

    public void Unlock()
    {
        if (unlocked) return;
        unlocked = true;
        StartCoroutine(OpenSequence());
    }

    IEnumerator OpenSequence()
    {
        // pausa dramatica antes de abrirse
        yield return new WaitForSeconds(0.8f);

        if (openSound != null)
            AudioSource.PlayClipAtPoint(openSound, transform.position);

        yield return StartCoroutine(AnimateOpen());

        open = true;
        Debug.Log("Puerta abierta.");
    }

    IEnumerator AnimateOpen()
    {
        Quaternion startRot = transform.rotation;
        Quaternion endRot = startRot * Quaternion.AngleAxis(openAngle, rotationAxis);

        float timer = 0f;
        while (timer < openDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, timer / openDuration);
            transform.rotation = Quaternion.Lerp(startRot, endRot, t);
            yield return null;
        }

        transform.rotation = endRot;
    }
}
