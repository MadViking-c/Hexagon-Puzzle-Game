using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

/// <summary>
/// Detach children, apply targetScale to this object, reattach children (preserving world transforms),
/// then resize this parent to tightly fit its children.
/// Works for UI (RectTransform) and non-UI (Renderer) children.
/// </summary>
public class ResizingChunks : MonoBehaviour
{
    // base multiplier for the final scale (keeps designer control)
    [SerializeField] float baseScale = 1f;

    // Target scale will be computed from screen / canvas size and multiplied by this base vector
    [SerializeField] Vector3 targetScale = Vector3.one;

    [SerializeField] bool executeOnStart = true;
    [SerializeField] Vector2 minUISize = new Vector2(8f, 8f);

    // fallback reference resolution when there is no CanvasScaler
    [SerializeField] Vector2 fallbackReferenceResolution = new Vector2(1920f, 1080f);
    float scaleFactor = 1f;

    void Start()
    {
        if (!executeOnStart) return;
        if (!Application.isPlaying) return;

        // Compute scale factor based on screen / canvas size
        var canvasScaler = GetComponentInParent<CanvasScaler>();


        if (canvasScaler != null)
        {
            // use CanvasScaler's reference resolution and match settings
            Vector2 refRes = canvasScaler.referenceResolution;
            float widthRatio = (refRes.x > 0f) ? (Screen.width / refRes.x) : 1f;
            float heightRatio = (refRes.y > 0f) ? (Screen.height / refRes.y) : 1f;
            float match = Mathf.Clamp01(canvasScaler.matchWidthOrHeight);
            // interpolate between width and height ratio according to match value
            scaleFactor = Mathf.Lerp(widthRatio, heightRatio, match);
        }
        else
        {
            // fallback: compare to a default reference resolution
            float widthRatio = (fallbackReferenceResolution.x > 0f) ? (Screen.width / fallbackReferenceResolution.x) : 1f;
            float heightRatio = (fallbackReferenceResolution.y > 0f) ? (Screen.height / fallbackReferenceResolution.y) : 1f;
            // use average to be more stable across aspect ratios
            scaleFactor = (widthRatio + heightRatio) * 0.5f;
        }

        // compute final targetScale preserving aspect
        targetScale = Vector3.one * baseScale * scaleFactor;

        ScaleSequence();
    }

    /// <summary>
    /// Public entry to perform the detach-scale-reattach-fit sequence.
    /// </summary>
    public void ScaleSequence()
    {
        Transform parent = transform;
        RectTransform parentRT = parent as RectTransform;

        // Collect children in stable list
        List<Transform> children = new List<Transform>();
        for (int i = parent.childCount - 1; i >= 0; i--)
            children.Add(parent.GetChild(i));

        // Choose temporary parent: keep children under parent's parent while scaling so UI stays under Canvas
        Transform tempParent = parent.parent;

        // Detach children keeping world transforms
        foreach (var ch in children)
            ch.SetParent(tempParent, worldPositionStays: true);

        // Apply target scale to parent
        parent.localScale = targetScale;

        // Reattach children keeping world transforms
        foreach (var ch in children)
            ch.SetParent(parent, worldPositionStays: true);

        // Fit parent to children
        if (parentRT != null)
            FitRectTransformToChildren(parentRT, children);
        else
            FitTransformToChildren(parent, children);
    }

    void FitRectTransformToChildren(RectTransform parentRT, List<Transform> children)
    {
        if (children == null || children.Count == 0) return;

        Vector2 min = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 max = new Vector2(float.MinValue, float.MinValue);

        foreach (var ch in children)
        {
            var childRT = ch as RectTransform;
            if (childRT != null)
            {
                // get world corners and transform into parent local space
                Vector3[] corners = new Vector3[4];
                childRT.GetWorldCorners(corners);
                foreach (var c in corners)
                {
                    Vector3 local = parentRT.InverseTransformPoint(c);
                    min = Vector2.Min(min, (Vector2)local);
                    max = Vector2.Max(max, (Vector2)local);
                }
            }
            else
            {
                // fallback: use world position as a single point
                Vector3 local = parentRT.InverseTransformPoint(ch.position);
                min = Vector2.Min(min, (Vector2)local);
                max = Vector2.Max(max, (Vector2)local);
            }
        }

        Vector2 size = max - min;
        if (size.x < 0 || size.y < 0)
        {
            // nothing meaningful; keep as is
            return;
        }

        size.x = Mathf.Max(size.x, minUISize.x);
        size.y = Mathf.Max(size.y, minUISize.y);

        // Set sizeDelta so parent encloses children in local space.
        // We compute new sizeDelta relative to the rect's current pivot/anchors.
        parentRT.sizeDelta = size;

        // Center parent on children: move anchoredPosition so pivot lines up with children center
        Vector2 centerLocal = (min + max) * 0.5f;
        Vector3 worldCenter = parentRT.TransformPoint(centerLocal);
        // compute world position of pivot
        Vector3 pivotWorld = parentRT.TransformPoint(parentRT.rect.center);
        Vector3 worldDelta = worldCenter - pivotWorld;

        parentRT.anchoredPosition += (Vector2)worldDelta;
    }

    void FitTransformToChildren(Transform parent, List<Transform> children)
    {
        if (children == null || children.Count == 0) return;

        // Gather render bounds; fallback to positions if no renderers present
        Bounds bounds = new Bounds(parent.position, Vector3.zero);
        bool hasBounds = false;

        foreach (var ch in children)
        {
            Renderer r = ch.GetComponentInChildren<Renderer>();
            if (r != null)
            {
                if (!hasBounds) { bounds = r.bounds; hasBounds = true; }
                else bounds.Encapsulate(r.bounds);
            }
            else
            {
                if (!hasBounds) { bounds = new Bounds(ch.position, Vector3.zero); hasBounds = true; }
                else bounds.Encapsulate(ch.position);
            }
        }

        if (!hasBounds) return;

        // Convert world bounds to parent local extents
        Vector3 localMin = parent.InverseTransformPoint(bounds.min);
        Vector3 localMax = parent.InverseTransformPoint(bounds.max);
        Vector3 localSize = localMax - localMin;
        localSize.x = Mathf.Max(localSize.x, 0.0001f);
        localSize.y = Mathf.Max(localSize.y, 0.0001f);
        localSize.z = Mathf.Max(localSize.z, 0.0001f);

        // Compute scalar to normalize largest axis to 1 unit (heuristic) while preserving aspect
        float largest = Mathf.Max(localSize.x, localSize.y, localSize.z);
        if (largest <= 0f) return;
        float scaleFactor = 1f / largest;

        parent.localScale = parent.localScale * scaleFactor;
    }
}