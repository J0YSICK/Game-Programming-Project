using UnityEngine;

public class CodePuzzle : MonoBehaviour
{
    [SerializeField] private string correctCode = "472";
    [SerializeField] private GameObject keycardReward;
    private const int CodeLength = 3;
    private string enteredCode = "";
    private bool solved;

    public string Text => solved ? "Access granted" : "[E] Use computer";
    public string EntryPrompt
    {
        get
        {
            string slots = enteredCode.PadRight(CodeLength, '_');
            return $"[ {slots[0]} ]  [ {slots[1]} ]  [ {slots[2]} ]    [Enter] Submit";
        }
    }

    public bool BeginEntry(Inventory inventory)
    {
        if (solved || inventory == null) return false;

        int keysCollected = inventory.NumberKeys.Count;
        if (keysCollected < CodeLength)
        {
            HUDManager.Instance?.ShowTip($"Find the number keys ({keysCollected}/{CodeLength})");
            return false;
        }

        enteredCode = "";
        return true;
    }

    public void EnterDigit(int digit)
    {
        if (enteredCode.Length < CodeLength)
            enteredCode += (char)('0' + digit);
    }

    public void Backspace()
    {
        if (enteredCode.Length > 0)
            enteredCode = enteredCode.Substring(0, enteredCode.Length - 1);
    }

    public bool Submit()
    {
        if (solved) return true;

        if (enteredCode.Length != CodeLength)
        {
            HUDManager.Instance?.ShowTip("Enter all three digits.");
            return false;
        }

        if (enteredCode != correctCode)
        {
            enteredCode = "";
            HUDManager.Instance?.ShowTip("Incorrect code. Try again.");
            return false;
        }

        solved = true;
        if (keycardReward != null)
        {
            keycardReward.SetActive(true);
            HUDManager.Instance?.ShowTip("Access granted. Pick up the elevator keycard.");
        }
        else
        {
            HUDManager.Instance?.ShowTip("Access granted.");
        }
        return true;
    }
}
