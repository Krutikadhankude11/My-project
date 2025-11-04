using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeManager : MonoBehaviour
{
    [Header("Fade Settings")]
    public Image fadeImage;
    public float fadeDuration = 1.5f;
    public AudioSource fadeSound;

    void Start()
    {
        // Ensure fade starts fully black
        if (fadeImage != null)
        {
            Color c = fadeImage.color;
            c.a = 1f; // full black
            fadeImage.color = c;
        }

        // Run the initial fade-in
        StartCoroutine(FadeIn());
    }

    public IEnumerator FadeIn()
    {
        if (fadeSound != null) fadeSound.Play();

        Color color = fadeImage.color;
        float t = fadeDuration;

        while (t > 0)
        {
            t -= Time.deltaTime;
            color.a = Mathf.Clamp01(t / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }

        if (fadeSound != null) fadeSound.Stop();
    }

    public IEnumerator FadeOut()
    {
        if (fadeSound != null) fadeSound.Play();

        Color color = fadeImage.color;
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            color.a = Mathf.Clamp01(t / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }
    }
}