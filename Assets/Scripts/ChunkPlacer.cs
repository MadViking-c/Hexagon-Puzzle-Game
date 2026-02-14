using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class ChunkPlacer : MonoBehaviour
{
    public GameObject[] Chunks;
    [SerializeField] RectTransform ParentRT1;
    [SerializeField] RectTransform ParentRT2;
    [SerializeField] int GridLimit;
    List<HexCell> GridCells = new List<HexCell>();
    // fast lookup from grid coordinates -> HexCell
    Dictionary<Vector2Int, HexCell> gridLookup = new Dictionary<Vector2Int, HexCell>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject[] cells = GameObject.FindGameObjectsWithTag("Grid");
        foreach (var cell in cells)
        {
            if (cell.GetComponent<HexCell>())
            {
                GridCells.Add(cell.GetComponent<HexCell>());
            }
        }

        // populate lookup for quick coordinate checks
        gridLookup.Clear();
        foreach (var hc in GridCells)
        {
            var key = new Vector2Int(hc.X, hc.Y);
            if (!gridLookup.ContainsKey(key)) gridLookup.Add(key, hc);
            else gridLookup[key] = hc;
        }
    }

    // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < Chunks.Length; i++)
        {
            if (TryFindFit(i, out Vector2Int Origin))
                BringToMenu(i);
        }
    }
    bool CheckIfChunkFits(int index,int originX ,int originY)
    {
        if (Chunks == null || index < 0 || index >= Chunks.Length) return false;
        // get all HexCell components on the chunk prefab's children (they represent local offsets)
        HexCell[] cells = Chunks[index].GetComponentsInChildren<HexCell>();
        if (cells == null || cells.Length == 0) return false;

        foreach (var offset in cells)
        {
            int x = originX + offset.X;
            int y = originY + offset.Y;

            // bounds check
            if (x < 0 || x >= GridLimit || y < 0 || y >= GridLimit) 
                return false;

            // check grid lookup exists and target not occupied
            var key = new Vector2Int(x, y);
            if (!gridLookup.TryGetValue(key, out var targetCell)) 
                return false;
            if (targetCell.IsOccupied) 
                return false;
        }
        return true;
    }
    // Try to find any origin where the chunk fits. returns true+origin if found.
    public bool TryFindFit(int chunkIndex, out Vector2Int foundOrigin)
    {
        foundOrigin = Vector2Int.zero;
        if (Chunks == null || chunkIndex < 0 || chunkIndex >= Chunks.Length) return false;
        for (int x = 0; x < GridLimit; x++)
        {
            for (int y = 0; y < GridLimit; y++)
            {
                if (CheckIfChunkFits(chunkIndex, x, y))
                {
                    foundOrigin = new Vector2Int(x, y);
                    return true;
                }
            }
        }
        return false;
    }
    void BringToMenu(int index)
    {
        if (Chunks == null || index < 0 || index >= Chunks.Length) return;

        // choose first panel that has space (< 3 children)
        Transform targetParent = null;
        if (ParentRT1 != null && ParentRT1.childCount < 3) 
            targetParent = ParentRT1;
        else if (ParentRT2 != null && ParentRT2.childCount < 3) 
            targetParent = ParentRT2;

        if (targetParent == null)
        {
            Debug.Log("ChunkPlacer: The Panels are full");
            return;
        }

        GameObject chunk = Chunks[index];
        // parent without keeping world position so UI layout matches panel
        chunk.transform.SetParent(targetParent, false);
        chunk.SetActive(true);

        // reset RectTransform so it aligns inside the panel
        var rt = chunk.GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchoredPosition = Vector2.zero;
            rt.localScale = Vector3.one;
        }
        else
        {
            chunk.transform.localPosition = Vector3.zero;
            chunk.transform.localScale = Vector3.one;
        }
    }
}
