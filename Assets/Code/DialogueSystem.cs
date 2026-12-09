
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class DialogueSystem : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public Image characterPortrait;
    public TMP_Text characterName;
    public TMP_Text dialogueText;

    [Header("Intro Dialogue")]
    public bool playOnLevelStart = true;
    public string introCharacterName = "Adam Smasher";
    public Sprite introPortrait;

    [TextArea(2, 5)]
    public string[] introLines;

    [Header("Voice Audio")]
    public AudioSource voiceSource;
    public AudioClip[] voiceLines;

    [Header("Background Music")]
    public AudioSource backgroundMusic;

    [Header("Typing Settings")]
    public float typingSpeed = 0.04f;
    public float delayBetweenLines = 0.3f;

    private float previousTimeScale = 1f;
    private int currentLine;

    void Start()
    {
        dialoguePanel.SetActive(false);

        if (playOnLevelStart)
        {
            StartDialogue(
                introCharacterName,
                introPortrait,
                introLines
            );
        }
    }

    public void StartDialogue(
        string name,
        Sprite portrait,
        string[] lines)
    {
        if (lines == null || lines.Length == 0)
            return;

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        // Stop background music
        if (backgroundMusic != null)
        {
            backgroundMusic.Stop();
        }

        characterName.text = name;
        characterPortrait.sprite = portrait;

        currentLine = 0;
        dialogueText.text = "";

        dialoguePanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(PlayDialogue(lines));
    }

    IEnumerator PlayDialogue(string[] lines)
    {
        while (currentLine < lines.Length)
        {
            dialogueText.text = "";

            // Play voice audio
            if (voiceSource != null &&
                voiceLines != null &&
                currentLine < voiceLines.Length &&
                voiceLines[currentLine] != null)
            {
                voiceSource.clip = voiceLines[currentLine];
                voiceSource.Play();
            }

            // Type the text
            foreach (char letter in lines[currentLine])
            {
                dialogueText.text += letter;

                yield return new WaitForSecondsRealtime(
                    typingSpeed
                );
            }

            // Wait for voice audio to finish
            if (voiceSource != null && voiceSource.isPlaying)
            {
                while (voiceSource.isPlaying)
                {
                    yield return null;
                }
            }

            yield return new WaitForSecondsRealtime(
                delayBetweenLines
            );

            currentLine++;
        }

        FinishDialogue();
    }

    void FinishDialogue()
    {
        if (voiceSource != null)
            voiceSource.Stop();

        dialogueText.text = "";
        characterName.text = "";
        characterPortrait.sprite = null;

        dialoguePanel.SetActive(false);

        // Resume gameplay
        Time.timeScale = previousTimeScale;

        // Turn background music back on
        if (backgroundMusic != null)
        {
            backgroundMusic.Play();
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        Debug.Log("Dialogue finished!");
    }
}
