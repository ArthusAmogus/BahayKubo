using UnityEngine;
using System.Collections;

public class PotScript : MonoBehaviour
{
    public string[] requiredTags; // Array of tags in the correct order
    public GameObject completionObject; // GameObject to activate after correct images are dragged
    private int currentTagIndex = 0; // Track the current tag we are waiting for
    public float activationDelay = 2.0f; // Delay time in seconds

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Something entered the pot: " + other.tag); // Check what enters the trigger

        // Check if the dragged image has the correct tag in the sequence
        if (other.CompareTag(requiredTags[currentTagIndex]))
        {
            // Destroy the dragged image
            Destroy(other.gameObject);

            // Move to the next tag in the sequence
            currentTagIndex++;
            Debug.Log("Correct ingredient added: " + other.tag);

            // Check if all images have been dragged correctly
            if (currentTagIndex >= requiredTags.Length)
            {
                // Start the coroutine to delay the activation of the completion object
                StartCoroutine(ActivateCompletionObjectWithDelay());
            }
        }
        else
        {
            // Optional: Handle incorrect tag (e.g., give feedback)
            Debug.Log("Incorrect ingredient! Expected: " + requiredTags[currentTagIndex]);
        }
    }

    // Coroutine to activate the object after a delay
    IEnumerator ActivateCompletionObjectWithDelay()
    {
        Debug.Log("All ingredients added correctly! Activating in " + activationDelay + " seconds...");

        // Wait for the specified delay time
        yield return new WaitForSeconds(activationDelay);

        // Activate the final GameObject
        completionObject.SetActive(true);
        Debug.Log("Completion object activated!");
    }
}
