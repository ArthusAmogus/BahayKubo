using UnityEngine;
using UnityEngine.UI;

public class LoadButton : MonoBehaviour
{
    public Button loadButton; // Assign the button in the Inspector
    public DialogueManager dialogueManager; // Reference to the DialogueManager script

    void Start()
    {
        // Add listener to the button for loading dialogue
        //loadButton.onClick.AddListener(dialogueManager.LoadDialogueProgress);
    }
}
