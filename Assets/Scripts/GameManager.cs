using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Win UI")]
    public GameObject winPanel;
    public TextMeshProUGUI winText;
    public TextMeshProUGUI winTextShadow;

    [Header("Pause UI")]
    public GameObject pausePanel;

    [Header("Audio")]
    public AudioSource uiAudioSource;

    public AudioClip pauseOpenSFX;
    public AudioClip pauseCloseSFX;
    public AudioClip buttonClickSFX;
    public AudioClip hoverSFX;
    public AudioClip winSFX;

    private BallController ball;
    private bool isPaused = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ball = FindAnyObjectByType<BallController>();

        winPanel.SetActive(false);
        pausePanel.SetActive(false);

        Time.timeScale = 1f;
    }

    void Update()
    {
        // ESC untuk pause/resume
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    // =========================
    // WIN SCREEN
    // =========================
    public void ShowWinScreen(string message)
    {
        // Mainkan suara menang
        uiAudioSource.PlayOneShot(winSFX);

        winPanel.SetActive(true);
        winText.text = message;
        winTextShadow.text = message;

        // Hentikan bola
        Rigidbody2D rb =
            FindAnyObjectByType<BallController>().GetComponent<Rigidbody2D>();

        rb.linearVelocity = Vector2.zero;

        Time.timeScale = 0f;
    }

    // =========================
    // PAUSE SYSTEM
    // =========================
    public void PauseGame()
    {
        uiAudioSource.PlayOneShot(pauseOpenSFX);

        pausePanel.SetActive(true);

        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        uiAudioSource.PlayOneShot(pauseCloseSFX);

        pausePanel.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;
    }

    // =========================
    // BUTTON SOUND
    // =========================
    public void PlayButtonSound()
    {
        uiAudioSource.PlayOneShot(buttonClickSFX);
    }

    // =========================
    // HOVER SOUND
    // =========================
    public void PlayHoverSound()
    {
        uiAudioSource.PlayOneShot(hoverSFX);
    }

    // =========================
    // SCENE MANAGEMENT
    // =========================
    public void RestartGame()
    {
        PlayButtonSound();

        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene");
    }

    public void GoToMainMenu()
    {
        PlayButtonSound();

        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}