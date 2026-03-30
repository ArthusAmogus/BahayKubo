using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ShowQuit : MonoBehaviour
{
    public GameObject targetCanvas; // The canvas to activate/deactivate
    public float activationDelay = 0f; // Delay before activating the canvas
    public float deactivationDelay = 0f; // Delay before deactivating the canvas

    public Image buttonImage; // The button's image to change
    public Sprite pressedSprite; // The sprite to show when the button is pressed
    public Sprite originalSprite; // The original sprite of the button

    public AudioSource buttonSound; // The sound to play when the button is pressed

    public float hoverDuration = 1f; // Duration to show the pressed image before reverting
    public float quitDelay = 2f; // Delay before quitting the game

    // Method to activate the canvas with delay, image change, and sound
    public void ActivateCanvasWithDelay()
    {
        // Start the activation process with delay, image swap, and sound
        StartCoroutine(ActivateCanvasCoroutine());
    }

    // Coroutine for activating the canvas with delay, image change, and sound
    private IEnumerator ActivateCanvasCoroutine()
    {
        // Change the button image to the pressed sprite
        if (buttonImage != null && pressedSprite != null)
        {
            buttonImage.sprite = pressedSprite;
        }

        // Play the button sound
        if (buttonSound != null)
        {
            buttonSound.Play();
        }

        // Wait for hover duration before reverting the button image
        yield return new WaitForSeconds(hoverDuration);

        // Revert the button image to the original sprite
        if (buttonImage != null && originalSprite != null)
        {
            buttonImage.sprite = originalSprite;
        }

        // Wait for the specified activation delay
        if (activationDelay > 0)
        {
            yield return new WaitForSeconds(activationDelay);
        }

        // Activate the target canvas
        targetCanvas.SetActive(true);
    }

    // Method to deactivate the canvas with delay, image change, and sound
    public void DeactivateCanvasWithDelay()
    {
        // Start the deactivation process with delay, image swap, and sound
        StartCoroutine(DeactivateCanvasCoroutine());
    }

    // Coroutine for deactivating the canvas with delay, image change, and sound
    private IEnumerator DeactivateCanvasCoroutine()
    {
        // Change the button image to the pressed sprite
        if (buttonImage != null && pressedSprite != null)
        {
            buttonImage.sprite = pressedSprite;
        }

        // Play the button sound
        if (buttonSound != null)
        {
            buttonSound.Play();
        }

        // Wait for hover duration before reverting the button image
        yield return new WaitForSeconds(hoverDuration);

        // Revert the button image to the original sprite
        if (buttonImage != null && originalSprite != null)
        {
            buttonImage.sprite = originalSprite;
        }

        // Wait for the specified deactivation delay
        if (deactivationDelay > 0)
        {
            yield return new WaitForSeconds(deactivationDelay);
        }

        // Deactivate the target canvas
        targetCanvas.SetActive(false);
    }

    // Method to quit the game with a delay
    public void QuitGameWithDelay()
    {
        StartCoroutine(QuitGameCoroutine());
    }

    // Coroutine to quit the game after a delay
    private IEnumerator QuitGameCoroutine()
    {
        // Change the button image to the pressed sprite
        if (buttonImage != null && pressedSprite != null)
        {
            buttonImage.sprite = pressedSprite;
        }

        // Play the button sound
        if (buttonSound != null)
        {
            buttonSound.Play();
        }

        // Wait for hover duration before reverting the button image
        yield return new WaitForSeconds(hoverDuration);

        // Revert the button image to the original sprite
        if (buttonImage != null && originalSprite != null)
        {
            buttonImage.sprite = originalSprite;
        }

        // Wait for the specified quit delay
        yield return new WaitForSeconds(quitDelay);

        // Quit the game
        Application.Quit();

        // If running in the editor, this line stops play mode
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
