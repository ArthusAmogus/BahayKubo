using UnityEngine;
using UnityEngine.UI;

public class CreditScrollLimit : MonoBehaviour
{
    public ScrollRect scrollRect; // Assign your ScrollRect in the Inspector
    public RectTransform content; // The content inside the ScrollRect
    public float threshold = 0.01f; // Small threshold to prevent rounding errors

    private bool isAtBottom = false;

    void Update()
    {
        // Check if the ScrollRect is at the bottom
        if (scrollRect.verticalNormalizedPosition <= threshold && !isAtBottom)
        {
            // Disable scrolling when at the bottom
            scrollRect.vertical = false;
            isAtBottom = true;
        }

        // Check if the ScrollRect is not at the bottom and re-enable scrolling
        if (scrollRect.verticalNormalizedPosition > threshold && isAtBottom)
        {
            scrollRect.vertical = true;
            isAtBottom = false;
        }
    }
}
