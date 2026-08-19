using UnityEngine;
using System.Collections.Generic;

public interface IDatabase<T, K>
{
    bool TryGet(K key, out T result);
}

// BaseDatabaseSO là một ScriptableObject dùng để lưu trữ dữ liệu có Key
// Lưu ý: Bây giờ T chỉ cần kế thừa IKeyedData<K>
public abstract class BaseDatabaseSO<T, K> : ScriptableObject, IDatabase<T, K>
    where T : IKeyedData<K>
{
    [SerializeField] protected List<T> dataList = new List<T>();
    protected Dictionary<K, T> dataDictionary;

    public void Initialize()
    {
        dataDictionary = new Dictionary<K, T>();
        foreach (var item in dataList)
        {
            var key = item.GetKey();
            if (!dataDictionary.ContainsKey(key))
            {
                dataDictionary.Add(key, item);
            }
        }
    }

    // Bây giờ hàm này khớp hoàn toàn với Interface
    public bool TryGet(K key, out T result)
    {
        if (dataDictionary == null) Initialize();
        return dataDictionary.TryGetValue(key, out result);
    }
}
