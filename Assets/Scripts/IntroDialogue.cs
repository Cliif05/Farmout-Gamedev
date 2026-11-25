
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
        "I need to know what happened",
        "This cant be related to that infection that broke out can it?",
        "I cant get distracted.",
        "All this smoke cant be good for my crops",
        "I need find some of my tools and make sure everything is ok"
    };

    private int currentLine = 0;

    void Start()
    {
        currentLine = 0;

        dialoguePanel.SetActive(true);
        dialogueText.text = thoughts[currentLine];
    }

    void Update()
    {
        if (dialoguePanel == null || !dialoguePanel.activeSelf)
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
            }
        }
    }
}
