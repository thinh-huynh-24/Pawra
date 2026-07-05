using System;
using UnityEngine;

// ActiveStateSO là một lớp trừu tượng kế thừa từ BaseState, dùng để định nghĩa các trạng thái "Active" trong hệ thống trạng thái.
public abstract class ActiveStateSO : StaticStateSO
{
    // Phương thức UpdateState được gọi mỗi khung hình khi state này đang hoạt động
    public abstract void UpdateState(BaseStateManager stateManager);
    public virtual void FixedUpdateState(BaseStateManager stateManager)
    {
        // Implementation for fixed update logic
    }
}