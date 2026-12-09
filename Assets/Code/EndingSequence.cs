
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class EndingSequence : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public TMP_Text characterName;
    public TMP_Text dialogueText;

    [Header("Happy Ending Dialogue")]
    [TextArea(2, 5)]
    public string[] happyLines =
    {
        "Well, look at that.",
        "You actually did it, kid.",
        "Every package delivered. Every job completed.",
        "Your debt is paid. Just like we promised.",
        "Congratulations. You're free."
    };

    [Header("Happy Voice Audio")]
    public AudioSource happyVoiceSource;
    public AudioClip[] happyVoiceLines;

    [Header("Happy Music")]
    public AudioSource happyMusic;

    [Header("Betrayal Dialogue")]
    [TextArea(2, 5)]
    public string[] betrayalLines =
    {
        "Although...",
        "Did you honestly believe we'd let you leave?",
        "You've been useful. I'll give you that.",
        "But you're not walking away.",
        "That little device in your chest was never just insurance. It was a leash.",
        "Goodnight, kid."
    };

    [Header("Betrayal Voice Audio")]
    public AudioSource betrayalVoiceSource;
    public AudioClip[] betrayalVoiceLines;

    [Header("Evil Music")]
    public AudioSource evilMusic;

    [Header("Ending Sounds")]
    public AudioSource heartbeatSound;

    [Header("Ending Heart Effect")]
    public RectTransform endingHeart;
    public float heartPulseSpeed = 8f;
    public float heartPulseAmount = 0.2f;

    [Header("Text Settings")]
    public float typingSpeed = 0.04f;
    public float delayBetweenLines = 1.5f;
    public float happyEndingPause = 5f;

    [Header("Screen Fade")]
    public Image fadeImage;
    public float fadeSpeed = 1f;

    [Header("End Screen")]
    public GameObject endScreen;

    private bool endingStarted = false;

    // Automatically starts when you press Play.
    void Start()
    {
        StartEnding();
    }

    public void StartEnding()
    {
        if (endingStarted)
            return;

        endingStarted = true;
        StartCoroutine(PlayEnding());
    }

    IEnumerator PlayEnding()
    {
        // Pause gameplay.
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        if (endScreen != null)
            endScreen.SetActive(false);

        // Prepare the heart.
        if (endingHeart != null)
        {
            endingHeart.gameObject.SetActive(true);
            endingHeart.localScale = Vector3.one;

            Image heartImage = endingHeart.GetComponent<Image>();

            if (heartImage != null)
            {
                Color color = heartImage.color;
                color.a = 1f;
                heartImage.color = color;
            }
        }

        // Start happy music.
        if (evilMusic != null)
            evilMusic.Stop();

        if (happyMusic != null)
            happyMusic.Play();

        // HAPPY DIALOGUE.
        yield return StartCoroutine(
            ShowLines(happyLines, happyVoiceSource, happyVoiceLines)
        );

        yield return new WaitForSecondsRealtime(happyEndingPause);

        // Stop happy music.
        if (happyMusic != null)
            happyMusic.Stop();

        yield return new WaitForSecondsRealtime(1f);

        // Start evil music.
        if (evilMusic != null)
            evilMusic.Play();

        // BETRAYAL DIALOGUE.
        yield return StartCoroutine(
            ShowLines(betrayalLines, betrayalVoiceSource, betrayalVoiceLines)
        );

        // Start heartbeat.
        if (heartbeatSound != null)
            heartbeatSound.Play();

        // Heart beats faster and disappears.
        yield return StartCoroutine(EndingHeartEffect());

        if (heartbeatSound != null)
            heartbeatSound.Stop();

        // Fade screen to black.
        yield return StartCoroutine(FadeToBlack());

        // Hide dialogue.
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        // Show THE END.
        if (endScreen != null)
            endScreen.SetActive(true);

        Debug.Log("THE END");
    }

    IEnumerator ShowLines(
        string[] lines,
        AudioSource audioSource,
        AudioClip[] audioClips)
    {
        if (lines == null)
            yield break;

        for (int i = 0; i < lines.Length; i++)
        {
            if (characterName != null)
                characterName.text = "Adam Smasher";

            if (dialogueText != null)
                dialogueText.text = "";

            // Play matching voice recording.
            if (audioSource != null &&
                audioClips != null &&
                i < audioClips.Length &&
                audioClips[i] != null)
            {
                audioSource.clip = audioClips[i];
                audioSource.Play();
            }

            // Type dialogue one letter at a time.
            foreach (char letter in lines[i])
            {
                if (dialogueText != null)
                    dialogueText.text += letter;

                yield return new WaitForSecondsRealtime(typingSpeed);
            }

            // Wait for voice recording to finish.
            if (audioSource != null && audioSource.isPlaying)
            {
                while (audioSource.isPlaying)
                    yield return null;
            }

            yield return new WaitForSecondsRealtime(delayBetweenLines);
        }
    }

    IEnumerator EndingHeartEffect()
    {
        if (endingHeart == null)
            yield break;

        Image heartImage = endingHeart.GetComponent<Image>();

        if (heartImage == null)
            yield break;

        Vector3 originalScale = endingHeart.localScale;
        Color originalColor = heartImage.color;

        float elapsed = 0f;

        // Heart beats faster and faster.
        while (elapsed < 4f)
        {
            elapsed += Time.unscaledDeltaTime;

            float speed = Mathf.Lerp(
                heartPulseSpeed,
                25f,
                elapsed / 4f
            );

            float pulse = 1f +
                Mathf.Sin(Time.unscaledTime * speed) * heartPulseAmount;

            endingHeart.localScale = originalScale * pulse;

            yield return null;
        }

        // Heart suddenly expands and fades.
        elapsed = 0f;

        while (elapsed < 0.3f)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / 0.3f);

            endingHeart.localScale = Vector3.Lerp(
                originalScale,
                originalScale * 4f,
                progress
            );

            Color faded = originalColor;
            faded.a = 1f - progress;
            heartImage.color = faded;

            yield return null;
        }

        endingHeart.gameObject.SetActive(false);
    }

    IEnumerator FadeToBlack()
    {
        if (fadeImage == null)
            yield break;

        fadeImage.gameObject.SetActive(true);

        Color color = fadeImage.color;
        color.a = 0f;
        fadeImage.color = color;

        while (color.a < 1f)
        {
            color.a += fadeSpeed * Time.unscaledDeltaTime;
            color.a = Mathf.Clamp01(color.a);

            fadeImage.color = color;

            yield return null;
        }
    }
}
