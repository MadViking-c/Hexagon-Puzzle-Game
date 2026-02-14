using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MovingChunks : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [SerializeField] RectTransform floatingLayer; // top-level container for dragging
    [SerializeField] float scaleFactor = 1.8f;
    [SerializeField] RectTransform CanvasRect;
    [SerializeField] Vector2 OffSet = new Vector2(0,0);

    private Vector2 startLocalPos;
    private Transform originalParent;
    private RectTransform rectTransform;
    private int originalSiblingIndex;
    private Vector3 originalLocalScale;
    private LayoutElement layoutElement;
    private RectTransform instance;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        layoutElement = GetComponent<LayoutElement>();
        startLocalPos = rectTransform.localPosition;

        rectTransform.anchorMin = rectTransform.anchorMax = rectTransform.pivot = new Vector2(0.5f, 0.5f);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        DisableTheOriginal(rectTransform);
        CreateTemporaryChunk(rectTransform, canvasRect: CanvasRect, eventData: eventData);
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (instance == null) return;

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            CanvasRect,                // your canvas rect
            eventData.position,        // pointer position
            eventData.pressEventCamera,// null for Overlay, camera for Camera/World Space
            out localPoint);

        instance.anchoredPosition = localPoint;
    }    
    public void OnPointerUp(PointerEventData eventData)
    {
        if (true)//there will be condition
        {
            EnableTheOriginal(rectTransform);
            Destroy(instance.gameObject);
        }

    }

    void DisableTheOriginal(RectTransform rectTransform)
    {
        var img = rectTransform.GetComponent<Image>();
        if (img) img.enabled = false;
        var layout = rectTransform.GetComponent<LayoutElement>();
        if (layout) layout.ignoreLayout = true;
    }

    void EnableTheOriginal(RectTransform rectTransform)
    {
        var img = rectTransform.GetComponent<Image>();
        if (img) img.enabled = true;
        var layout = rectTransform.GetComponent<LayoutElement>();
        if (layout) layout.ignoreLayout = false;
    }

    void CreateTemporaryChunk(RectTransform prefab, RectTransform canvasRect, PointerEventData eventData)
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, eventData.position, eventData.pressEventCamera, out localPoint);

        instance = Instantiate(prefab, floatingLayer != null ? floatingLayer : canvasRect);
        instance.gameObject.SetActive(true);
        instance.anchoredPosition = localPoint;
        instance.localScale *= scaleFactor;

        //add Placing Script
        foreach (Transform child in instance.transform)
        {
            var placing = child.GetComponent<PlacingChunksOnGrid>();
            if (placing == null)
            {
                placing = child.gameObject.AddComponent<PlacingChunksOnGrid>();
            }
            placing.MinRadius = 1;
        }

        
        // Disable behavior on ghost
        var ghostScript = instance.GetComponent<MovingChunks>();
        if (ghostScript) ghostScript.enabled = false;
    }

}