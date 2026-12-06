
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class CityRadioDialogue : MonoBehaviour
{
    [Header("Military Recording")]
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [Header("Player Reaction")]
    public GameObject reactionPanel;
    public TMP_Text reactionText;

    [Header("Radio Audio")]
    public AudioSource radioStaticSource;

    [Header("Player Reaction Voiceover")]
    public AudioSource reactionVoiceAudio;

    private string[] recording =
    {
        "This is an emergency command transmission.",
        "If anyone is still receiving this message, listen carefully.",
        "The infection has spread beyond the containment zones.",
        "Civilian evacuation efforts have failed.",
        "We are losing control of the situation.",
        "The President has authorised the final containment protocol.",
        "Military forces are preparing to strike against the infected regions.",
        "The objective is to prevent the infection from crossing the border and spreading.",
        "God help anyone still living in those areas.",
        "We have been ordered to withdraw all remaining personnel.",
        "There will be no further rescue operations.",
        "May God forgive us."
    };

    private string[] playerReaction =
    {
        "Oh my God... they... they bombed the city.",
        "Am I the only one left? No... I can't be.",
        "I have to stay alive.",
        "I need to keep growing food and try to find others.",
        "I should make my way back to through the city to get back to the farm.",
        "There should be items and tools i can used scattered throughout the city.",
        "I should try find some now or come back later for them"
    };

    private int currentLine;
    private bool dialogueActive;
    private bool reactionActive;

    private void Start()
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (reactionPanel != null)
            reactionPanel.SetActive(false);
    }

    public void PlayRecording()
    {
        if (dialogueActive || reactionActive)
            return;

        currentLine = 0;
        dialogueActive = true;

        
        if (radioStaticSource != null)
        {
            radioStaticSource.Play();
        }

        dialoguePanel.SetActive(true);
        dialogueText.text = recording[currentLine];
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (dialogueActive &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            currentLine++;

            if (currentLine < recording.Length)
            {
                dialogueText.text = recording[currentLine];
            }
            else
            {
                dialoguePanel.SetActive(false);
                dialogueActive = false;

                if (radioStaticSource != null)
                    radioStaticSource.Stop();

                StartPlayerReaction();
            }

            return;
        }

        if (reactionActive &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            currentLine++;

            if (currentLine < playerReaction.Length)
            {
                reactionText.text = playerReaction[currentLine];
            }
            else
            {
                reactionPanel.SetActive(false);
                reactionActive = false;

                if (reactionVoiceAudio != null)
                    reactionVoiceAudio.Stop();
            }
        }
    }

    private void StartPlayerReaction()
    {
        Debug.Log("CITY RADIO FINISHED - STARTING PLAYER REACTION");

        if (reactionPanel == null || reactionText == null)
        {
            Debug.LogError("PLAYER REACTION PANEL OR TEXT IS NOT ASSIGNED!");
            return;
        }

        currentLine = 0;
        reactionActive = true;

        reactionPanel.SetActive(true);
        reactionText.text = playerReaction[currentLine];

        // Play the player's voiceover when the reaction begins.
        if (reactionVoiceAudio != null)
        {
            reactionVoiceAudio.Play();
        }

        Debug.Log("PLAYER REACTION PANEL ACTIVATED!");
    }
}
