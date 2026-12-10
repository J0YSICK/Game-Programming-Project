using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private GameObject hudRoot;
    [SerializeField] private GameObject gameOverPanel;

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
        }
        else
        {
            Instance = this;
            pausePanel.SetActive(false);
            settingsPanel.SetActive(false);
            controlsPanel.SetActive(false);
            gameOverPanel.SetActive(false);
        }
    }

    private void Start()
    {
        EnterGameplayMode();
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

        if (settingsPanel.activeSelf || controlsPanel.activeSelf)
        {
            Back();          // Esc inside Settings/Controls goes back to the pause menu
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
        if (IsPaused || gameOver) return;
        IsPaused = true;
        pausePanel.SetActive(true);
        EnterMenuMode(true);
    }

    public void Resume()
    {
        IsPaused = false;
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        controlsPanel.SetActive(false);
        EnterGameplayMode();
    }

    // ---------------- Settings / Controls ----------------

    public void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void OpenControls()
    {
        pausePanel.SetActive(false);
        controlsPanel.SetActive(true);
    }

    public void Back()
    {
        settingsPanel.SetActive(false);
        controlsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    // ---------------- Game over ----------------

    public void ShowGameOver(string message = "You were caught")
    {
        if (gameOver) return;
        gameOver = true;

        IsPaused = false;
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        controlsPanel.SetActive(false);
        if (hudRoot != null) hudRoot.SetActive(false);

        if (gameOverMessage != null) gameOverMessage.text = message;
        gameOverPanel.SetActive(true);
        EnterMenuMode(true);
    }

    // ---------------- Helpers ----------------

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