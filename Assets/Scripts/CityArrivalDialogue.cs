
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class CityArrivalDialogue : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [Header("Dialogue Voice Audio")]
    public AudioSource cityArrivalVoiceAudio;

    private string[] thoughts =
    {
        "What the hell...? Where is everyone?",
        "Why is everything destroyed? What happened here?",
        "There has to be someone left. I need to find out what's going on.",
        "I should get to the last building at the end of the road, thats the military base.",
        "Surely theres someone there that can explain all this."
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

        if (hasPlayedThisSession)
            return;

        StartDialogue();
    }

    private void StartDialogue()
    {
        if (dialoguePanel == null || dialogueText == null)
        {
            Debug.LogWarning("City Arrival Dialogue UI references are missing.");
            return;
        }

        hasPlayedThisSession = true;
        currentLine = 0;
        dialogueActive = true;

        dialoguePanel.SetActive(true);
        dialogueText.text = thoughts[currentLine];

        if (cityArrivalVoiceAudio != null)
            cityArrivalVoiceAudio.Play();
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

                if (cityArrivalVoiceAudio != null)
                    cityArrivalVoiceAudio.Stop();
            }
        }
    }
}
