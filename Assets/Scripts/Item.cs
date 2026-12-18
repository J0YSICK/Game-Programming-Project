using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] public ItemType itemType;
    [SerializeField] public string displayName;
    [SerializeField] private int amount = 1;

    [Header("Audio")]
    [SerializeField] private AudioClip pickupSound;
    [SerializeField, Range(0f, 1f)] private float pickupVolume = 1f;

    public string PromptText => $"[E] Pick up {displayName}";

    public void Pickup(Inventory inventory)
{
    if (itemType == ItemType.Flashlight)
    {
        // Flashlight pickups recharge the torch instead of going into the inventory
        TorchLight torch = inventory.GetComponentInChildren<TorchLight>(true);
        if (torch == null)
        {
            Debug.LogWarning("No TorchLight found under the player!");
            return;
        }

        torch.RechargeFull();
        HUDManager.Instance?.ShowTip("Flashlight battery recharged.");
        PlaySoundAndDestroy();
        return;
    }


    if (itemType == ItemType.OxygenTank)
    {
        OxygenSystem oxygen = inventory.GetComponentInParent<OxygenSystem>(true);
        if (oxygen == null)
            oxygen = inventory.GetComponentInChildren<OxygenSystem>(true);
        if (oxygen == null)
            oxygen = Object.FindFirstObjectByType<OxygenSystem>();

        if (oxygen == null)
        {
            Debug.LogWarning("No OxygenSystem found on the player!");
            return;
        }

        oxygen.RefillTank();
        HUDManager.Instance?.ShowTip("Oxygen tank refilled.");
        PlaySoundAndDestroy();
        return;
    }

    if (inventory.AddItem(itemType, amount))
    {
        PlaySoundAndDestroy();
    }
}

    private void PlaySoundAndDestroy()
    {
        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, pickupVolume);

        Destroy(gameObject);
    }
    
}