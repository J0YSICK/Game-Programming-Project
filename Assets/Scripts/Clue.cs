using UnityEngine;

public class Clue : MonoBehaviour
{
    [SerializeField] private string clueId = "clue_1";          // must be unique per clue
    [SerializeField, TextArea] private string message = "The keycard is in the surgery room drawer.";
    [SerializeField] private string prompt = "[E] Read note";

    public string PromptText => prompt;

    public void Interact()
    {
        HUDManager.Instance?.ShowTip(message);
        ObjectiveManager.Instance?.OnClueFound(clueId);
    }
}