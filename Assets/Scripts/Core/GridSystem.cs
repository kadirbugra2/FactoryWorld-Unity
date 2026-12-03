// FactoryWorld prototipi için grid tabanlı yerleştirme ve hücre yönetim sistemi.
using UnityEngine;

public class GridSystem : MonoBehaviour
{
    public static GridSystem Instance { get; private set; }

    [Header("Grid Ayarları")]
    [SerializeField] private int width = 50;
    [SerializeField] private int height = 50;
    [SerializeField] private float cellSize = 2f;
    [SerializeField] private Vector3 originPosition = Vector3.zero;
    [SerializeField] private bool drawGizmos = true;

    private GridCell[,] grid;

    public int Width => width;
    public int Height => height;
    public float CellSize => cellSize;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[GridSystem] Birden fazla GridSystem bulundu, yeni olan yok ediliyor.");
            Destroy(gameObject);
            return;
        }

        Instance = this;
        CreateGrid();
    }

    private void CreateGrid()
    {
        grid = new GridCell[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                grid[x, y] = new GridCell(x, y);
            }
        }

        Debug.Log($"[GridSystem] {width}x{height} grid oluşturuldu. Hücre boyutu: {cellSize}");
    }

    public bool IsWithinBounds(Vector2Int gridPos)
    {
        return gridPos.x >= 0 && gridPos.x < width && gridPos.y >= 0 && gridPos.y < height;
    }

    public Vector2Int WorldToGrid(Vector3 worldPosition)
    {
        int x = Mathf.FloorToInt((worldPosition.x - originPosition.x) / cellSize);
        int y = Mathf.FloorToInt((worldPosition.z - originPosition.z) / cellSize);
        return new Vector2Int(x, y);
    }

    public Vector3 GridToWorld(Vector2Int gridPos)
    {
        return new Vector3(
            originPosition.x + (gridPos.x * cellSize) + cellSize * 0.5f,
            originPosition.y,
            originPosition.z + (gridPos.y * cellSize) + cellSize * 0.5f
        );
    }

    public bool IsCellOccupied(Vector2Int gridPos)
    {
        if (!IsWithinBounds(gridPos)) return true;
        return grid[gridPos.x, gridPos.y].state == GridCell.CellState.Occupied;
    }

    public bool CanPlace(Vector2Int startPos, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector2Int checkPos = new Vector2Int(startPos.x + x, startPos.y + y);
                if (!IsWithinBounds(checkPos) || IsCellOccupied(checkPos))
                    return false;
            }
        }
        return true;
    }

    public bool PlaceMachine(Vector2Int startPos, Vector2Int size, MachineBase machine)
    {
        if (machine == null)
        {
            Debug.LogWarning("[GridSystem] Yerleştirilecek makine null.");
            return false;
        }

        if (!CanPlace(startPos, size))
        {
            Debug.LogWarning($"[GridSystem] Makine yerleşimi engellendi: {startPos}");
            return false;
        }

        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                GridCell cell = grid[startPos.x + x, startPos.y + y];
                cell.state = GridCell.CellState.Occupied;
                cell.occupier = machine;
            }
        }

        return true;
    }

    public void RemoveMachine(Vector2Int startPos, Vector2Int size)
    {
        for (int x = 0; x < size.x; x++)
        {
            for (int y = 0; y < size.y; y++)
            {
                Vector2Int pos = new Vector2Int(startPos.x + x, startPos.y + y);
                if (!IsWithinBounds(pos)) continue;
                GridCell cell = grid[pos.x, pos.y];
                cell.state = GridCell.CellState.Empty;
                cell.occupier = null;
            }
        }
    }

    public GridCell GetCell(Vector2Int gridPos)
    {
        if (!IsWithinBounds(gridPos)) return null;
        return grid[gridPos.x, gridPos.y];
    }

    private void OnDrawGizmos()
    {
        if (!drawGizmos) return;

        Gizmos.color = Color.gray;
        for (int x = 0; x <= width; x++)
        {
            Vector3 a = originPosition + new Vector3(x * cellSize, 0f, 0f);
            Vector3 b = originPosition + new Vector3(x * cellSize, 0f, height * cellSize);
            Gizmos.DrawLine(a, b);
        }

        for (int y = 0; y <= height; y++)
        {
            Vector3 a = originPosition + new Vector3(0f, 0f, y * cellSize);
            Vector3 b = originPosition + new Vector3(width * cellSize, 0f, y * cellSize);
            Gizmos.DrawLine(a, b);
        }

        if (grid == null) return;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y] == null || grid[x, y].state == GridCell.CellState.Empty) continue;
                Gizmos.color = new Color(1f, 0.3f, 0.3f, 0.45f);
                Vector3 center = GridToWorld(new Vector2Int(x, y)) + Vector3.up * 0.05f;
                Gizmos.DrawCube(center, new Vector3(cellSize * 0.95f, 0.05f, cellSize * 0.95f));
            }
        }
    }
}
