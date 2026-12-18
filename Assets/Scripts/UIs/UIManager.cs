using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Which scene is this?")]
    [SerializeField] private bool isMainMenu;

    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel; 
    [SerializeField] private GameObject pausePanel;   
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private GameObject hudRoot; 
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;

    [Header("Game over")]
    [SerializeField] private TMP_Text gameOverMessage;

    [Header("Player scripts to switch off while a menu is open")]
    [SerializeField] private MonoBehaviour[] disableWhileInMenu;

    public bool IsPaused { get; private set; }
    private bool gameOver;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;

        Show(pausePanel, false);
        Show(settingsPanel, false);
        Show(controlsPanel, false);
        Show(gameOverPanel, false);
        Show(victoryPanel, false);
        Show(mainMenuPanel, true);
    }

    private void Start()
    {
        if (isMainMenu)
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            EnterGameplayMode();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (gameOver) return;

        bool subMenuOpen = IsOpen(settingsPanel) || IsOpen(controlsPanel);

        if (subMenuOpen)
        {
            Back();
        }
        else if (isMainMenu)
        {
            return;   
        }
        else if (IsPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    // ---------------- Pause ----------------

    public void Pause()
    {
        if (isMainMenu || IsPaused || gameOver) return;
        IsPaused = true;
        Show(pausePanel, true);
        EnterMenuMode(true);
    }

    public void Resume()
    {
        IsPaused = false;
        Show(pausePanel, false);
        Show(settingsPanel, false);
        Show(controlsPanel, false);
        EnterGameplayMode();
    }

    // ---------------- Settings----------------

    public void OpenSettings()
    {
        Show(MenuPanel, false);
        Show(settingsPanel, true);
    }

    public void OpenControls()
    {
        Show(MenuPanel, false);
        Show(controlsPanel, true);
    }

    public void Back()
    {
        Show(settingsPanel, false);
        Show(controlsPanel, false);
        Show(MenuPanel, true);
    }


    private GameObject MenuPanel => isMainMenu ? mainMenuPanel : pausePanel;

    // ---------------- Game over ----------------

    public void ShowGameOver(string message = "You were caught")
    {
        if (isMainMenu || gameOver) return;
        gameOver = true;

        IsPaused = false;
        Show(pausePanel, false);
        Show(settingsPanel, false);
        Show(controlsPanel, false);
        Show(hudRoot, false);

        if (gameOverMessage != null) gameOverMessage.text = message;
        Show(gameOverPanel, true);
        EnterMenuMode(true);
    }

    // ---------------- Victory ----------------

    public bool ShowVictory()
    {
        if (isMainMenu || gameOver) return false;

        if (victoryPanel == null)
        {
            return false;
        }

        // Use the same terminal-state flag as game over to block pause/death afterward.
        gameOver = true;
        IsPaused = false;
        Show(mainMenuPanel, false);
        Show(pausePanel, false);
        Show(settingsPanel, false);
        Show(controlsPanel, false);
        Show(gameOverPanel, false);
        Show(hudRoot, false);
        Show(victoryPanel, true);
        EnterMenuMode(true);
        return true;
    }

    // ---------------- Helpers ----------------

    private static void Show(GameObject panel, bool visible)
    {
        if (panel != null) panel.SetActive(visible);
    }

    private static bool IsOpen(GameObject panel) => panel != null && panel.activeSelf;

    private void EnterMenuMode(bool pauseAudio)
    {
        Time.timeScale = 0f;
        AudioListener.pause = pauseAudio;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SetPlayerScripts(false);
        HUDManager.Instance?.HidePrompt();
    }

    private void EnterGameplayMode()
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SetPlayerScripts(true);
    }

    private void SetPlayerScripts(bool enabled)
    {
        foreach (var script in disableWhileInMenu)
        {
            if (script != null)
            {
                script.enabled = enabled;
            }
        }
    }

    [ContextMenu("Test/Game over")]
    private void TestGameOver() => ShowGameOver();
}