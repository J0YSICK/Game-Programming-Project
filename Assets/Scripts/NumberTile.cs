using UnityEngine;

public class NumberTile : MonoBehaviour
{
    [SerializeField] private int digit;

    public string PromptText => $"[E] Take number {digit}";

    public void Pickup(Inventory inventory)
    {
        if (inventory == null) return;
        inventory.CollectNumberKey(digit);
        gameObject.SetActive(false);
    }
}
