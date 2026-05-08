using UnityEngine;
using UnityEngine.UI;

public class SanityOverlay : MonoBehaviour
{
    [Header("Efecto visual")]
    [SerializeField] private Color overlayColor = new Color(0.4f, 0.0f, 0.6f, 0.5f);
    [SerializeField] private Sprite overlaySprite;
    [Tooltip("Velocidad de transicion del efecto")]
    [SerializeField] private float lerpSpeed = 3f;

    [Header("Umbrales")]
    [Tooltip("A partir de que % de sanidad empieza el efecto (1 = 100%)")]
    [SerializeField] private float sanityThreshold = 0.7f;
    [Tooltip("Opacidad maxima del overlay cuando la sanidad es 0")]
    [SerializeField] private float maxAlpha = 0.6f;

    [Header("Pulso")]
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float pulseIntensity = 0.1f;

    private Health health;
    private Image overlayImage;
    private float targetAlpha;

    void Start()
    {
        health = GetComponent<Health>();
        CreateOverlay();
    }

    void Update()
    {
        if (health == null || overlayImage == null) return;

        float sanityPercent = health.GetSanityPercent();

        if (sanityPercent < sanityThreshold)
        {
            float severity = 1f - (sanityPercent / sanityThreshold);
            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseIntensity;
            targetAlpha = Mathf.Clamp01(severity * maxAlpha * pulse);
        }
        else
        {
            targetAlpha = 0f;
        }

        Color c = overlayImage.color;
        c.a = Mathf.Lerp(c.a, targetAlpha, Time.deltaTime * lerpSpeed);
        overlayImage.color = c;
    }

    void CreateOverlay()
    {
        GameObject canvasObj = new GameObject("SanityOverlayCanvas");
        canvasObj.transform.SetParent(transform);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 90;

        GameObject imgObj = new GameObject("SanityOverlayImage");
        imgObj.transform.SetParent(canvasObj.transform);

        overlayImage = imgObj.AddComponent<Image>();

        if (overlaySprite != null)
            overlayImage.sprite = overlaySprite;

        overlayImage.color = new Color(overlayColor.r, overlayColor.g, overlayColor.b, 0f);
        overlayImage.raycastTarget = false;

        RectTransform rt = overlayImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }
}
