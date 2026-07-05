using UnityEngine;

// Interface để đảm bảo dữ liệu luôn có Key
public interface IKeyedData<K>
{
    K GetKey();
}