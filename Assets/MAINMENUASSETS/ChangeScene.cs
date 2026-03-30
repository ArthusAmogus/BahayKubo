using UnityEngine;
using UnityEngine.SceneManagement; // Include this for scene management
using UnityEngine.UI; // Include this for UI components
using System.Collections; // Include this for using coroutines

public class ChangeScene : MonoBehaviour
{
    public Button button; // Assign the button in the Inspector
    public string sceneToLoad; // The name of the scene you want to load
    public float delay = 2f; // Delay before loading the scene, default is 2 seconds

    void Start()
    {
        // Add a listener to the button to detect clicks
        button.onClick.AddListener(OnButtonClick);
    }

    void OnButtonClick()
    {
        // Start the coroutine to add a delay before changing the scene
        StartCoroutine(LoadSceneWithDelay());
    }

    IEnumerator LoadSceneWithDelay()
    {
        // Wait for the specified delay time
        yield return new WaitForSeconds(delay);

        // Load the specified scene after the delay
        SceneManager.LoadScene(sceneToLoad);
    }
}
