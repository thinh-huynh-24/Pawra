using UnityEngine;
[System.Serializable]
public struct LightingData
{
    [SerializeField] private Gradient ambientColor;
    [SerializeField] private AnimationCurve directionalIntensity;
    [SerializeField] private Gradient directionalColor;
    [SerializeField] private AnimationCurve moonIntensity;

    public Gradient AmbientColor { get => ambientColor; }
    public AnimationCurve DirectionalIntensity { get => directionalIntensity; }
    public Gradient DirectionalColor { get => directionalColor; }
    public AnimationCurve MoonIntensity { get => moonIntensity; }
}

[System.Serializable]
public struct FogData
{
    [SerializeField] private Gradient fogColor;
    [SerializeField] private AnimationCurve fogDensity;

    public Gradient FogColor { get => fogColor; }
    public AnimationCurve FogDensity { get => fogDensity; }
}
[CreateAssetMenu(fileName = "LightingSO", menuName = "Lighting/LightingSO")]
public class LightingSO : ScriptableObject
{
    [Header("Cấu hình hiện tại")]
    [SerializeField] private LightingData seasonLightingPreset;
    [SerializeField] private FogData fogData;
    public LightingData LightingData { get => seasonLightingPreset; set => seasonLightingPreset = value; }
    public FogData FogData { get => fogData; set => fogData = value; }
}