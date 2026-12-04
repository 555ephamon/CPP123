using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class CanvasManager : MonoBehaviour
{
    private enum MenuType
    {
        MainMenu,
        SettingsMenu,
        PauseMenu,
        GameOverMenu,
        None
    }

    [Header("Main Menu UI Elements")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;    
    [SerializeField] private Button backButton;

    [Header("Pause Menu UI Elements")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button pauseMainMenuButton;
    [SerializeField] private Button pauseQuitButton;

    [Header("Game Over UI Elements")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button gameOverMainMenuButton;
    [SerializeField] private Button gameOverQuitButton;


    [Header("In-Game UI")]
    [SerializeField] private TMP_Text livesText;

    [Header("Menu References")]
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject settingsMenu;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject gameOverMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (startButton)
            startButton.onClick.AddListener(StartNewGame);
        if (settingsButton)
            settingsButton.onClick.AddListener(() => SetMenu(MenuType.SettingsMenu));
        if (quitButton)
            quitButton.onClick.AddListener(QuitButtonClicked);
        if (backButton)
            backButton.onClick.AddListener(() => SetMenu(MenuType.MainMenu));

        if (resumeButton)
            resumeButton.onClick.AddListener(() => SetMenu(MenuType.None));
        if (pauseMainMenuButton)
            pauseMainMenuButton.onClick.AddListener(() => SceneManager.LoadScene("Title"));
        if (pauseQuitButton)
            pauseQuitButton.onClick.AddListener(QuitButtonClicked);

        if (restartButton)
            restartButton.onClick.AddListener(StartNewGame);
        if (gameOverMainMenuButton)
            gameOverMainMenuButton.onClick.AddListener(() => SceneManager.LoadScene("Title"));
        if (gameOverQuitButton)
            gameOverQuitButton.onClick.AddListener(QuitButtonClicked);
        if (GameManager.Instance != null)
            GameManager.Instance.OnGameOver.AddListener(() => SetMenu(MenuType.GameOverMenu));

        if (livesText)
        {
            livesText.text = $"Lives: {GameManager.Instance.lives}";
            GameManager.Instance.OnLivesChanged.AddListener((lives) => livesText.text = $"Lives: {lives}"); // Subscribe to the OnLivesChanged event
        } 
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!pauseMenu) return; //early return if pauseMenu is not assigned - this prevents input from being checked if the pauseMenu is not assigned. HINT: Think about where you can use this pattern to prevent other inputs from happening...

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (pauseMenu.activeSelf)
            {
                SetMenu(MenuType.None);
            }
            else
            {
                SetMenu(MenuType.PauseMenu);
            }
        }
    }

    void QuitButtonClicked()
    {
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #else
        Application.Quit();
    #endif
    }

    private void OnDestroy()
    {
        if (startButton)
            startButton.onClick.RemoveAllListeners();
        if (settingsButton)
            settingsButton.onClick.RemoveAllListeners();
        if (quitButton)
            quitButton.onClick.RemoveAllListeners();
        if (backButton)
            backButton.onClick.RemoveAllListeners();
        if (resumeButton)
            resumeButton.onClick.RemoveAllListeners();
        if (pauseMainMenuButton)
            pauseMainMenuButton.onClick.RemoveAllListeners();
        if (pauseQuitButton)
            pauseQuitButton.onClick.RemoveAllListeners();
        if(restartButton)
            restartButton.onClick.RemoveAllListeners();
        if (gameOverMainMenuButton)
            gameOverMainMenuButton.onClick.RemoveAllListeners();
        if (gameOverQuitButton)
            gameOverQuitButton.onClick.RemoveAllListeners();

        if (livesText)
            GameManager.Instance.OnLivesChanged.RemoveAllListeners();
    }

    void SetMenu(MenuType type)
    {
        if (mainMenu) mainMenu.SetActive(type == MenuType.MainMenu);
        if (settingsMenu) settingsMenu.SetActive(type == MenuType.SettingsMenu);
        if (pauseMenu) pauseMenu.SetActive(type == MenuType.PauseMenu);
        if (gameOverMenu) gameOverMenu.SetActive(type == MenuType.GameOverMenu);
    }
    void StartNewGame()
    {
        Time.timeScale = 1f;
        GameManager.Instance.ResetGame();
        SceneManager.LoadScene("Game");
    }
}