using UnityEngine;

public class ItemPickup : InteractableBase
{
    protected override void OnInteract()
    {
        if (WeaponHolder.Instance == null) return;

        WeaponHolder.Instance.EquipItem(gameObject);
    }
}
