using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class PicoMeshAssigner
{
    [MenuItem("Tools/Asignar Mesh del Pico")]
    static void AssignMesh()
    {
        // Cargar el mesh desde el .obj
        string objPath = "Assets/Modelos/PicoCompleto.obj";
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(objPath);

        if (mesh == null)
        {
            // Si el .obj tiene submeshes, buscar el primer Mesh dentro del asset
            Object[] allAssets = AssetDatabase.LoadAllAssetsAtPath(objPath);
            foreach (var asset in allAssets)
            {
                if (asset is Mesh m) { mesh = m; break; }
            }
        }

        if (mesh == null)
        {
            Debug.LogError($"No se encontro ningun Mesh en {objPath}");
            return;
        }

        // Buscar el GameObject "Pico" en la escena activa
        GameObject pico = GameObject.Find("Pico");
        if (pico == null)
        {
            Debug.LogError("No se encontro un GameObject llamado 'Pico' en la escena.");
            return;
        }

        MeshFilter mf = pico.GetComponent<MeshFilter>();
        if (mf == null)
        {
            Debug.LogError("El GameObject 'Pico' no tiene MeshFilter.");
            return;
        }

        Undo.RecordObject(mf, "Asignar Mesh Pico");
        mf.sharedMesh = mesh;
        EditorUtility.SetDirty(mf);
        EditorSceneManager.MarkSceneDirty(pico.scene);

        Debug.Log($"Mesh '{mesh.name}' asignado correctamente al MeshFilter de 'Pico'.");
    }
}
