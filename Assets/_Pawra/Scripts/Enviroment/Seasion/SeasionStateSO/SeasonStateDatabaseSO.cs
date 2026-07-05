using UnityEngine;
[CreateAssetMenu(fileName = "SeasonStateDatabaseSO", menuName = "Database/SeasonStateDatabaseSO")]
public class SeasonStateDatabaseSO : BaseDatabaseSO<SeasonStateSO, string>, IStateDatabase
{
    public bool TryGet(string key, out BaseState state)
    {
        if (base.TryGet(key, out SeasonStateSO seasonState))
        {
            state = seasonState;
            return true;
        }
        state = null;
        return false;
    }
}