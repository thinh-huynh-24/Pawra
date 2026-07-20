using UnityEngine;

// 1. Dành cho các công trình dùng tay không để bấm (Phím E / Click phải)
// Ví dụ: Mở rương, bật công tắc, thu hoạch trái cây
// public interface IFarmInteractable
// {
//     void OnInteract();
// }

// 2. Dành cho các công trình chịu tác động của Công cụ
// Ví dụ: Đất chịu cuốc, Cây chịu rìu, Đá chịu búa
public interface IFarmToolTarget
{
    // Trả về true nếu tác động thành công (để phát âm thanh/hiệu ứng vung cuốc)
    bool OnToolHit(FarmTool tool);
}

// 3. Dành cho các công trình nhận Item
// Ví dụ: Mảnh đất nhận Hạt giống, Máy ép nhận Trái cây
public interface IFarmItemReceiver
{
    // Trả về true nếu nuốt item thành công (để trừ đồ trong kho)
    bool TryReceiveItem(BaseItemDataSO itemData);
}

// 4. Dành cho các công trình "thụ động" lắng nghe Event hệ thống
// Ví dụ: Bẫy thú tự sập, pin năng lượng mặt trời tự sạc khi sáng
public interface IEventListenerStructure
{
    // Kiểm tra xem Event này có đúng là thứ nó quan tâm không?
    bool CheckCondition(string eventName, object data);

    // Nếu đúng thì làm gì?
    void ExecuteEvent(string eventName, object data);
}