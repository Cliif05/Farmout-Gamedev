
using UnityEngine;

public class EmergencyRadio : MonoBehaviour
{
    public RadioDialogue radioDialogue;
    public CityRadioDialogue cityRadioDialogue;

    public bool HasPlayed { get; private set; }

    public void Play()
    {
        if (HasPlayed)
            return;

        if (cityRadioDialogue != null)
        {
            HasPlayed = true;
            cityRadioDialogue.PlayRecording();
        }
        else if (radioDialogue != null)
        {
            HasPlayed = true;
            radioDialogue.PlayRecording();
        }
    }
}
