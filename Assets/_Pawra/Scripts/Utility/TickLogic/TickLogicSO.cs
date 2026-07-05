using UnityEngine;
[CreateAssetMenu(fileName = "TickLogic", menuName = "Logic/Tick Logic")]
public class TickLogicSO : ScriptableObject
{
    // public float interval = 0.5f;

    // Hệ thống truyền timer vào, SO trả về true nếu đến lúc thực hiện
    public bool ShouldTick(ref float timer, float interval)
    {
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            // Trừ đi interval thay vì reset về 0 để bảo toàn thời gian dư
            timer -= interval;

            // Nếu timer vẫn >= interval (do lag cực nặng), ta chỉ cần reset 
            // hoặc chạy vòng lặp để bù tick nếu cần. Thông thường chỉ cần reset 1 lần:
            if (timer >= interval) timer = 0f;

            return true;
        }

        return false;
    }
}