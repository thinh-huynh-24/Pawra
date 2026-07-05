using UnityEngine;

[System.Serializable]
[CreateAssetMenu(fileName = "BaseVFXData", menuName = "VFX/BaseVFXData")]
public class BaseVFXData : BaseDataSO
{
    [SerializeField] private GameObject vfxPrefab;
    public GameObject VfxPrefab => vfxPrefab;

    public void ToggleVFXPrefabActive(bool isActive)
    {
        if (vfxPrefab != null)
        {
            vfxPrefab.SetActive(isActive);
        }
    }
}
