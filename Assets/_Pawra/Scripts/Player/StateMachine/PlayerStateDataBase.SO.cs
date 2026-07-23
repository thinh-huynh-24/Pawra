using System;
using UnityEngine;
[CreateAssetMenu(fileName = "PlayerStateDataBase", menuName = "Database/PlayerStateDataBase")]
public class PlayerStateDataBaseSO : BaseDatabaseSO<BasePlayerStateSO, string>, IStateDatabase
{
    public bool TryGet(string key, out BaseState state)
    {
        if (TryGet(key, out BasePlayerStateSO playerState))
        {
            state = playerState;
            return true;
        }
        state = null;
        return false;
    }

}