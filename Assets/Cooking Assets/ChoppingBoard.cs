using UnityEngine;

public class ChoppingBoard : MonoBehaviour
{
    public string correctTag; // The tag that the dragged prefab must have
    public GameObject choppedPrefab; // Prefab to instantiate when object is chopped
    private bool imagePlaced = false; // Track if the correct object was placed

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the dragged prefab has the correct tag and no object was placed
        if (other.CompareTag(correctTag) && !imagePlaced)
        {
            // Destroy the dragged prefab (or hide it)
            Destroy(other.gameObject);

            // Instantiate the chopped prefab at the position of the dragged object
            Instantiate(choppedPrefab, other.transform.position, Quaternion.identity);

            imagePlaced = true; // Mark that the object has been placed
            Debug.Log("Prefab placed on the chopping board.");
        }
    }
}
