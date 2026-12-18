using UnityEngine;

public class HospitalExit : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Inventory inventory = other.GetComponentInParent<Inventory>();
        if (inventory == null) return;

        ObjectiveManager.Instance?.TryFinalEscape();
    }
}
