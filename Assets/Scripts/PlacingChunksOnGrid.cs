using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Linq;


public class PlacingChunksOnGrid : MonoBehaviour
{
    private GameObject CurrentCell;
    public float MinRadius;
    [SerializeField] int GridLimit = 3;
    List<HexCell> GridCells = new List<HexCell>();
    Dictionary<Vector2Int, HexCell> gridLookup = new Dictionary<Vector2Int, HexCell>();

    void Start()
    {
        //Getting grid cells
        GameObject[] cells = GameObject.FindGameObjectsWithTag("Grid");
        foreach (var cell in cells)
        {
            if (cell.GetComponent<HexCell>())
            {
                GridCells.Add(cell.GetComponent<HexCell>());
            }
        }

        //getting gridlookup
        CurrentCell = transform.gameObject;
        foreach (var hc in GridCells)
        {
            var key = new Vector2Int(hc.X, hc.Y);
            if (!gridLookup.ContainsKey(key)) gridLookup.Add(key, hc);
            else gridLookup[key] = hc;
        }
    }

    Vector3 LastFramePos = Vector3.zero;
    void Update()
    {
        //Detect if the object has moved
        if (LastFramePos != transform.position)
        {
            //Sort the GridCells by Distance
            var sortedGridCells = GridCells.Where(cell => !cell.IsOccupied).OrderBy(cell => Vector3.Distance(cell.transform.position, CurrentCell.transform.position)).ToList();

            float distance = Vector3.Distance(sortedGridCells[0].transform.position, CurrentCell.transform.position);
            var image = sortedGridCells[0].transform.GetComponent<Image>();
            //Change Color of the nearest GridCell if it is close enough
            Debug.Log(distance);
            if (distance < MinRadius)
            {
                image.color = Color.blue;
                Debug.Log($"Pointer near GridCell at ({sortedGridCells[0].X},{sortedGridCells[0].Y})");
            }
            else
            {
                image.color = Color.white;
            } 
        }
        LastFramePos = transform.position;
    }

    void snap()
    {
        // Snap logic placeholder
    }

    void Lock()
    {
        // Lock logic placeholder
    }

    bool CheckIfChunkFits(GameObject chunk, int originX, int originY)
    {
        if (chunk == null) return false;

        HexCell[] cells = chunk.GetComponentsInChildren<HexCell>();
        if (cells == null || cells.Length == 0) return false;

        foreach (var offset in cells)
        {
            int x = originX + offset.X;
            int y = originY + offset.Y;

            if (x < 0 || x >= GridLimit || y < 0 || y >= GridLimit)
                return false;

            var key = new Vector2Int(x, y);
            if (!gridLookup.TryGetValue(key, out var targetCell))
                return false;
            if (targetCell.IsOccupied)
                return false;
        }

        return true;
    }

    public bool TryFindFit(GameObject chunk, out Vector2Int foundOrigin)
    {
        foundOrigin = Vector2Int.zero;
        if (chunk == null) return false;

        for (int x = 0; x < GridLimit; x++)
        {
            for (int y = 0; y < GridLimit; y++)
            {
                if (CheckIfChunkFits(chunk, x, y))
                {
                    foundOrigin = new Vector2Int(x, y);
                    return true;
                }
            }
        }
        return false;
    }

}