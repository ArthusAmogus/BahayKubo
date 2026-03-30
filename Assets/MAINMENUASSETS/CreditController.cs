using UnityEngine;
using UnityEngine.UI;

public class CreditController : MonoBehaviour
{
    public GameObject[] contentPages; // Array of all content pages (texts and images)
    public Button nextButton;
    public Button previousButton;

    private int currentIndex = 0;

    void Start()
    {
        UpdateContent(); // Initialize the first content page as active
    }

    // Function to move to the next page
    public void ShowNextContent()
    {
        if (currentIndex < contentPages.Length - 1)
        {
            currentIndex++;
            UpdateContent();
        }
    }

    // Function to move to the previous page
    public void ShowPreviousContent()
    {
        if (currentIndex > 0)
        {
            currentIndex--;
            UpdateContent();
        }
    }

    // Update which content is active based on the current index
    private void UpdateContent()
    {
        for (int i = 0; i < contentPages.Length; i++)
        {
            contentPages[i].SetActive(i == currentIndex);
        }

        // Enable/disable buttons based on the content position
        nextButton.interactable = currentIndex < contentPages.Length - 1;
        previousButton.interactable = currentIndex > 0;
    }
}
