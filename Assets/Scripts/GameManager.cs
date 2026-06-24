using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI Elements")]
    public TextMeshProUGUI timerText;
    public GameObject gameOverPanel;
    public GameObject winPanel;
    public Button restartButton;         // for game over restart
    public Button winRestartButton;      // for win restart
    public Button nextLevelButton;       // for win next level

    [Header("Pause Menu")]
    public GameObject pauseMenuPanel;    // Assign in Inspector
    public Button pauseButton;           // Optional UI pause button

    private CanvasGroup gameOverCanvasGroup;
    private CanvasGroup winCanvasGroup;

    [Header("Timer Settings")]
    public float timeLimit = 60f;
    private float timer;
    private bool isGameOver = false;
    private bool isWin = false;
    private bool isPaused = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        timer = timeLimit;

        gameOverPanel.SetActive(false);
        winPanel.SetActive(false);

        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        // Hook up original buttons
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);
        if (winRestartButton != null)
            winRestartButton.onClick.AddListener(RestartGame);
        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(NextLevel);

        // Hook up Pause button if assigned
        if (pauseButton != null)
            pauseButton.onClick.AddListener(TogglePauseMenu);

        gameOverCanvasGroup = gameOverPanel.GetComponent<CanvasGroup>();
        winCanvasGroup = winPanel.GetComponent<CanvasGroup>();
    }

    private void Update()
    {
        // Toggle pause with ESC
        if (Input.GetKeyDown(KeyCode.Escape) && !isGameOver && !isWin)
        {
            TogglePauseMenu();
        }

        if (isGameOver || isWin || isPaused) return;

        // Timer countdown
        timer -= Time.deltaTime;
        timerText.text = "Time Left: " + Mathf.Ceil(timer).ToString();

        if (timer <= 0)
            GameOver();
    }

    // ===========================
    //        PAUSE MENU
    // ===========================
    public void TogglePauseMenu()
    {
        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(true);

        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;
    }

    public void RestartFromPause()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu"); // Replace with your main menu scene name
    }

    // ===========================
    //        GAME LOGIC
    // ===========================
    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        StartCoroutine(FadeInPanel(gameOverPanel, gameOverCanvasGroup));
        StopPlayer();
    }

    public void WinGame()
    {
        if (isWin) return;
        isWin = true;

        StartCoroutine(FadeInPanel(winPanel, winCanvasGroup));
        StopPlayer();
    }

    private void StopPlayer()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
            player.StopMovement();
    }

    private IEnumerator FadeInPanel(GameObject panel, CanvasGroup canvasGroup)
    {
        panel.SetActive(true);
        if (canvasGroup == null)
            canvasGroup = panel.GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0;
        float duration = 1.5f;
        float t = 0;

        while (t < duration)
        {
            t += Time.unscaledDeltaTime; // Use unscaledDeltaTime for fade during pause
            canvasGroup.alpha = Mathf.Lerp(0, 1, t / duration);
            yield return null;
        }

        canvasGroup.alpha = 1;
    }

    // ===========================
    //        RESTART & NEXT LEVEL
    // ===========================
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        if (nextIndex < SceneManager.sceneCountInBuildSettings)
            SceneManager.LoadScene(nextIndex);
        else
        {
            Debug.Log("🏁 No more levels! Restarting...");
            SceneManager.LoadScene(0);
        }
    }
}
