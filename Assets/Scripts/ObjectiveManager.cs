using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum ObjectiveStage { FindKey, FindClues, FindKeycard, UseElevator, Done }

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance { get; private set; }

    [Header("Objective settings")]
    [SerializeField] private int cluesRequired = 2;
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
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        UpdateHud();
    }

    // Called by Inventory when an item is picked up
    public void OnItemCollected(ItemType type, int amount)
    {
        if (type == ItemType.Key && Stage == ObjectiveStage.FindKey)
        {
            SetStage(ObjectiveStage.FindClues, "You found the key.");
        }
        else if (type == ItemType.Keycard && Stage < ObjectiveStage.UseElevator)
        {
            SetStage(ObjectiveStage.UseElevator, "You found the employee keycard.");
        }
    }

    // Called by Clue
    public void OnClueFound(string clueId)
    {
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
            case ObjectiveStage.FindKeycard:
                text = "Find the employee keycard";
                break;
            case ObjectiveStage.UseElevator:
                text = "Use the keycard on the employee elevator";
                break;
            default:
                text = "";
                break;
        }
        HUDManager.Instance?.SetObjective(text);
    }
}