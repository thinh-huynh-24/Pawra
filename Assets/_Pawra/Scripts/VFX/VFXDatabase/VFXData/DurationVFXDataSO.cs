using UnityEngine;
[System.Serializable]
[CreateAssetMenu(fileName = "DurationVFXData", menuName = "VFX/DurationVFXData")]
public class DurationVFXDataSO : BaseVFXData
{
    [SerializeField] private float duration;
    public float Duration => duration;

}
