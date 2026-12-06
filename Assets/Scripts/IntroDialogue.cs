
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class IntroDialogue : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [Header("Opening Voice Audio")]
    public AudioSource openingVoiceAudio;

    private string[] thoughts =
    {
        "PRESS SPACE TO ADVANCE DIALOGUE!",
        "Wha... What happened?",
        "My ears... they wont stop ringing",
        "Why am i on the floor?",
        "Why cant i remeber anything?",
        "coughing...",
        "All this damn dust, i cant see a thing.",
        "I need to get up",
        "I need to know what happened",
        "This cant be related to that infection that broke out can it?",
        "I cant get distracted.",
        "All this smoke cant be good for my crops",
        "I need find some of my tools and make sure everything is ok.",
        "HOLD SHIFT TO RUN!",
        "PRESS TAB TO VIEW INVENTORY"
    };

    private int currentLine = 0;

    private static bool hasPlayedThisSession = false;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetIntro()
    {
        hasPlayedThisSession = false;
    }

    void Start()
    {
        if (hasPlayedThisSession)
        {
            dialoguePanel.SetActive(false);
            return;
        }

        hasPlayedThisSession = true;
        currentLine = 0;

        dialoguePanel.SetActive(true);
        dialogueText.text = thoughts[currentLine];

       
        if (openingVoiceAudio != null)
        {
            openingVoiceAudio.Play();
        }
    }

    void Update()
    {
        if (dialoguePanel == null || !dialoguePanel.activeSelf)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            currentLine++;

            if (currentLine < thoughts.Length)
            {
                dialogueText.text = thoughts[currentLine];
            }
            else
            {
                dialoguePanel.SetActive(false);
            }
        }
    }
}
