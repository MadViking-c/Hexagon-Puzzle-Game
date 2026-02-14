using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class HexagonGrid : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    float HeightMain;
    float WidthMain;
    float Height;
    float Width;
    [SerializeField] int HexNum = 0;
    int MaxHexNum;
    Vector2 SpawnPos;
    RectTransform rt;
    [SerializeField] GameObject Hexagon;
    Vector2 StartingPos;
    [SerializeField] Vector2 OffSet = new Vector2(0.05f, 0.05f);
    [SerializeField] HexCell hexCell;

    void Start()
    {
        // Handles number of hexagons vertically  
        MaxHexNum = 2 * HexNum - 1;
        rt = Hexagon.GetComponent<RectTransform>();
        HeightMain = rt.rect.height;
        WidthMain = rt.rect.width;
        
        Height = MaxHexNum * (HeightMain + OffSet.y);
        Width = MaxHexNum * (WidthMain + OffSet.x);

        // Ensure this GameObject has a RectTransform and place it in the top half of the canvas
        RectTransform mainRT = GetComponent<RectTransform>();
        if (mainRT != null)
        {
            // keep coordinate origin at center (so your existing SpawnPos math stays valid)
            mainRT.anchorMin = mainRT.anchorMax = new Vector2(0.5f, 0.5f);
            mainRT.pivot = new Vector2(0.5f, 0.5f);
            mainRT.sizeDelta = new Vector2(Width, Height);

            // get canvas height in pixels (fallback to Screen.height)
            Canvas parentCanvas = GetComponentInParent<Canvas>();
            float canvasHeight = parentCanvas != null ? parentCanvas.GetComponent<RectTransform>().rect.height : Screen.height;

            // position the grid's center at quarter height (top half)
            mainRT.anchoredPosition = new Vector2(0f, canvasHeight * 0.25f);
        }
        else
        {
            Debug.LogWarning("HexagonGrid: attach this script to a UI GameObject with RectTransform.");
        }

        // Spawn from top-left corner of centered rect (relative to parent's center)
        SpawnPos = new Vector2(
            -(Width / 2f) + (WidthMain + OffSet.x) / 2f,
            (Height / 2f) - (HeightMain + OffSet.y) / 2f
        );

        StartingPos = SpawnPos;
        Debug.Log("Start has Initialized");

        for (int i = HexNum; i < MaxHexNum; i++)
        {
            Debug.Log("Creating first half");
            SpawnPos.y = StartingPos.y + (HeightMain + OffSet.y)/2 * i;
            MoveToTheRight();
            CreateVerticalSequance(i);
        }
        SpawnPos.y = StartingPos.y + (HeightMain + OffSet.y)/2;
        for (int i = MaxHexNum; i >= HexNum; i--)
        {
            Debug.Log("Creating Second Half");
            SpawnPos.y = StartingPos.y + (HeightMain + OffSet.y)/2 * i;
            MoveToTheRight();
            CreateVerticalSequance(i);
        }

    }
    void CreateHexagon(Vector2 spawnPos)
    {
        // Instantiate as UI child and set anchoredPosition so UI shows on device
        GameObject hexGO = Instantiate(Hexagon, transform);
        hexGO.AddComponent<HexCell>();
        RectTransform hexRT = hexGO.GetComponent<RectTransform>();
        if (hexRT != null)
        {
            // ensure prefab rect uses center anchoring so anchoredPosition is relative to parent's center
            hexRT.anchorMin = hexRT.anchorMax = new Vector2(0.5f, 0.5f);
            hexRT.pivot = new Vector2(0.5f, 0.5f);
            hexRT.anchoredPosition = spawnPos;
        }
        else
        {
            // fallback: place in local space
            hexGO.transform.localPosition = new Vector3(spawnPos.x, spawnPos.y, 0f);
        }
    }

    void MoveDown(float y)
    {
        Debug.Log("Move Down");
        // use consistent spacing: subtract full height + offset
        SpawnPos.y = SpawnPos.y - y - OffSet.y;
    }
    void MoveToTheRight()
    {
        Debug.Log("Moving Right");
        // horizontal center-to-center step for pointy-top hex layout is typically 0.75 * width
        SpawnPos.x = SpawnPos.x + WidthMain * 0.75f + OffSet.x;
    }
    void CreateVerticalSequance(int n)
    {
        Debug.Log("Creating Hexagon sequence");
        // Create n hexes downwards starting from SpawnPos
        for (int i = 0; i < n; i++)
        { 
            MoveDown(HeightMain); // MoveDown will account for OffSet.y
            CreateHexagon(SpawnPos);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
