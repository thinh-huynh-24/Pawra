using UnityEngine;


// Lớp BaseGridData là một lớp trừu tượng đại diện cho dữ liệu cơ bản của một đối tượng trong lưới (grid). Nó triển khai giao diện IGridData và cung cấp các thuộc tính và phương thức cơ bản để quản lý vị trí và kích thước của dữ liệu trong lưới.
public abstract class BaseGridData : IGridData
{
    // Thuộc tính GridHeight đại diện cho chiều cao của dữ liệu trong lưới.
    // public int GridHeight { get; set; }
    // public int GridWidth { get; set; }
    public Vector2Int GridPosition { get; set; }
}

public interface IGridData
{
    // int GridHeight { get; set; }
    // int GridWidth { get; set; }
    Vector2Int GridPosition { get; set; }

}


public interface IRotateGridObject
{
    void Rotate();
}
