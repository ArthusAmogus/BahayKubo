using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class SecondButtonHandler : MonoBehaviour
{
    public Image secondButtonImage; // Reference to the second button's Image component
    public Sprite secondButtonPressedSprite; // The sprite to show when the second button is pressed
    public Sprite secondButtonOriginalSprite; // The original sprite of the second button
    public float secondButtonHoverDuration = 2f; // Duration the second button's pressed image will be displayed
    public AudioSource buttonClickSound; // Reference to the button sound

    // Method to handle the Second button press
    public void SecondButtonPressed()
    {
        // Play button click sound
        if (buttonClickSound != null)
        {
            buttonClickSound.Play();
        }

        // Start the image swap coroutine for the second button
        StartCoroutine(SwapSecondButtonImage());
    }

    // Coroutine to swap the second button image for a hover effect
    private IEnumerator SwapSecondButtonImage()
    {
        // Change the second button image to the pressed sprite
        secondButtonImage.sprite = secondButtonPressedSprite;

        // Wait for the specified hover duration
        yield return new WaitForSeconds(secondButtonHoverDuration);

        // Revert the second button image back to the original sprite
        secondButtonImage.sprite = secondButtonOriginalSprite;
    }
}