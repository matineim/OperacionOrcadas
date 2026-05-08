using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioClip ambientTrack;
    [Range(0f, 1f)] public float ambientVolume = 0.3f;
    public static AudioManager instance;

    private AudioSource ambientSource;
    private AudioSource sfxSource;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        ambientSource = gameObject.AddComponent<AudioSource>();
        ambientSource.loop = true;

        sfxSource = gameObject.AddComponent<AudioSource>();

        if (ambientTrack != null)
        {
            PlayAmbient(ambientTrack);
        }
    }

    public void PlayAmbient(AudioClip clip)
    {
        ambientSource.clip = clip;
        ambientSource.volume = ambientVolume;
        ambientSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip);
    }

    public void PlayAtPosition(AudioClip clip, Vector3 pos)
    {
        if (clip != null)
            AudioSource.PlayClipAtPoint(clip, pos);
    }

    public void StopAll()
    {
        ambientSource.Stop();
        sfxSource.Stop();
    }
}
