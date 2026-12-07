using UnityEngine;

public class ElevatorExit : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Inventory inventory = other.GetComponentInParent<Inventory>();
        if (inventory == null) return;

        ObjectiveManager.Instance?.TryEscape(inventory);
    }
}