
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class RadioDialogue : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [Header("Radio Audio")]
    public AudioSource radioStaticSource;

    private string[] recording =
    {
        "Attention to anyone hearing this!",
        "The infection outbreak has become too much to handle.",
        "Please make your way to the city centre for safe extraction.",
        "Repeat: proceed to the city centre. This may be your last chance."
    };

    private int currentLine;
    private bool dialogueActive;

    private void Start()
    {
        dialoguePanel.SetActive(false);
    }

    public void PlayRecording()
    {
        if (dialogueActive)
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
        if (!dialogueActive || Keyboard.current == null)
            return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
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
            }
        }
    }
}
