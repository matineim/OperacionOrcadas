using UnityEngine;


//Punto blanco para la cama y asi guiar a la hora de interactuar con objetos
public class CrossHair : MonoBehaviour
{
    [Header("Configuracion")]
    [Tooltip("Tamaño del punto")]
    public int dotSize = 4;

    [Tooltip("Color")]
    public Color dotColor = new Color(1f, 1f, 1f, 0.8f); //Blanco semi transparente

    private Texture2D dot;

    private void Start()  //Textura de 1x1
    {
        dot = new Texture2D(1, 1);
        dot.SetPixel(0, 0, dotColor);
        dot.Apply();
    }

    private void OnGUI() //Se calcula el centro de la pantalla
    {
        float x = (Screen.width / 2f) - (dotSize / 2f);
        float y = (Screen.height / 2f) - (dotSize / 2f);

        GUI.DrawTexture(new Rect(x, y, dotSize, dotSize), dot); //Dibujamos el punto


    }

}
