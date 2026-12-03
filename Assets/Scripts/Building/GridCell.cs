// FactoryWorld prototipi için grid hücre durum bilgisini tutan sınıf.
[System.Serializable]
public class GridCell
{
    public int x;
    public int y;
    public CellState state;
    public MachineBase occupier;

    public enum CellState
    {
        Empty,
        Occupied
    }

    public GridCell(int x, int y)
    {
        this.x = x;
        this.y = y;
        state = CellState.Empty;
        occupier = null;
    }
}
