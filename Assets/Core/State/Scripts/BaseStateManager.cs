using UnityEngine;
public interface IStateDatabase
{
    bool TryGet(string key, out BaseState state);
}
public abstract class BaseStateManager : MonoBehaviour
{

    // Trạng thái hiện tại
    [SerializeField] private BaseState currentState;

    protected virtual void Update()
    {
        if (currentState != null)
        {
            // 1. Nếu là ActiveState thì chạy Update
            if (currentState is ActiveStateSO activeState)
            {
                activeState.UpdateState(this);
            }
            if (currentState is ActiveEventStateSO activeEventState)
            {
                activeEventState.UpdateState(this);
            }
            // 2. Luôn kiểm tra điều kiện chuyển trạng thái
            currentState.CheckTransitions(this);
        }
    }

    protected virtual void FixedUpdate()
    {
        if (currentState != null)
        {
            // 1. Nếu là ActiveState thì chạy FixedUpdate
            if (currentState is ActiveStateSO activeState)
            {
                activeState.FixedUpdateState(this);
            }
            if (currentState is ActiveEventStateSO activeEventState)
            {
                activeEventState.FixedUpdateState(this);
            }
        }
    }

    public void SwitchState(string stateKey)
    {
        // Gọi hàm trừu tượng để lấy Database từ lớp con
        if (GetDatabase().TryGet(stateKey, out BaseState newState))
        {
            currentState?.ExitState(this);
            currentState = newState;
            currentState.EnterState(this);
        }
    }
    // Lấy trạng thái hiện tại
    public BaseState GetCurrentState()
    {
        return currentState;
    }
    // Lớp con phải triển khai phương thức này để cung cấp cơ sở dữ liệu trạng thái cụ thể
    protected abstract IStateDatabase GetDatabase();
}