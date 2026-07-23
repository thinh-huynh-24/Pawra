using UnityEngine;
// Giao thức chung cho TẤT CẢ mọi thứ có thể tương tác bằng phím E trong game
public interface IInteractable
{
    // Hàm này sẽ tự động được gọi khi người chơi đứng gần và bấm E
    void OnInteract(InteractComponent InteractComponent);
}