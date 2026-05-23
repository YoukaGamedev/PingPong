using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject winPanel;
    public TextMeshProUGUI winText;
    private BallController ball;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        ball = FindAnyObjectByType<BallController>();
        winPanel.SetActive(false);
    }

    public void ShowWinScreen(string message)
    {
        winPanel.SetActive(true);
        winText.text = message;
        // Hentikan bola
        FindAnyObjectByType<BallController>().GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}