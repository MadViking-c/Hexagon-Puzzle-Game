using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class GridAdjuster : MonoBehaviour
{
    RectTransform rt;

    void Start()
    {
        rt = GetComponent<RectTransform>();

        // Anchor to top center
        rt.anchorMin = new Vector2(0.5f, 1f);
        rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);

        // Position slightly below top edge (e.g., 50 units)
        rt.anchoredPosition = new Vector2(0f, -50f);
    }

    void Update()
    {
        // Optional: adapt to safe area (mobile devices)
        Rect safeArea = Screen.safeArea;

        Vector2 anchorMin = safeArea.position;
        Vector2 anchorMax = safeArea.position + safeArea.size;

        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        rt.anchorMin = new Vector2(0.5f, anchorMax.y); // top edge of safe area
        rt.anchorMax = new Vector2(0.5f, anchorMax.y);
        rt.anchoredPosition = new Vector2(0f, -50f); // offset from safe area top
    }
}