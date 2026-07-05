using UnityEngine;

public class BaseSingleton<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T instance;
    private static readonly object lockObject = new object();
    private static bool isShuttingDown = false;

    public static T Instance
    {
        get
        {
            // Nếu game đang tắt, không cho phép tạo thêm Instance mới (tránh bug rác bộ nhớ)
            if (isShuttingDown)
            {
                //Debug.LogWarning($"[Singleton] Instance '{typeof(T)}' đã bị hủy do tắt game. Sẽ không tạo lại.");
                return null;
            }

            lock (lockObject)
            {
                if (instance == null)
                {
                    // Tìm kiếm xem trong Scene hiện tại đã có Object này chưa
                    instance = (T)FindAnyObjectByType(typeof(T));

                    // Nếu chưa có Object nào trong Scene, tự động tạo mới một GameObject để gắn Script vào
                    if (instance == null)
                    {
                        GameObject singletonObject = new GameObject();
                        instance = singletonObject.AddComponent<T>();
                        singletonObject.name = typeof(T).ToString() + " (Singleton)";
                    }
                }
                return instance;
            }
        }
    }

    protected virtual void Awake()
    {
        if (instance == null)
        {
            instance = this as T;

            // KIỂM TRA TRƯỞNG THÀNH: Nếu đây là Object gốc ở Scene đầu tiên, giữ nó xuyên suốt game
            if (transform.parent == null)
            {
                DontDestroyOnLoad(gameObject);
            }
        }
        else if (instance != this)
        {
            // Nếu vô tình có một bản sao thứ 2 xuất hiện ở Scene khác, tự động xóa nó ngay
            //Debug.LogWarning($"[Singleton] Phát hiện bản sao thứ 2 của {typeof(T)}. Đang tự động xóa!");
            Destroy(gameObject);
        }
    }

    private void OnApplicationQuit()
    {
        isShuttingDown = true;
    }

    private void OnDestroy()
    {
        // Khi Object thực sự bị xóa (ví dụ do tắt game hẳn), reset cờ đóng game
        if (instance == this)
        {
            isShuttingDown = true;
        }
    }
}