using UnityEngine;

public class FlarePickup : InteractableBase
{
    [Header("Bengala")]
    [SerializeField] private int flareCount = 1;

    protected override void Start()
    {
        base.Start();
        promptText = "E - Recoger Bengala";
        pickupRange = 3f;
    }

    protected override void OnInteract()
    {
        if (FlareInventory.Instance == null) return;
        FlareInventory inventory = FlareInventory.Instance;

        Flare flare = GetComponent<Flare>();
        if (flare != null && flare.IsLit)
        {
            inventory.PickUpWorldFlare(gameObject);
        }
        else
        {
            inventory.AddFlares(flareCount);
            gameObject.SetActive(false);
        }
    }
}
