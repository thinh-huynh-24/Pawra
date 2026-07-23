using UnityEngine;


public class SeasonManager : MonoBehaviour, ISaveable
{
    [Header("Season Configurations")]
    [Tooltip("Kéo thả 4 mùa (Xuân, Hạ, Thu, Đông) vào đây theo đúng thứ tự Enum")]
    [SerializeField] private SeasonConfigSO[] seasonConfigs;

    [Header("Runtime Data (Internal)")]
    [SerializeField] private SeasonSaveData currentData = new SeasonSaveData();

    [Header("Shared Variables (Cho hệ thống ngoài đọc)")]
    [Tooltip("Kéo file CurrentSeasonData.asset vào đây (để Nông trại, UI đọc)")]
    [SerializeField] private CurrentSeasonVariableSO currentSeasonVariable;

    [Header("Sự kiện nghe thời gian (Đầu vào)")]
    [SerializeField] private IntParameterEventChannelSO onDayChangedEvent;

    [Header("Sự kiện phát sinh khi mùa thay đổi (Đầu ra)")]
    [SerializeField] private SeasonConfigSOParameterEventChannelSO onSeasonDataChanged;
    [SerializeField] private WeatherProfileParameterEventChannelSO onSeasonWeatherChanged;

    private void OnEnable()
    {
        if (onDayChangedEvent != null)
            onDayChangedEvent.RegisterListener(HandleDayChanged);
    }

    private void OnDisable()
    {
        if (onDayChangedEvent != null)
            onDayChangedEvent.UnregisterListener(HandleDayChanged);
    }

    private void Start()
    {
        // Khi game bắt đầu, đồng bộ SO variable và phát sự kiện khởi tạo mùa
        UpdateSharedVariable();
        BroadcastCurrentSeasonData();
    }

    // Hàm này tự động kích hoạt khi có sự kiện đổi ngày từ hệ thống Thời gian
    private void HandleDayChanged(int globalDay)
    {
        currentData.CurrentDayInSeason++;

        SeasonConfigSO currentConfig = GetCurrentSeasonConfig();

        // Nếu số ngày hiện tại vượt quá số ngày tối đa của mùa -> Chuyển mùa
        if (currentData.CurrentDayInSeason > currentConfig.DaysInSeason)
        {
            ChangeToNextSeason();
        }
    }

    // Logic chuyển sang mùa kế tiếp
    private void ChangeToNextSeason()
    {
        // Trở về ngày 1
        currentData.CurrentDayInSeason = 1;

        // Tính toán mùa kế tiếp (Xoay vòng 0 -> 1 -> 2 -> 3 -> 0)
        int nextSeasonIndex = ((int)currentData.CurrentSeason + 1) % seasonConfigs.Length;
        currentData.CurrentSeason = (SeasonType)nextSeasonIndex;

        // Cập nhật ra Trạm trung chuyển SO và Phát sự kiện
        UpdateSharedVariable();
        BroadcastCurrentSeasonData();
    }

    // Cập nhật giá trị ra ScriptableObject để FarmManager đọc
    private void UpdateSharedVariable()
    {
        if (currentSeasonVariable != null)
        {
            currentSeasonVariable.Value = currentData.CurrentSeason;
        }
    }

    // Gọi các Event Channel cập nhật cho UI, Thời tiết...
    private void BroadcastCurrentSeasonData()
    {
        SeasonConfigSO config = GetCurrentSeasonConfig();
        if (config == null)
            return;

        if (onSeasonDataChanged != null)
        {
            onSeasonDataChanged.RaiseEvent(config);
        }

        if (onSeasonWeatherChanged != null && config.DefaultWeather != null)
        {
            onSeasonWeatherChanged.RaiseEvent(config.DefaultWeather);
        }
    }

    // Hàm tiện ích lấy Config của mùa hiện tại
    public SeasonConfigSO GetCurrentSeasonConfig()
    {
        if (seasonConfigs == null || seasonConfigs.Length == 0)
            return null;

        return seasonConfigs[(int)currentData.CurrentSeason];
    }

    // ==========================================
    // TÍNH NĂNG SAVE/LOAD GAME (ISaveable)
    // ==========================================
    public void LoadData(GameData data)
    {
        // 1. Gán lại dữ liệu đã lưu vào currentData
        this.currentData = data.currentSeasonData;

        // 2. Cập nhật Shared Variable SO
        UpdateSharedVariable();

        // 3. Phát sự kiện để reload lại cảnh vật, thời tiết
        BroadcastCurrentSeasonData();
    }

    public void SaveData(ref GameData data)
    {
        // Ghi đè dữ liệu hiện tại vào file Save Json
        data.currentSeasonData = this.currentData;
    }
}