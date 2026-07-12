using UnityEngine;

using UnityEngine;

// Interface để đảm bảo dữ liệu luôn có Key
public interface IKeyedData<K>
{
    K GetKey();
}

// Lớp trừu tượng BaseDataSO cho phép tạo các ScriptableObject có thể được lưu trữ trong cơ sở dữ liệu và có một khóa duy nhất để truy xuất.
public abstract class BaseDataSO : ScriptableObject, IKeyedData<string>
{
    [SerializeField] private string dataKey;
    public string DataKey => dataKey;
    public string GetKey() => dataKey;
}