
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class FirstPlantDialogue : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [Header("Dialogue Voice Audio")]
    public AudioSource firstPlantVoiceAudio;

    private string[] thoughts =
    {
        "Okay... now that I know I can grow crops...",
        "I should make my way to the city.",
        "Maybe there are still people there."
    };

    private int currentLine = 0;
    private bool dialogueActive = false;

    private static bool hasPlayedThisSession = false;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetDialogue()
    {
        hasPlayedThisSession = false;
    }

    private void Start()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }

    public void StartDialogue()
    {
        if (hasPlayedThisSession || dialogueActive)
            return;

        if (dialoguePanel == null || dialogueText == null)
        {
            Debug.LogWarning("First Plant Dialogue UI references are missing.");
            return;
        }

        hasPlayedThisSession = true;
        currentLine = 0;
        dialogueActive = true;

        dialoguePanel.SetActive(true);
        dialogueText.text = thoughts[currentLine];

        if (firstPlantVoiceAudio != null)
            firstPlantVoiceAudio.Play();
    }

    private void Update()
    {
        if (!dialogueActive || Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            currentLine++;

            if (currentLine < thoughts.Length)
            {
                dialogueText.text = thoughts[currentLine];
            }
            else
            {
                dialoguePanel.SetActive(false);
                dialogueActive = false;

                if (firstPlantVoiceAudio != null)
                    firstPlantVoiceAudio.Stop();
            }
        }
    }
}
