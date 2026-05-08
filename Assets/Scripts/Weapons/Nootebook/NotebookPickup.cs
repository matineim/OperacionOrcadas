using UnityEngine;

public class NotebookPickup : InteractableBase
{
    protected override void OnInteract()
    {
        if (NotebookInventory.Instance == null) return;

        NotebookInventory.Instance.AddNotebook();
        gameObject.SetActive(false);
    }
}
