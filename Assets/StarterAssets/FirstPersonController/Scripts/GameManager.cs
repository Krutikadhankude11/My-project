using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public GameObject player;
    public GameObject introCanvas;
    public GameObject introPanel;
    public GameObject quizPanel;

    [Header("Cameras")]
    public GameObject introCamera;
    public GameObject playerCamera;

    [Header("Fade Manager")]
    public FadeManager fadeManager;

    [Header("Audio Sources")]
    public AudioSource introAudio;   // ?? Calm narration before game starts
    public AudioSource winAudio;     // ?? Victory voice at the end

    [Header("Timer UI")]
    public Slider progressBar;
    public TextMeshProUGUI timerText;

    [Header("Game Settings")]
    public float totalTime = 90f; // seconds for the player to power the city
    private float remainingTime;
    private bool gameRunning = false;

    void Start()
    {
        player.SetActive(false);
        playerCamera.SetActive(false);

        introCanvas.SetActive(true);
        introPanel.SetActive(true);
        quizPanel.SetActive(false);
        introCamera.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Stop all audios from auto-playing
        if (introAudio != null) introAudio.Stop();
        if (winAudio != null) winAudio.Stop();

        if (progressBar != null)
        {
            progressBar.gameObject.SetActive(false);
            progressBar.value = 1;
        }

        if (timerText != null)
            timerText.text = "";
    }

    // Called when "Start Quiz" is clicked
    public void StartQuiz()
    {
        introPanel.SetActive(false);
        quizPanel.SetActive(true);
    }

    // Called when "Proceed to Game" is clicked
    public void StartGame()
    {
        StartCoroutine(StartGameSequence());
    }

    private IEnumerator StartGameSequence()
    {
        // ? Play calm narration only when the game actually starts
        if (introAudio != null)
            introAudio.Play();

        // Fade out and switch cameras
        yield return StartCoroutine(fadeManager.FadeOut());

        introCanvas.SetActive(false);
        introCamera.SetActive(false);
        player.SetActive(true);
        playerCamera.SetActive(true);

        yield return StartCoroutine(fadeManager.FadeIn());

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        StartGameTimer();
    }

    private void StartGameTimer()
    {
        gameRunning = true;
        remainingTime = totalTime;

        if (progressBar != null)
        {
            progressBar.gameObject.SetActive(true);
            progressBar.value = 1;
        }

        StartCoroutine(GameTimer());
    }

    private IEnumerator GameTimer()
    {
        while (remainingTime > 0 && gameRunning)
        {
            remainingTime -= Time.deltaTime;

            if (progressBar != null)
                progressBar.value = remainingTime / totalTime;

            if (timerText != null)
                timerText.text = $"{Mathf.CeilToInt(remainingTime)}s";

            yield return null;
        }

        if (gameRunning)
        {
            // ? Time ran out ? restart
            OnGameOver();
        }
    }

    public void OnCityPowered()
    {
        if (!gameRunning) return;

        gameRunning = false;

        // Stop intro audio smoothly
        StartCoroutine(FadeOutAudio(introAudio, 1.5f));

        // ?? Play win voice
        if (winAudio != null)
            winAudio.Play();

        // Stop timer UI
        if (progressBar != null)
            progressBar.gameObject.SetActive(false);

        if (timerText != null)
            timerText.text = "CITY POWERED!";

        // Fade out and restart after a few seconds
        StartCoroutine(RestartGameAfterDelay(5f));
    }

    private void OnGameOver()
    {
        gameRunning = false;

        if (timerText != null)
            timerText.text = "? Time’s up! Try again.";

        StartCoroutine(RestartGameAfterDelay(3f));
    }

    private IEnumerator RestartGameAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        yield return StartCoroutine(fadeManager.FadeOut());
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private IEnumerator FadeOutAudio(AudioSource audioSource, float duration)
    {
        if (audioSource == null) yield break;

        float startVolume = audioSource.volume;
        float time = 0;

        while (time < duration)
        {
            time += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0, time / duration);
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = startVolume;
    }
}
