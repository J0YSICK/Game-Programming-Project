using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum ObjectiveStage { FindKey, FindClues, FindKeycard, UseElevator, Done, FindNumbers, EnterCode }

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance { get; private set; }

    [Header("Objective settings")]
    [SerializeField] private bool isSecondLevel = false;
    [SerializeField] private int cluesRequired = 2;
    [SerializeField] private GameObject puzzleKeycard; // Optional Level 2 reward
    private const int NumbersRequired = 3;
    private int numbersCollected;
    [SerializeField] private string nextSceneName = "SecondLevelScene";
    [SerializeField] private float escapeDelay = 2f;

    public ObjectiveStage Stage { get; private set; } = ObjectiveStage.FindKey;
    public bool Escaped { get; private set; }

    private readonly HashSet<string> cluesFound = new HashSet<string>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        if (isSecondLevel) Stage = ObjectiveStage.FindNumbers;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        if (isSecondLevel && puzzleKeycard != null)
            puzzleKeycard.SetActive(false);

        RefreshHud();
    }

    public void RefreshHud()
    {
        if (isSecondLevel)
            HUDManager.Instance?.SetFloor(4);

        UpdateHud();
    }

    // Called by Inventory when an item is picked up
    public void OnItemCollected(ItemType type, int amount)
    {
        if (isSecondLevel)
        {
            if (type == ItemType.Keycard && Stage == ObjectiveStage.FindKeycard)
                SetStage(ObjectiveStage.UseElevator, "You found the staff elevator keycard.");
            return;
        }

        if (type == ItemType.Key && Stage == ObjectiveStage.FindKey)
        {
            SetStage(ObjectiveStage.FindClues, "You found the key.");
        }
        else if (type == ItemType.Keycard && Stage < ObjectiveStage.UseElevator)
        {
            SetStage(ObjectiveStage.UseElevator, "You found the employee keycard.");
        }
    }

    // Called by Inventory when a new hidden number is collected
    public void OnNumberCollected(int count)
    {
        if (!isSecondLevel || Stage != ObjectiveStage.FindNumbers) return;

        numbersCollected = count;
        if (numbersCollected >= NumbersRequired)
            SetStage(ObjectiveStage.EnterCode, "All numbers found. Locate the computer terminal.");
        else
            UpdateHud();
    }

    // Called by PlayerInteractor only after a successful code submission
    public void OnCodeSolved(Inventory inventory)
    {
        if (!isSecondLevel || Stage != ObjectiveStage.EnterCode) return;

        if (inventory != null && inventory.GetCount(ItemType.Keycard) > 0)
        {
            SetStage(ObjectiveStage.UseElevator, "You have the staff elevator keycard.");
            return;
        }

        if (puzzleKeycard != null) puzzleKeycard.SetActive(true);
        SetStage(ObjectiveStage.FindKeycard, "Correct code! Collect the staff elevator keycard.");
    }

    // Called by Clue
    public void OnClueFound(string clueId)
    {
        if (isSecondLevel) return;
        if (!cluesFound.Add(clueId)) return;   // already read this one

        if (Stage == ObjectiveStage.FindClues && cluesFound.Count >= cluesRequired)
            SetStage(ObjectiveStage.FindKeycard, "You know where to look for the keycard.");
        else
            UpdateHud();
    }

    // Called by the elevator trigger
    public void TryEscape(Inventory inventory)
    {
        if (Escaped) return;

        if (inventory == null || inventory.GetCount(ItemType.Keycard) <= 0)
        {
            HUDManager.Instance?.ShowTip("The employee elevator needs a keycard.");
            return;
        }

        if (isSecondLevel && Stage != ObjectiveStage.UseElevator)
        {
            HUDManager.Instance?.ShowTip("Complete the computer puzzle first.");
            return;
        }

        Escaped = true;
        Stage = ObjectiveStage.Done;
        HUDManager.Instance?.SetObjective("<color=#4CFF4C>[x] Descend to the next floor</color>");
        HUDManager.Instance?.ShowTip("The elevator doors open...");
        StartCoroutine(LoadNextLevel());
    }

    private IEnumerator LoadNextLevel()
    {
        yield return new WaitForSeconds(escapeDelay);
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(nextSceneName);
    }

    private void SetStage(ObjectiveStage stage, string tip)
    {
        Stage = stage;
        HUDManager.Instance?.ShowTip(tip);
        UpdateHud();
    }

    private void UpdateHud()
    {
        string text;
        switch (Stage)
        {
            case ObjectiveStage.FindKey:
                text = "Find the key to the Employees Only section";
                break;
            case ObjectiveStage.FindClues:
                text = $"Search Employees Only for clues ({cluesFound.Count}/{cluesRequired})";
                break;
            case ObjectiveStage.FindNumbers:
                text = $"Find the hidden numbers ({numbersCollected}/{NumbersRequired})";
                break;
            case ObjectiveStage.EnterCode:
                text = "Enter the code into the computer terminal";
                break;
            case ObjectiveStage.FindKeycard:
                text = isSecondLevel ? "Collect the staff elevator keycard" : "Find the employee keycard";
                break;
            case ObjectiveStage.UseElevator:
                text = isSecondLevel ? "Use the keycard on the staff elevator" : "Use the keycard on the employee elevator";
                break;
            case ObjectiveStage.Done:
                text = "<color=#4CFF4C>[x] Descend to the next floor</color>";
                break;
            default:
                text = "";
                break;
        }
        HUDManager.Instance?.SetObjective(text);
    }
}
