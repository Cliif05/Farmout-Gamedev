
using UnityEngine;
using TMPro;

public class RadiationDiscoveryDialogue : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    private string[] thoughts =
    {
        "Radiation...? That can't be right...",
        "But how? How is the soil contaminated?",
        "I need to find something to get rid of this radiation before I can grow anything.",
        "The shop... through that tunnel.",
        "Surely they'll have the supplies I need.",
        "I should head there and see what I can find."
    };

    private int currentLine = 0;
    private bool dialogueActive = false;

    public void StartDiscoveryDialogue()
    {
        if (dialogueActive)
            return;

        currentLine = 0;
        dialogueActive = true;

        dialoguePanel.SetActive(true);
        dialogueText.text = thoughts[currentLine];
    }

    private void Update()
    {
        if (!dialogueActive)
            return;

        if (Input.GetKeyDown(KeyCode.Space))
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
            }
        }
    }
}
