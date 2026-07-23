using UnityEngine;
// Tạo đường dẫn trong menu chuột phải để đẻ ra file .asset
[CreateAssetMenu(fileName = "CurrentSeasonData", menuName = "Shared Variables/Current Season Variable")]
public class CurrentSeasonVariableSO : ScriptableObject
{
    [Tooltip("Mùa hiện tại đang diễn ra trong game")]
    public SeasonType Value;

    // Optional: Bạn có thể thêm các hàm báo Event ở đây nếu thích, 
    // nhưng để đơn giản nhất thì chỉ cần biến Value là đủ.
}