using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

// UI del cuaderno: permite dibujar libremente con un pincel sobre una textura en memoria
public class NotebookUI : MonoBehaviour
{
    public static NotebookUI Instance { get; private set; }

    [Header("Referencias UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private RawImage drawingCanvas;
    [SerializeField] private Button clearButton;
    [SerializeField] private Button closeButton;

    [Header("Pincel")]
    [SerializeField] private int brushSize = 2;
    [SerializeField] private Color brushColor = new Color(0.08f, 0.08f, 0.08f, 1f);

    [Header("Textura")]
    [SerializeField] private int textureWidth = 512;
    [SerializeField] private int textureHeight = 512;

    private Texture2D tex;
    private Color32[] pixels;
    private Color32[] blankPixels;
    private Color32 brushCol;

    private bool isOpen = false;
    private bool drawing = false;
    private Vector2 lastTexPos;
    private bool hasLastPos = false;

    void Awake()
    {
        Instance = this;

        // textura de trabajo — persiste en memoria durante la sesion
        tex = new Texture2D(textureWidth, textureHeight, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        // fondo color papel crema
        Color32 paperColor = new Color32(245, 240, 228, 255);
        blankPixels = new Color32[textureWidth * textureHeight];
        for (int i = 0; i < blankPixels.Length; i++)
            blankPixels[i] = paperColor;

        pixels = (Color32[])blankPixels.Clone();
        tex.SetPixels32(pixels);
        tex.Apply();

        drawingCanvas.texture = tex;

        brushCol = new Color32(
            (byte)(brushColor.r * 255),
            (byte)(brushColor.g * 255),
            (byte)(brushColor.b * 255),
            255
        );

        clearButton.onClick.AddListener(ClearCanvas);
        closeButton.onClick.AddListener(Close);

        panel.SetActive(false);
    }

    public void Open()
    {
        isOpen = true;
        panel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        PlayerController.InputLocked = true;
    }

    public void Close()
    {
        isOpen = false;
        hasLastPos = false;
        drawing = false;
        panel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        PlayerController.InputLocked = false;
    }

    void ClearCanvas()
    {
        pixels = (Color32[])blankPixels.Clone();
        tex.SetPixels32(pixels);
        tex.Apply();
    }

    void Update()
    {
        if (!isOpen) return;

        Mouse mouse = Mouse.current;
        bool mouseHeld = mouse.leftButton.isPressed;
        bool mouseDown = mouse.leftButton.wasPressedThisFrame;
        bool mouseUp   = mouse.leftButton.wasReleasedThisFrame;

        if (mouseUp)
        {
            drawing = false;
            hasLastPos = false;
            return;
        }

        if (!mouseHeld) return;

        Vector2 screenPos = mouse.position.ReadValue();

        RectTransform rt = drawingCanvas.rectTransform;
        Canvas rootCanvas = drawingCanvas.canvas;
        Camera uiCam = null;
        if (rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            uiCam = rootCanvas.worldCamera;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, screenPos, uiCam, out Vector2 localPoint))
        {
            hasLastPos = false;
            drawing = false;
            return;
        }

        // solo dibujar si el puntero esta dentro del area del canvas
        if (!rt.rect.Contains(localPoint))
        {
            hasLastPos = false;
            drawing = false;
            return;
        }

        // mapear punto local (pivot centro) a coordenadas de textura [0..1]
        float u = (localPoint.x - rt.rect.xMin) / rt.rect.width;
        float v = (localPoint.y - rt.rect.yMin) / rt.rect.height;

        Vector2 currentTexPos = new Vector2(
            Mathf.RoundToInt(u * (textureWidth  - 1)),
            Mathf.RoundToInt(v * (textureHeight - 1))
        );

        if (drawing && hasLastPos)
        {
            // interpolar entre la posicion anterior y la actual para que no queden huecos
            float dist = Vector2.Distance(lastTexPos, currentTexPos);
            int steps = Mathf.Max(1, Mathf.CeilToInt(dist / (brushSize * 0.5f)));
            for (int s = 0; s <= steps; s++)
            {
                Vector2 p = Vector2.Lerp(lastTexPos, currentTexPos, (float)s / steps);
                DrawCircle(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.y));
            }
        }
        else
        {
            DrawCircle((int)currentTexPos.x, (int)currentTexPos.y);
        }

        drawing = true;
        hasLastPos = true;
        lastTexPos = currentTexPos;
        tex.SetPixels32(pixels);
        tex.Apply(false);
    }

    void DrawCircle(int cx, int cy)
    {
        int r = brushSize;
        int r2 = r * r;
        int xMin = Mathf.Max(0, cx - r);
        int xMax = Mathf.Min(textureWidth  - 1, cx + r);
        int yMin = Mathf.Max(0, cy - r);
        int yMax = Mathf.Min(textureHeight - 1, cy + r);

        for (int y = yMin; y <= yMax; y++)
        {
            int dy = y - cy;
            for (int x = xMin; x <= xMax; x++)
            {
                int dx = x - cx;
                if (dx * dx + dy * dy <= r2)
                    pixels[y * textureWidth + x] = brushCol;
            }
        }
    }
}
