using UnityEngine;

public class DragImageOnClick : MonoBehaviour
{
    public GameObject imageToDrag; 
    private GameObject currentDraggedImage;
    private bool isDragging = false;
    private bool isImageOnScene = false; 

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !isDragging && !isImageOnScene)
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == this.gameObject)
            {
                currentDraggedImage = Instantiate(imageToDrag);
                currentDraggedImage.tag = this.gameObject.tag; 
                Debug.Log("Dragging image with tag: " + currentDraggedImage.tag); 
                isDragging = true;
                isImageOnScene = true;
            }
        }

        if (isDragging && currentDraggedImage != null)
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            currentDraggedImage.transform.position = new Vector3(mousePosition.x, mousePosition.y, 0);
        }

        if (Input.GetMouseButtonUp(0) && isDragging)
        {
            isDragging = false;
        }

        if (Input.GetMouseButtonDown(0) && isImageOnScene && !isDragging)
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);

            if (hit.collider != null && hit.collider.gameObject == currentDraggedImage)
            {
                isDragging = true;
            }
        }
    }

    public void AllowDraggingAgain()
    {
        isImageOnScene = false;
    }
}
