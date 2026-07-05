using UnityEngine;

[CreateAssetMenu(fileName = "SeasonSO", menuName = "Save/SeasonSO")]
public class SeasonSO : ScriptableObject
{
    [Header("Mùa hiện tại")]
    [SerializeField] private SeasonStateSO currentSeason;

    public SeasonStateSO CurrentSeason { get => currentSeason; set => currentSeason = value; }

}