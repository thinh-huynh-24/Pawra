using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("Input Settings")]
    [SerializeField] private InputReader inputReader;

    [Header("UI Elements")]
    [SerializeField] private GameObject hud;
    [SerializeField] private GameObject uiBackGound;

    [Header("Event Channels")]
    [SerializeField] private VoidEventChannelSO onToggleInventoryEventChannel;

    // Từ điển để tìm kiếm UI theo tên (ViewType) cực nhanh
    private Dictionary<ViewType, UIView> viewDictionary = new Dictionary<ViewType, UIView>();

    // Ngăn xếp (Stack) lưu lại lịch sử các màn hình đang mở (Mở sau nằm trên cùng)
    private Stack<UIView> viewStack = new Stack<UIView>();

    private void Awake()
    {
        // Tự động tìm tất cả các script UIView trong toàn bộ Scene (kể cả những cái đang bị ẩn)
        UIView[] views = Resources.FindObjectsOfTypeAll<UIView>();

        foreach (UIView view in views)
        {
            // Bỏ qua các Prefab trong thư mục Project (chỉ lấy những cái có trên Scene)
            if (view.gameObject.scene.name == null)
                continue;

            // Tắt tất cả UI lúc khởi động game
            view.Hide();

            // Đưa vào từ điển quản lý
            if (view.viewType != ViewType.None && !viewDictionary.ContainsKey(view.viewType))
            {
                viewDictionary.Add(view.viewType, view);
            }
        }
    }

    private void Start()
    {
        // Khi mới vào game, khóa chuột và bật điều khiển nhân vật
        if (inputReader != null)
        {
            inputReader.EnablePlayerInput();
            inputReader.EnableGlobalInput();
        }
    }

    private void OnEnable()
    {
        if (inputReader != null)
        {
            // Lắng nghe sự kiện bật túi đồ (bấm Tab/I)
            inputReader.ToggleInventoryEvent += HandleToggleInventory;
            // Lắng nghe sự kiện bấm nút Hủy / Quay lại (bấm Esc)
            inputReader.UICancelEvent += CloseTopView;
        }

        if (onToggleInventoryEventChannel != null)
        {
            onToggleInventoryEventChannel.RegisterListener(HandleToggleInventory);
        }
    }

    private void OnDisable()
    {
        if (inputReader != null)
        {
            inputReader.ToggleInventoryEvent -= HandleToggleInventory;
            inputReader.InventoryCancel -= CloseInventoryView;
        }

        if (onToggleInventoryEventChannel != null)
        {
            onToggleInventoryEventChannel.UnregisterListener(HandleToggleInventory);
        }
    }

    private void HandleToggleInventory()
    {
        //Debug.Log("[UIManager] Nhận sự kiện Toggle Inventory (Tab/I)");
        ToggleView(ViewType.Inventory);
    }

    /// <summary>
    /// Hàm public để gọi thẳng từ Event Channel hoặc OnClick của Button trên UI
    /// </summary>
    public void ToggleInventoryUI()
    {
        ToggleView(ViewType.Inventory);
    }
    private void CloseInventoryView()
    {
        if (viewStack.Count > 0 && viewStack.Peek().viewType == ViewType.Inventory)
        {
            CloseTopView();
        }
    }

    /// <summary>
    /// Bật hoặc Tắt một View. Nếu đang mở thì đóng, nếu đang đóng thì mở.
    /// Rất hữu ích cho các phím tắt (Tab, I, M...)
    /// </summary>
    public void ToggleView(ViewType type)
    {
        if (!viewDictionary.TryGetValue(type, out UIView targetView))
        {
            Debug.LogWarning($"[UIManager] Không tìm thấy View nào có tên: {type}");
            return;
        }

        // Nếu UI này đang nằm trên cùng ngăn xếp -> Có nghĩa là nó đang mở -> Đóng nó lại
        if (viewStack.Count > 0 && viewStack.Peek() == targetView)
        {
            CloseTopView();
        }
        else
        {
            // Nếu chưa mở -> Mở nó lên
            OpenView(targetView);
        }
    }

    /// <summary>
    /// Mở một View và đẩy nó lên đầu ngăn xếp
    /// </summary>
    private void OpenView(UIView viewToOpen)
    {
        // (Tùy chọn) Nếu bạn muốn UI cũ ẩn đi khi UI mới hiện lên thì bỏ comment dòng dưới:
        // if (viewStack.Count > 0) viewStack.Peek().Hide();

        viewToOpen.Show();
        viewStack.Push(viewToOpen);

        UpdateInputMode();
    }

    /// <summary>
    /// Đóng View đang nằm trên cùng của ngăn xếp (Giống nút Back)
    /// </summary>
    public void CloseTopView()
    {
        if (viewStack.Count > 0)
        {
            UIView topView = viewStack.Pop();
            topView.Hide();

            // (Tùy chọn) Hiện lại UI nằm ngay bên dưới
            // if (viewStack.Count > 0) viewStack.Peek().Show();
        }

        UpdateInputMode();
    }

    /// <summary>
    /// Dọn dẹp đóng tất cả UI, quay về game
    /// </summary>
    public void CloseAllViews()
    {
        while (viewStack.Count > 0)
        {
            UIView view = viewStack.Pop();
            view.Hide();
        }

        UpdateInputMode();
    }

    /// <summary>
    /// Cập nhật trạng thái Input dựa vào việc có UI nào đang mở không
    /// </summary>
    private void UpdateInputMode()
    {
        bool hasViewOpen = viewStack.Count > 0;

        if (hud != null)
        {
            hud.SetActive(!hasViewOpen);
        }

        if (uiBackGound != null)
        {
            uiBackGound.SetActive(hasViewOpen);
        }

        if (inputReader == null)
            return;

        if (hasViewOpen)
        {
            // Đang có UI mở -> Tắt đi lại của Player, bật UI Input
            // Ở đây vì bạn có thêm một InputMap riêng cho Inventory nên tôi ưu tiên dùng hàm chung này,
            // hoặc bạn có thể tạo một chế độ UI chung.

            UIView topView = viewStack.Peek();
            if (topView.viewType == ViewType.Inventory)
            {
                inputReader.EnableInventoryInput();
            }
            else
            {
                inputReader.EnableUIInput();
            }
        }
        else
        {
            // Hết UI mở rồi -> Quay lại chơi game
            inputReader.EnablePlayerInput();
        }
    }
}
