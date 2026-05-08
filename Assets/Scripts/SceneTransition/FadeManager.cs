using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

public class FadeManager : MonoBehaviour
{
    public static FadeManager Instance;

    [SerializeField] private UnityEngine.UI.Image fadeImage;
    [SerializeField] private float fadeDuration = 1f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 0f;
            fadeImage.color = c;
        }
    }

    public void FadeOut(Action onComplete = null)
    {
        StartCoroutine(Fade(0f, 1f, onComplete));
    }

    public void FadeIn(Action onComplete = null)
    {
        StartCoroutine(Fade(1f, 0f, onComplete));
    }

    IEnumerator Fade(float from, float to, Action onComplete)
    {
        if (fadeImage == null) { onComplete?.Invoke(); yield break; }

        fadeImage.raycastTarget = true;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            float alpha = Mathf.Lerp(from, to, timer / fadeDuration);
            Color c = fadeImage.color;
            c.a = alpha;
            fadeImage.color = c;
            yield return null;
        }

        Color final_ = fadeImage.color;
        final_.a = to;
        fadeImage.color = final_;

        if (to == 0f)
            fadeImage.raycastTarget = false;

        onComplete?.Invoke();
    }
}
