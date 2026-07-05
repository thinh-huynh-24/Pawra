using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class VFXManager : BaseSingleton<VFXManager>
{
    [SerializeField] private VFXDatabaseSO baseVFXDatabase;
    [SerializeField] private DurationVFXDatabaseSO durationVFXDatabase;

    protected override void Awake()
    {
        base.Awake();
        if (baseVFXDatabase != null) baseVFXDatabase.Initialize();
        if (durationVFXDatabase != null) durationVFXDatabase.Initialize();
    }

    public GameObject PlayDurationVFX(string vfxKey, Vector3 position, Quaternion rotation = default)
    {
        if (durationVFXDatabase == null) return null;

        if (durationVFXDatabase.TryGet(vfxKey, out DurationVFXDataSO vfxData))
        {
            if (vfxData.VfxPrefab == null) return null;
            if (rotation == default) rotation = Quaternion.identity;

            GameObject spawnedVFX = Instantiate(vfxData.VfxPrefab, position, rotation);

            StartCoroutine(DestroyVFXRoutine(spawnedVFX, vfxData.Duration));
            return spawnedVFX;
        }
        return null;
    }

    public GameObject PlayBaseVFX(string vfxKey, Vector3 position, Quaternion rotation = default)
    {
        if (baseVFXDatabase == null) return null;

        if (baseVFXDatabase.TryGet(vfxKey, out BaseVFXData vfxData))
        {
            if (vfxData.VfxPrefab == null) return null;
            if (rotation == default) rotation = Quaternion.identity;

            GameObject spawnedVFX = Instantiate(vfxData.VfxPrefab, position, rotation);
            return spawnedVFX;
        }
        return null;
    }

    public void ToggleBaseVFX(string vfxKey, bool isActive)
    {
        if (baseVFXDatabase == null) return;

        if (baseVFXDatabase.TryGet(vfxKey, out BaseVFXData vfxData))
        {
            vfxData.ToggleVFXPrefabActive(isActive);
        }
    }

    private IEnumerator DestroyVFXRoutine(GameObject vfxObject, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (vfxObject != null) Destroy(vfxObject);
    }

}