using UnityEngine;

public class WeatherManager : BaseStateManager, ISaveable
{
    [Header("Runtime Data (Đã dọn rác WeatherSO)")]
    public BaseWeatherStateSO activeWeather;
    [SerializeField] private int weatherDuration;

    [Header("Shared Variables (Cho Nông trại đọc)")]
    [Tooltip("Kéo file CurrentWeatherData.asset vào đây")]
    public CurrentWeatherVariableSO currentWeatherVariable;

    [Header("Weather Profile (Từ Mùa)")]
    // Đổi biến cấu hình thành WeatherProfileSO
    [SerializeField] public WeatherProfileSO currentWeatherProfile;

    [Header("Weather States")]
    [SerializeField] private WeatherStateDatabase weatherStateDatabase;

    [Header("Events")]
    [SerializeField] private VoidEventChannelSO onHourChanged;
    // Đổi sang lắng nghe Event Profile
    [SerializeField] private WeatherProfileParameterEventChannelSO onWeatherProfileChanged;
    [SerializeField] private StringParameterEventChannelSO onWeatherChangedEvent;

    // Biến này có thể bỏ đi nếu bạn cấu trúc lại State chuẩn, 
    // nhưng mình giữ lại tạm để tránh lỗi logic Node Editor cũ của bạn.
    [SerializeField] private bool isSwitchState = false;
    public bool IsSwitchState { get => isSwitchState; set => isSwitchState = value; }

    void Awake()
    {
        weatherStateDatabase.Initialize();
        if (activeWeather != null)
        {
            SwitchState(activeWeather.GetKey());
        }
    }

    void OnEnable()
    {
        onHourChanged.RegisterListener(OnHourChanged);
        onWeatherProfileChanged.RegisterListener(OnWeatherProfileChanged);
    }

    void OnDisable()
    {
        onHourChanged.UnregisterListener(OnHourChanged);
        onWeatherProfileChanged.UnregisterListener(OnWeatherProfileChanged);
    }

    protected override IStateDatabase GetDatabase()
    {
        return weatherStateDatabase;
    }

    private void OnHourChanged()
    {
        if (weatherDuration <= 1)
        {
            // Tự động roll thời tiết dựa trên tỉ lệ từ Mùa
            BaseWeatherStateSO nextWeather = RollWeather();

            if (nextWeather != null)
            {
                activeWeather = nextWeather;
                weatherDuration = RollWeatherDuration();

                IsSwitchState = true;

                // Gọi State Manager để đổi logic
                SwitchState(nextWeather.GetKey());
                OnWeatherChanged();
            }
        }
        else
        {
            weatherDuration--;
        }
    }

    public void OnWeatherChanged()
    {
        if (activeWeather != null)
        {
            string weatherKey = activeWeather.GetKey();
            // 1. Ghi thời tiết ra Trạm trung chuyển SO
            if (currentWeatherVariable != null)
            {
                currentWeatherVariable.Value = weatherKey;
            }
            // 2. Phát sự kiện như cũ
            if (onWeatherChangedEvent != null)
            {
                onWeatherChangedEvent.RaiseEvent(weatherKey);
            }
        }
    }

    // Nhận dữ liệu Profile mới khi đổi Mùa
    public void OnWeatherProfileChanged(WeatherProfileSO newProfile)
    {
        currentWeatherProfile = newProfile;
    }

    // Code gọn lại đáng kể!
    public BaseWeatherStateSO RollWeather()
    {
        if (currentWeatherProfile != null)
        {
            return currentWeatherProfile.GetRandomWeather();
        }
        return null;
    }

    public int RollWeatherDuration()
    {
        return Random.Range(1, 6);
    }

    public void LoadData(GameData data)
    {
        // 1. Dùng cái Key (chuỗi) lưu trong file Save để tìm State tương ứng trong Database
        // Lưu ý biến weatherStateDatabase đã được bạn khai báo ở trên (cùng tên)
        if (weatherStateDatabase.TryGet(data.currentWeatherKey, out BaseWeatherStateSO savedWeather))
        {
            // 2. Gán dữ liệu Load được vào biến nội bộ
            activeWeather = savedWeather;
            weatherDuration = data.currentWeatherDuration;
            // 3. Thực hiện chuyển State sang thời tiết vừa Load
            SwitchState(savedWeather.GetKey());

            // 4. Báo cho các hệ thống khác biết để đổi hình ảnh (mưa, nắng, v.v)
            OnWeatherChanged();
        }
        else
        {
            Debug.LogWarning($"[Save/Load] Không tìm thấy thời tiết mang Key: {data.currentWeatherKey}");
        }
    }

    public void SaveData(ref GameData data)
    {
        // Khi game cần Save, nhét dữ liệu hiện tại vào ref GameData
        if (activeWeather != null)
        {
            data.currentWeatherKey = activeWeather.GetKey();
            data.currentWeatherDuration = weatherDuration;
        }
    }
}