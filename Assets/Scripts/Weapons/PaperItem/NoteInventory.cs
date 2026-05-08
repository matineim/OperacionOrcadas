using System.Collections.Generic;
using UnityEngine;

public class NoteInventory : MonoBehaviour
{
    public static NoteInventory Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    // Lista de notas recolectadas
    public List<string> notes = new List<string>();

    public void AddNote(string text)
    {
        notes.Add(text);
        Debug.Log($"[NoteInventory] Nota guardada. Total: {notes.Count}");
    }
}
