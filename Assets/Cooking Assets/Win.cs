using UnityEngine;
using UnityEngine.SceneManagement; // Include this for scene management

public class Win : MonoBehaviour
{
    public GameObject winCanvas; // Assign the win canvas in the Inspector
    public string nextSceneName; // Name of the scene to load
    public VNSceneManager sc;

    void Update()
    {
        // Check if the win canvas is active
        if (winCanvas.activeSelf)
        {
            // Check for spacebar or mouse click input
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
            {
                sc.MinigameFinish();
            }
        }
    }
}
