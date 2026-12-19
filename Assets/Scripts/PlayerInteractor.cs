using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private LayerMask interactMask = ~0;

    private Inventory inventory;
    private Item currentItem;
    private Door currentDoor;
    private Clue currentClue;
    private CodePuzzle currentPuzzle;
    private CodePuzzle activeTerminal;
    private NumberTile currentTile;
    private FusePickup currentFuse;
    private BreakerPuzzle currentBreaker;
    private DialogueCharacter currentCharacter;
    private DialogueCharacter activeDialogue;

    private static readonly Key[] NumberRow =
    {
        Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4,
        Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
    };

    private static readonly Key[] NumberPad =
    {
        Key.Numpad0, Key.Numpad1, Key.Numpad2, Key.Numpad3, Key.Numpad4,
        Key.Numpad5, Key.Numpad6, Key.Numpad7, Key.Numpad8, Key.Numpad9
    };

    public bool IsEnteringCode => activeTerminal != null;
    public bool IsInDialogue => activeDialogue != null;

    private void Awake()
    {
        inventory = GetComponent<Inventory>();
        if (playerCamera == null) playerCamera = Camera.main;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        LookForTarget();

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        if (activeTerminal != null)
            HandleCodeEntry(keyboard);
        else if (activeDialogue != null)
            HandleDialogue(keyboard);
        else if (keyboard.eKey.wasPressedThisFrame)
            TryInteract();
    }

    private void HandleDialogue(Keyboard keyboard)
    {
        if (keyboard.eKey.wasPressedThisFrame && activeDialogue.Advance())
            activeDialogue = null;
    }

    private void HandleCodeEntry(Keyboard keyboard)
    {
        if (keyboard.backspaceKey.wasPressedThisFrame)
            activeTerminal.Backspace();

        for (int digit = 0; digit < NumberRow.Length; digit++)
        {
            if (keyboard[NumberRow[digit]].wasPressedThisFrame ||
                keyboard[NumberPad[digit]].wasPressedThisFrame)
                activeTerminal.EnterDigit(digit);
        }

        if ((keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
            && activeTerminal.Submit())
        {
            ObjectiveManager.Instance?.OnCodeSolved(inventory);
            activeTerminal = null;
            HUDManager.Instance?.HidePrompt();
            return;
        }

        HUDManager.Instance?.ShowPrompt(activeTerminal.EntryPrompt);
    }

    private void LookForTarget()
    {

        currentItem = null;
        currentDoor = null;
        currentClue = null;
        currentPuzzle = null;
        currentTile = null;
        BreakerPuzzle previousBreaker = currentBreaker;
        currentFuse = null;
        currentBreaker = null;
        currentCharacter = null;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactMask,
                            QueryTriggerInteraction.Ignore))
        {
            currentItem = hit.collider.GetComponentInParent<Item>();
            if (currentItem == null)
                currentDoor = hit.collider.GetComponentInParent<Door>();
            if (currentItem == null && currentDoor == null)
                currentClue = hit.collider.GetComponentInParent<Clue>();
            if (currentItem == null && currentDoor == null && currentClue == null)
                currentPuzzle = hit.collider.GetComponentInParent<CodePuzzle>();
            currentTile = hit.collider.GetComponentInParent<NumberTile>();
            currentFuse = hit.collider.GetComponentInParent<FusePickup>();
            currentBreaker = hit.collider.GetComponentInParent<BreakerPuzzle>();
            currentCharacter = hit.collider.GetComponentInParent<DialogueCharacter>();
        }

        if (previousBreaker != null && previousBreaker != currentBreaker)
            previousBreaker.Cancel();

        if (activeTerminal != currentPuzzle) activeTerminal = null;
        if (activeTerminal != null) return;

        // Walking out of reach or looking away ends the conversation.
        if (activeDialogue != currentCharacter)
        {
            activeDialogue?.EndDialogue();
            activeDialogue = null;
        }
        if (activeDialogue != null)
        {
            HUDManager.Instance?.HidePrompt();
            return;
        }

        // ShowPrompt/HidePrompt already skip redundant updates,
        // so this also refreshes "Open"/"Close" text when the door state changes.
        if (currentFuse != null) HUDManager.Instance?.ShowPrompt(currentFuse.PromptText);
        else if (currentBreaker != null) HUDManager.Instance?.ShowPrompt(currentBreaker.PromptText);
        else if (currentTile != null) HUDManager.Instance?.ShowPrompt(currentTile.PromptText);
        else if (currentItem != null) HUDManager.Instance?.ShowPrompt(currentItem.PromptText);
        else if (currentDoor != null) HUDManager.Instance?.ShowPrompt(currentDoor.PromptText);
        else if (currentClue != null) HUDManager.Instance?.ShowPrompt(currentClue.PromptText);
        else if (currentPuzzle != null)HUDManager.Instance?.ShowPrompt(currentPuzzle.Text);
        else if (currentCharacter != null) HUDManager.Instance?.ShowPrompt(currentCharacter.PromptText);
        else                          HUDManager.Instance?.HidePrompt();
    }

    private void TryInteract()
    {
        if (currentFuse != null)
        {
            if (inventory == null) return;
            currentFuse.Pickup();
            HUDManager.Instance?.HidePrompt();
        }
        else if (currentBreaker != null)
        {
            if (inventory == null) return;
            currentBreaker.Interact();
        }
        else if (currentTile != null)
        {
            currentTile.Pickup(inventory);
            HUDManager.Instance?.HidePrompt();
        }
        else if (currentItem != null)
        {
            if (inventory == null) { Debug.LogError("Player has no Inventory component!"); return; }
            currentItem.Pickup(inventory);
            currentItem = null;
            HUDManager.Instance?.HidePrompt();
        }
        else if (currentDoor != null)
        {
            currentDoor.Interact(inventory);
        }
        else if (currentClue != null)
        {
            currentClue.Interact();
        }
        else if (currentPuzzle != null)
        {
            if (ObjectiveManager.Instance != null &&
                ObjectiveManager.Instance.Stage == ObjectiveStage.FindNumbers)
            {
                HUDManager.Instance?.ShowTip("Find all three hidden numbers first.");
                return;
            }
            if (currentPuzzle.BeginEntry(inventory)) activeTerminal = currentPuzzle;
        }
        else if (currentCharacter != null)
        {
            if (currentCharacter.BeginDialogue())
            {
                activeDialogue = currentCharacter;
                HUDManager.Instance?.HidePrompt();
            }
        }
    }
}