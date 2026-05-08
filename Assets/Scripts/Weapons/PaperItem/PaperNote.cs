using UnityEngine;

public class PaperNote : InteractableBase
{
    [Header("Contenido")]
    [TextArea(3, 8)]
    public string noteText = "Escribi aquí...";

    [Header("Brillo")]
    public Renderer meshRenderer;
    public float pulseSpeed = 2f;
    public float minEmission = 0f;
    public float maxEmission = 1.2f;
    public Color emissionColor = new Color(1f, 0.95f, 0.7f);

    private Material _mat;

    protected override void Start()
    {
        base.Start(); // Inicializa la cámara de InteractableBase

        // Clonamos el material para no afectar otros papeles
        _mat = meshRenderer.material;
        _mat.EnableKeyword("_EMISSION");
    }

    protected override void Update()
    {
        base.Update(); // Maneja el raycast y la interacción

        // Pulso de brillo
        float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;
        float intensity = Mathf.Lerp(minEmission, maxEmission, t);
        _mat.SetColor("_EmissionColor", emissionColor * intensity);
    }

    protected override void OnInteract()
    {
        NoteInventory.Instance?.AddNote(noteText);
        Destroy(gameObject);
    }
}
