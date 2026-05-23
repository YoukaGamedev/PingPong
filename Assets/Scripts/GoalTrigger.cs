using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public bool isPlayerGoal; // true = gol ke gawang player (bot yg skor)
                              // false = gol ke gawang bot (player yg skor)

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball")) return;

        if (isPlayerGoal)
            ScoreManager.Instance.BotScores();  // Bola masuk sisi player → bot poin
        else
            ScoreManager.Instance.PlayerScores(); // Bola masuk sisi bot → player poin

        other.GetComponent<BallController>().ResetBall();
    }
}