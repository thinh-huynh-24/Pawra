using UnityEngine;

public class TestNPC : MonoBehaviour, IInteractable
{
    public void OnInteract(InteractComponent InteractComponent)
    {
        // Khi bị gọi, NPC này sẽ in ra Console một dòng chữ màu xanh lá cây rực rỡ
        Debug.Log("<color=green>XIN CHÀO! BẠN VỪA BẤM E VÀO NGƯỜI TÔI ĐẤY!</color>");
    }
}