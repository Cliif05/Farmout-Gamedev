
using UnityEngine;
using TMPro;

public class IntroDialogue : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    private string[] thoughts =
    {
        "Wha... What happened?",
        "My ears... they wont stop ringing",
        "Why am i on the floor?",
        "Why cant i remeber anything?",
        "coughing...",
        "All this damn dust, i cant see a thing.",
        "I need to get up",
        "I need to know what happened"
    };

    private int currentLine = 0;

    void Start()
    {
        dialoguePanel.SetActive(true);
        dialogueText.text = thoughts[currentLine];
    }

    void Update()
    {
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
            }
        }
    }
}
