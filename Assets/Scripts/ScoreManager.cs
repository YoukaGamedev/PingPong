using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public TextMeshProUGUI playerScoreText;
    public TextMeshProUGUI botScoreText;
    public int maxScore = 7; // Skor untuk menang

    private int playerScore = 0;
    private int botScore = 0;

    void Awake()
    {
        Instance = this;
    }

    public void PlayerScores()
    {
        playerScore++;
        UpdateUI();
        CheckWin();
    }

    public void BotScores()
    {
        botScore++;
        UpdateUI();
        CheckWin();
    }

    void UpdateUI()
    {
        playerScoreText.text = playerScore.ToString();
        botScoreText.text = botScore.ToString();
    }

    void CheckWin()
    {
        if (playerScore >= maxScore)
            GameManager.Instance.ShowWinScreen("PLAYER WINS!");
        else if (botScore >= maxScore)
            GameManager.Instance.ShowWinScreen("BOT WINS!");
    }

    public void ResetScore()
    {
        playerScore = 0;
        botScore = 0;
        UpdateUI();
    }
}