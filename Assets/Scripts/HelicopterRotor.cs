using UnityEngine;

public class HelicopterRotor : MonoBehaviour
{
    public float rotationSpeed = 1000f;
    public float deceleration = 200f;

    [SerializeField] private AudioClip helicopterLoopClip;
    [SerializeField][Range(0f, 2f)] private float helicopterVolume = 0.5f;

    private AudioSource helicopterAudio;
    private float currentSpeed;

    private void Start()
    {
        currentSpeed = rotationSpeed;

        // Crear y configurar el AudioSource en runtime
        helicopterAudio = gameObject.AddComponent<AudioSource>();
        helicopterAudio.clip = helicopterLoopClip;
        helicopterAudio.loop = true;
        helicopterAudio.volume = helicopterVolume;
        helicopterAudio.spatialBlend = 1f; // 1 = 3D, 0 = 2D
        helicopterAudio.Play();
    }

    private void Update()
    {
        if (currentSpeed > 0f)
        {
            currentSpeed -= deceleration * Time.deltaTime;
            currentSpeed = Mathf.Max(currentSpeed, 0f);
            transform.Rotate(Vector3.up * currentSpeed * Time.deltaTime);

            // El pitch baja junto con la velocidad del rotor
            helicopterAudio.pitch = Mathf.Clamp(currentSpeed / rotationSpeed, 0.1f, 1f);
        }
        else
        {
            // Cuando el rotor para, detener el audio
            if (helicopterAudio.isPlaying)
                helicopterAudio.Stop();
        }
    }
}