using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource uiAudioSource;

    public AudioClip clickSFX;
    public AudioClip hoverSFX;

    // =========================
    // BUTTON CLICK
    // =========================
    public void PlayButtonSound()
    {
        uiAudioSource.PlayOneShot(clickSFX);
    }

    // =========================
    // BUTTON HOVER
    // =========================
    public void PlayHoverSound()
    {
        uiAudioSource.PlayOneShot(hoverSFX);
    }

    // =========================
    // PLAY GAME
    // =========================
    public void PlayGame()
    {
        PlayButtonSound();

        SceneManager.LoadScene("GameScene");
    }

    // =========================
    // QUIT GAME
    // =========================
    public void QuitGame()
    {
        PlayButtonSound();

        Application.Quit();

        Debug.Log("Quit Game");
    }
}