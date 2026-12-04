
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance { get; private set; }

    [Header("Pause Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject pausePanel2;

    [Header("Pause Menu Buttons")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Game Over Panels")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject gameOverPanel2;

    [Header("Game Over Buttons")]
    [SerializeField] private Button retryRoomButton;
    [SerializeField] private Button gameOverMainMenuButton;

    public static bool IsPaused { get; private set; }
    public static bool IsGameOver { get; private set; }

    private Button[] menuButtons;
    private int selectedIndex;
    private bool isLoadingScene;

    private void Awake()
    {
        Instance = this;

        IsPaused = false;
        IsGameOver = false;
        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Start()
    {
        pausePanel.SetActive(false);
        pausePanel2.SetActive(false);

        gameOverPanel.SetActive(false);
        gameOverPanel2.SetActive(false);
    }

    private void Update()
    {
        if (isLoadingScene)
            return;

        // Game Over cannot be cancelled.
        if (IsGameOver)
        {
            HandleMenuNavigation();
            return;
        }

        Keyboard keyboard = Keyboard.current;

        if (keyboard != null &&
            keyboard.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
            return;
        }

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad.startButton.wasPressedThisFrame)
            {
                TogglePause();
                return;
            }
        }

        if (IsPaused)
        {
            HandleMenuNavigation();
        }
    }

    private void HandleMenuNavigation()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard != null)
        {
            if (keyboard.upArrowKey.wasPressedThisFrame ||
                keyboard.wKey.wasPressedThisFrame)
            {
                MoveSelection(-1);
            }

            if (keyboard.downArrowKey.wasPressedThisFrame ||
                keyboard.sKey.wasPressedThisFrame)
            {
                MoveSelection(1);
            }

            if (keyboard.enterKey.wasPressedThisFrame)
            {
                ConfirmSelection();
                return;
            }
        }

        foreach (Gamepad gamepad in Gamepad.all)
        {
            if (gamepad.dpad.up.wasPressedThisFrame)
                MoveSelection(-1);

            if (gamepad.dpad.down.wasPressedThisFrame)
                MoveSelection(1);

            if (gamepad.buttonSouth.wasPressedThisFrame)
            {
                ConfirmSelection();
                return;
            }

            if (gamepad.buttonEast.wasPressedThisFrame &&
                !IsGameOver)
            {
                ResumeGame();
                return;
            }
        }
    }

    private void MoveSelection(int direction)
    {
        if (menuButtons == null || menuButtons.Length == 0)
            return;

        if (EventSystem.current != null)
        {
            GameObject selected =
                EventSystem.current.currentSelectedGameObject;

            for (int i = 0; i < menuButtons.Length; i++)
            {
                if (menuButtons[i].gameObject == selected)
                {
                    selectedIndex = i;
                    break;
                }
            }
        }

        selectedIndex =
            (selectedIndex + direction + menuButtons.Length)
            % menuButtons.Length;

        menuButtons[selectedIndex].Select();
    }

    private void ConfirmSelection()
    {
        if (menuButtons == null || menuButtons.Length == 0)
            return;

        if (EventSystem.current != null)
        {
            GameObject selected =
                EventSystem.current.currentSelectedGameObject;

            for (int i = 0; i < menuButtons.Length; i++)
            {
                if (menuButtons[i].gameObject == selected)
                {
                    selectedIndex = i;
                    break;
                }
            }
        }

        menuButtons[selectedIndex].onClick.Invoke();
    }

    public void TogglePause()
    {
        if (IsGameOver || isLoadingScene)
            return;

        if (RoomManager.Instance != null &&
            RoomManager.Instance.IsTransitioning)
        {
            return;
        }

        if (IsPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        if (IsGameOver || isLoadingScene)
            return;

        IsPaused = true;
        Time.timeScale = 0f;

        ReleasePlayerAbilities();

        pausePanel.SetActive(true);
        pausePanel2.SetActive(true);

        menuButtons = new Button[]
        {
            resumeButton,
            restartButton,
            mainMenuButton
        };

        selectedIndex = 0;
        resumeButton.Select();

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ResumeGame()
    {
        if (IsGameOver || isLoadingScene)
            return;

        IsPaused = false;
        Time.timeScale = 1f;

        pausePanel.SetActive(false);
        pausePanel2.SetActive(false);

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    public void TriggerGameOver()
    {
        if (IsGameOver || isLoadingScene)
            return;

        IsGameOver = true;
        IsPaused = true;

        Time.timeScale = 0f;

        // Stop an unfinished room transition.
        if (RoomManager.Instance != null)
        {
            RoomManager.Instance.StopAllCoroutines();
        }

        ReleasePlayerAbilities();

        // Hide the regular pause menu.
        pausePanel.SetActive(false);
        pausePanel2.SetActive(false);

        // Display the Game Over screen.
        gameOverPanel.SetActive(true);
        gameOverPanel2.SetActive(true);

        menuButtons = new Button[]
        {
            retryRoomButton,
            gameOverMainMenuButton
        };

        selectedIndex = 0;
        retryRoomButton.Select();

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Debug.Log("GAME OVER! A player has died.");
    }

    private void ReleasePlayerAbilities()
    {
        foreach (PlayerInput player in PlayerInput.all)
        {
            PlayerCharacter character =
                player.GetComponent<PlayerCharacter>();

            if (character != null)
            {
                character.ReleaseHeldAbilities();
            }
        }
    }

    public void RestartGame()
    {
        if (isLoadingScene)
            return;

        isLoadingScene = true;

        IsPaused = false;
        IsGameOver = false;
        Time.timeScale = 1f;

        // Preserve the room checkpoint.
        // Preserve characters and input devices.

        SceneManager.LoadScene("Game");
    }

    public void ReturnToMainMenu()
    {
        if (isLoadingScene)
            return;

        isLoadingScene = true;

        IsPaused = false;
        IsGameOver = false;
        Time.timeScale = 1f;

        MultiplayerSession.Clear();
        RoomCheckpoint.Clear();

        SceneManager.LoadScene("MainMenu");
    }
}
