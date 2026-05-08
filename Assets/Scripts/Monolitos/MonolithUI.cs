using UnityEngine;

/// <summary>
/// Colocar en la MainCamera.
/// Muestra el progreso de activacion del monolito y el contador global.
/// </summary>
public class MonolithUI : MonoBehaviour
{
    private GUIStyle labelStyle;
    private GUIStyle counterStyle;
    private bool styleReady;

    private MonolithManager manager;

    void Start()
    {
        manager = MonolithManager.Instance;
    }

    void OnGUI()
    {
        if (!styleReady) InitStyles();

        // Barra de progreso del monolito actual
        if (Monolith.CurrentTarget != null)
        {
            float progress = Monolith.CurrentTarget.GetProgress();
            DrawProgressBar(progress);
        }

        // Contador de monolitos activados (esquina superior izquierda, discreto)
        if (manager != null && manager.GetActivatedCount() > 0)
            DrawCounter();
    }

    void DrawProgressBar(float progress)
    {
        float bw = 180f, bh = 12f;
        float bx = (Screen.width - bw) / 2f;
        float by = Screen.height * 0.72f;

        GUI.color = new Color(1f, 1f, 1f, 0.85f);
        GUI.Label(new Rect(bx, by - 20f, bw, 18f), "Activando monolito...", labelStyle);

        // Fondo
        GUI.color = new Color(0f, 0f, 0f, 0.65f);
        GUI.DrawTexture(new Rect(bx - 1, by - 1, bw + 2, bh + 2), Texture2D.whiteTexture);

        // Barra violeta
        GUI.color = new Color(0.5f, 0f, 1f, 0.9f);
        GUI.DrawTexture(new Rect(bx, by, bw * progress, bh), Texture2D.whiteTexture);

        GUI.color = Color.white;
    }

    void DrawCounter()
    {
        int activated = manager.GetActivatedCount();
        int total = manager.GetTotalMonoliths();
        string txt = $"Monolitos: {activated}/{total}";

        float w = 160f, h = 25f;
        float x = 15f;
        float y = 15f;

        GUI.color = new Color(0f, 0f, 0f, 0.5f);
        GUI.Label(new Rect(x + 1, y + 1, w, h), txt, counterStyle);

        GUI.color = manager.AllActivated()
            ? new Color(0.5f, 0f, 1f)  // violeta si complet�
            : Color.white;
        GUI.Label(new Rect(x, y, w, h), txt, counterStyle);

        GUI.color = Color.white;
    }

    void InitStyles()
    {
        labelStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 13,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
        };
        labelStyle.normal.textColor = new Color(0.7f, 0.5f, 1f);

        counterStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 14,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleLeft,
        };
        counterStyle.normal.textColor = Color.white;

        styleReady = true;
    }
}
