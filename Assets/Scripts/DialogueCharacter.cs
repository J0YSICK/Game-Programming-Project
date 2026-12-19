using UnityEngine;

public class DialogueCharacter : MonoBehaviour
{
    [SerializeField] private string speakerName = "???";
    [SerializeField] private string prompt = "[E] Talk";
    [SerializeField, TextArea] private string[] lines;

    [Header("Disappear")]
    [SerializeField] private bool destroyAfterDialogue = true;
    [SerializeField] private ParticleSystem disappearEffect; // optional custom prefab
    [SerializeField] private Vector3 effectOffset = new Vector3(0f, 1f, 0f);
    [SerializeField] private GameObject objectToDestroy;     // defaults to this GameObject

    private int lineIndex = -1; // -1 = not talking

    public string PromptText => prompt;
    public bool IsTalking => lineIndex >= 0;

    public bool BeginDialogue()
    {
        if (IsTalking || lines.Length == 0) return false;

        lineIndex = 0;
        HUDManager.Instance?.ShowDialogue(speakerName, lines[lineIndex]);
        return true;
    }

    // retuns true if dialog ended
    public bool Advance()
    {
        lineIndex++;
        if (lineIndex >= lines.Length)
        {
            EndDialogue();
            if (destroyAfterDialogue) Disappear();
            return true;
        }

        HUDManager.Instance?.ShowDialogue(speakerName, lines[lineIndex]);
        return false;
    }

    public void EndDialogue()
    {
        lineIndex = -1;
        HUDManager.Instance?.HideDialogue();
    }

    private void Disappear()
    {
        GameObject target = objectToDestroy != null ? objectToDestroy : gameObject;
        Vector3 position = target.transform.position + effectOffset;

        if (disappearEffect != null){
             Instantiate(disappearEffect, position, Quaternion.identity);
        }
           
        Destroy(target);
    }

}
