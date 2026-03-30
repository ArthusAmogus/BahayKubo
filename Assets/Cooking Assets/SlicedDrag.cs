using UnityEngine;

public class SlicedDrag : MonoBehaviour
{
    private bool isDragging = false;
    private Vector3 offset; // To maintain the initial offset while dragging

    void Update()
    {
        // Detect mouse click
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == this.gameObject)
            {
                // Start dragging and calculate offset
                isDragging = true;
                offset = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Debug.Log("Started dragging: " + gameObject.name);
            }
        }

        // Drag the image
        if (isDragging)
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = new Vector3(mousePosition.x + offset.x, mousePosition.y + offset.y, 0);
        }

        // Stop dragging
        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            Debug.Log("Stopped dragging: " + gameObject.name);
        }
    }
}
