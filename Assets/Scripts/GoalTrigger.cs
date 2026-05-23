using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    [Header("Goal Settings")]
    public bool isPlayerGoal;
    // true  = gol ke player → bot skor
    // false = gol ke bot → player skor

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip goalSFX;

    void Start()
    {
        audioSource.PlayOneShot(goalSFX);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Ball")) return;

        // Mainkan suara goal
        audioSource.PlayOneShot(goalSFX);

        // Tambah score
        if (isPlayerGoal)
            ScoreManager.Instance.BotScores();
        else
            ScoreManager.Instance.PlayerScores();

        // Reset bola
        other.GetComponent<BallController>().ResetBall();
    }
}