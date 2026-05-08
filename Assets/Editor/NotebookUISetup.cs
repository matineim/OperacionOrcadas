using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

// Herramienta de setup: Menu > Tools > Setup Notebook UI
// Arma toda la jerarquia de la UI del cuaderno dentro del Canvas existente.
public static class NotebookUISetup
{
    [MenuItem("Tools/Setup Notebook UI")]
    static void Setup()
    {
        // ── 1. Buscar Canvas existente en la escena ──────────────────────────
        Canvas rootCanvas = Object.FindFirstObjectByType<Canvas>();
        if (rootCanvas == null)
        {
            Debug.LogError("NotebookUISetup: No se encontro ningun Canvas en la escena. Crea uno primero.");
            return;
        }

        // Evitar duplicados
        if (rootCanvas.transform.Find("NotebookPanel") != null)
        {
            Debug.LogWarning("NotebookUISetup: Ya existe un NotebookPanel en el Canvas. Borralo antes de volver a ejecutar.");
            return;
        }

        // ── 2. Panel principal (fondo papel) ─────────────────────────────────
        GameObject panelGO = new GameObject("NotebookPanel");
        panelGO.transform.SetParent(rootCanvas.transform, false);

        RectTransform panelRT = panelGO.AddComponent<RectTransform>();
        panelRT.sizeDelta = new Vector2(620, 520);
        panelRT.anchorMin = panelRT.anchorMax = new Vector2(0.5f, 0.5f);
        panelRT.anchoredPosition = Vector2.zero;

        Image panelImg = panelGO.AddComponent<Image>();
        panelImg.color = new Color(0.96f, 0.94f, 0.88f, 0.97f); // color papel crema

        // ── 3. RawImage — zona de dibujo ─────────────────────────────────────
        GameObject canvasGO = new GameObject("DrawingCanvas");
        canvasGO.transform.SetParent(panelGO.transform, false);

        RectTransform canvasRT = canvasGO.AddComponent<RectTransform>();
        canvasRT.sizeDelta = new Vector2(560, 420);
        canvasRT.anchorMin = canvasRT.anchorMax = new Vector2(0.5f, 1f);
        canvasRT.pivot = new Vector2(0.5f, 1f);
        canvasRT.anchoredPosition = new Vector2(0f, -20f);

        RawImage rawImage = canvasGO.AddComponent<RawImage>();
        rawImage.color = Color.white;

        // borde sutil alrededor del area de dibujo
        Outline outline = canvasGO.AddComponent<Outline>();
        outline.effectColor = new Color(0.6f, 0.55f, 0.45f, 1f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        // ── 4. Boton Borrar ───────────────────────────────────────────────────
        GameObject clearGO = CreateButton("ClearButton", "Borrar", panelGO.transform,
            anchorMin: new Vector2(0f, 0f), anchorMax: new Vector2(0f, 0f),
            pivot: new Vector2(0f, 0f),
            anchoredPos: new Vector2(20f, 15f),
            size: new Vector2(120f, 40f),
            bgColor: new Color(0.85f, 0.82f, 0.75f, 1f),
            textColor: new Color(0.2f, 0.15f, 0.1f, 1f));

        // ── 5. Boton Cerrar ───────────────────────────────────────────────────
        GameObject closeGO = CreateButton("CloseButton", "Cerrar", panelGO.transform,
            anchorMin: new Vector2(1f, 0f), anchorMax: new Vector2(1f, 0f),
            pivot: new Vector2(1f, 0f),
            anchoredPos: new Vector2(-20f, 15f),
            size: new Vector2(120f, 40f),
            bgColor: new Color(0.7f, 0.35f, 0.3f, 1f),
            textColor: Color.white);

        // ── 6. NotebookUI en un manager separado ──────────────────────────────
        // Buscar si ya existe un NotebookUIManager en la escena
        NotebookUI existingUI = Object.FindFirstObjectByType<NotebookUI>();
        GameObject managerGO;
        if (existingUI == null)
        {
            managerGO = new GameObject("NotebookUIManager");
            managerGO.transform.SetParent(rootCanvas.transform, false);
            RectTransform mRT = managerGO.AddComponent<RectTransform>();
            mRT.sizeDelta = Vector2.zero;
        }
        else
        {
            managerGO = existingUI.gameObject;
        }

        NotebookUI ui = managerGO.GetComponent<NotebookUI>() ?? managerGO.AddComponent<NotebookUI>();

        // Asignar referencias via SerializedObject para que queden registradas en el undo
        SerializedObject so = new SerializedObject(ui);
        so.FindProperty("panel").objectReferenceValue         = panelGO;
        so.FindProperty("drawingCanvas").objectReferenceValue = rawImage;
        so.FindProperty("clearButton").objectReferenceValue   = clearGO.GetComponent<Button>();
        so.FindProperty("closeButton").objectReferenceValue   = closeGO.GetComponent<Button>();
        so.ApplyModifiedProperties();

        // Registrar toda la operacion en el sistema de Undo de Unity
        Undo.RegisterCreatedObjectUndo(panelGO, "Setup Notebook UI");

        EditorUtility.SetDirty(ui);

        Debug.Log("NotebookUISetup: UI del cuaderno creada correctamente en el Canvas.");
        Selection.activeGameObject = managerGO;
    }

    static GameObject CreateButton(
        string name, string label,
        Transform parent,
        Vector2 anchorMin, Vector2 anchorMax,
        Vector2 pivot, Vector2 anchoredPos, Vector2 size,
        Color bgColor, Color textColor)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);

        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.sizeDelta = size;
        rt.anchoredPosition = anchoredPos;

        Image img = go.AddComponent<Image>();
        img.color = bgColor;

        Button btn = go.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.highlightedColor = Color.white * 0.9f;
        cb.pressedColor = Color.white * 0.75f;
        btn.colors = cb;

        // texto del boton
        GameObject textGO = new GameObject("Text");
        textGO.transform.SetParent(go.transform, false);

        RectTransform textRT = textGO.AddComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.sizeDelta = Vector2.zero;
        textRT.anchoredPosition = Vector2.zero;

        Text txt = textGO.AddComponent<Text>();
        txt.text = label;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = textColor;
        txt.fontSize = 16;
        txt.fontStyle = FontStyle.Bold;
        txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        return go;
    }
}
