
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class CityRadioDialogue : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    private string[] recording =
    {
        "This is an emergency command transmission.",
        "If anyone is still receiving this message, listen carefully.",
        "The infection has spread beyond the containment zones.",
        "Civilian evacuation efforts have failed.",
        "We are losing control of the situation.",
        "The President has authorised the final containment protocol.",
        "Military forces are preparing to strike against the infected regions.",
        "The objective is to prevent the infection from crossing the border and spreading",
        "God help anyone still living in those areas.",
        "We have been ordered to withdraw all remaining personnel.",
        "There will be no further rescue operations.",
        "May God forgive us."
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
