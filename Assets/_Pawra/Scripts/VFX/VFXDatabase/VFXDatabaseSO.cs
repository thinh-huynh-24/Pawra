using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "VFXDatabase", menuName = "Database/VFXDatabase")]
public class VFXDatabaseSO : BaseDatabaseSO<BaseVFXData, string>
{

}
[CreateAssetMenu(fileName = "DurationVFXDatabase", menuName = "Database/DurationVFXDatabase")]
public class DurationVFXDatabaseSO : BaseDatabaseSO<DurationVFXDataSO, string>
{

}