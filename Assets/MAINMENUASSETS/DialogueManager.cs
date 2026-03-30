using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public string[] dialogues; //mga array
    public int currentDialogueIndex; //dialogue tracker
    public Text dialogueText; //Reference to UI text component to display dialogues

    public void SaveDialogueProgress()
    {
        PlayerPrefs.SetInt("DialogueIndex", currentDialogueIndex);
        PlayerPrefs.Save();
        Debug.Log("Dialogue Progress Saved at index: " + currentDialogueIndex);
    }

    public void LoadDialogueProgress()
    {
        if (PlayerPrefs.HasKey("DialogueIndex"))
        {
            currentDialogueIndex = PlayerPrefs.GetInt("DialogueIndex");
            dialogueText.text = dialogues[currentDialogueIndex]; 
            Debug.Log("Dialogue Progress Loaded at index: " + currentDialogueIndex);
        }
        else
        {
            Debug.Log("No saved dialogue progress found.");
        }
    }

    public void DisplayNextDialogue()
    {
        if (currentDialogueIndex < dialogues.Length - 1)
        {
            currentDialogueIndex++;
            dialogueText.text = dialogues[currentDialogueIndex];
        }
        else
        {
            Debug.Log("End of dialogue.");
        }
    }
}
