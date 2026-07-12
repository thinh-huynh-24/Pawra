using UnityEngine;
using System;

// KHÔNG kế thừa MonoBehaviour. Đây chỉ là một cấu trúc dữ liệu.
public class BaseGrid<TGridObject>
{
    protected int width;
    protected int height;
    protected float cellSize;
    protected Vector3 originPosition;

    // Khuyên dùng mảng 1 chiều để tối ưu cache memory, nhưng mảng 2 chiều vẫn OK. Ở đây giữ mảng 2 chiều cho bạn dễ hiểu.
    protected TGridObject[,] gridArray;

    // Sử dụng Func (Delegate) để truyền cách khởi tạo object cho mỗi ô (cell)
    public BaseGrid(int width, int height, float cellSize, Vector3 originPosition, Func<BaseGrid<TGridObject>, int, int, TGridObject> createGridObject)
    {
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;
        this.originPosition = originPosition;

        gridArray = new TGridObject[width, height];

        // Khởi tạo object riêng biệt cho từng ô
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                gridArray[x, y] = createGridObject(this, x, y);
            }
        }
    }

    // Đánh dấu virtual để có thể override cho 3D (XZ) hoặc UI
    public virtual Vector3 GetWorldPosition(int x, int y)
    {
        // Mặc định là 2D (mặt phẳng XY)
        return new Vector3(x, y) * cellSize + originPosition;
    }

    public virtual void GetXY(Vector3 worldPosition, out int x, out int y)
    {
        x = Mathf.FloorToInt((worldPosition - originPosition).x / cellSize);
        y = Mathf.FloorToInt((worldPosition - originPosition).y / cellSize);
    }

    public void SetValue(int x, int y, TGridObject value)
    {
        if (x >= 0 && y >= 0 && x < width && y < height)
        {
            gridArray[x, y] = value;
        }
    }

    public void SetValue(Vector3 worldPosition, TGridObject value)
    {
        GetXY(worldPosition, out int x, out int y);
        SetValue(x, y, value);
    }

    public TGridObject GetValue(int x, int y)
    {
        if (x >= 0 && y >= 0 && x < width && y < height)
        {
            return gridArray[x, y];
        }
        return default(TGridObject);
    }

    public TGridObject GetValue(Vector3 worldPosition)
    {
        GetXY(worldPosition, out int x, out int y);
        return GetValue(x, y);
    }
}