using UnityEngine;

public abstract class StructureView : MonoBehaviour
{
    // Cầm giữ dữ liệu gốc
    public StructureData Data { get; protected set; }

    // Gọi hàm này ngay khi Instantiate Prefab 3D ra Scene
    public virtual void Initialize(StructureData data)
    {
        this.Data = data;
        //UpdateVisuals(); // Vừa đẻ ra là phải cập nhật hình dáng ngay
    }

    // Các class con sẽ tự định nghĩa cách chúng thay đổi hình dáng
    //public abstract void UpdateVisuals();
}