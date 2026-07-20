using System.Collections.Generic;
using UnityEngine;

public class GlobalStructureEventManager : MonoBehaviour
{
    public static GlobalStructureEventManager Instance { get; private set; }

    // Danh sách các công trình cần hóng chuyện
    private List<IEventListenerStructure> listeners = new List<IEventListenerStructure>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void RegisterListener(IEventListenerStructure listener)
    {
        if (!listeners.Contains(listener)) listeners.Add(listener);
    }

    public void UnregisterListener(IEventListenerStructure listener)
    {
        if (listeners.Contains(listener)) listeners.Remove(listener);
    }

    // ===============================================
    // Bất cứ khi nào trong game có sự kiện gì (Trời mưa, Thú đi qua...)
    // Hãy gọi hàm này!
    // Ví dụ: TriggerEvent("TrờiMưa", null);
    // ===============================================
    public void TriggerEvent(string eventName, object eventData = null)
    {
        int triggerCount = 0;
        foreach (var listener in listeners)
        {
            // Hỏi từng công trình xem nó có quan tâm sự kiện này không?
            if (listener.CheckCondition(eventName, eventData))
            {
                // Nếu có thì cho nó tự xử lý
                listener.ExecuteEvent(eventName, eventData);
                triggerCount++;
            }
        }

        Debug.Log($"[GlobalEvent] Đã gửi sự kiện '{eventName}' tới {triggerCount} công trình!");
    }
}