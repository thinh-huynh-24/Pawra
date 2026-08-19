using UnityEngine;
using System;

// Kế thừa BaseGrid và đổi trục Y thành trục Z
public class Grid3D<TGridObject> : BaseGrid<TGridObject>
{
    public Grid3D(int width, int height, float cellSize, Vector3 originPosition, Func<BaseGrid<TGridObject>, int, int, TGridObject> createGridObject)
        : base(width, height, cellSize, originPosition, createGridObject)
    {
    }

    public override Vector3 GetWorldPosition(int x, int y)
    {
        // Trả về Vector3 với Y (độ cao) bằng toạ độ gốc, Z thay cho Y của 2D
        return new Vector3(x, 0, y) * cellSize + originPosition;
    }

    public override void GetXY(Vector3 worldPosition, out int x, out int y)
    {
        x = Mathf.FloorToInt((worldPosition - originPosition).x / cellSize);
        y = Mathf.FloorToInt((worldPosition - originPosition).z / cellSize); // Dùng Z thay vì Y
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 worldPos = GetWorldPosition(x, y);
                Gizmos.DrawWireCube(worldPos + new Vector3(cellSize / 2f, 0, cellSize / 2f), new Vector3(cellSize, 0, cellSize));
            }
        }
    }
}