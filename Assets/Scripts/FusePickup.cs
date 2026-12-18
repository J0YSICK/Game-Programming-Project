using UnityEngine;

public class FusePickup : MonoBehaviour
{
    public string PromptText => "[E] Pick up fuse";

    public void Pickup()
    {
        if (ObjectiveManager.Instance != null &&
            ObjectiveManager.Instance.CollectFuse(this))
        {
            gameObject.SetActive(false);
        }
    }
}
