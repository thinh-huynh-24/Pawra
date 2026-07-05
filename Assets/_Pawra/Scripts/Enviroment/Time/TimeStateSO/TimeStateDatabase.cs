using UnityEngine;

[CreateAssetMenu(fileName = "TimeStateDatabase", menuName = "Database/TimeStateDatabase")]
public class TimeStateDatabase : BaseDatabaseSO<BaseActiveTimeStateSO, string>, IStateDatabase
{
    public bool TryGet(string key, out BaseState state)
    {
        if (base.TryGet(key, out BaseActiveTimeStateSO timeState))
        {
            state = timeState;
            return true;
        }
        state = null;
        return false;
    }
}