using UnityEngine;
public class WeatherManager : BaseStateManager
{
    [Header("Current Weather")]
    [SerializeField] public WeatherSO currentWeather;

    [Header("Weather Chances")]
    [SerializeField] public WeatherChanceData weatherChances;

    [Header("Weather States")]
    [SerializeField] private WeatherStateDatabase weatherStateDatabase;

    [Header("Nghe sự kiện thay đổi để thay đổi thời tiết")]
    [SerializeField] private VoidEventChannelSO onHourChanged;
    [SerializeField] private WeatherChanceDataParameterEventChannelSO onWeatherChancesChanged;
    [SerializeField] private StringParameterEventChannelSO onWeatherChangedEvent;


    // Tạo isSwitchState để kiểm tra xem có đang chuyển trạng thái hay không
    [SerializeField] private bool isSwitchState = false;
    public bool IsSwitchState { get => isSwitchState; set => isSwitchState = value; }

    // Khi duration <= 0, thì sẽ gọi RollWeather() để quay thời tiết mới, và RollWeatherDuration() để quay thời gian duration mới
    // [SerializeField] private BaseWeatherStateSO nextWeatherState;
    // Rồi bắt đầu gọi 1 hàm bên State để nó chạy sequence và cập nhật isSwitchState = true

    // State dựa vào isSwitchState để biết chuyển và ở ExitState thì sẽ gọi isSwitchState = false, và gọi onWeatherChangedEvent.RaiseEvent(newWeatherKey) để thông báo cho các hệ thống khác biết thời tiết đã thay đổ



    void Awake()
    {
        // Khởi tạo cơ sở dữ liệu trạng thái
        weatherStateDatabase.Initialize();

        // Chuyển sang trạng thái thời tiết hiện tại khi bắt đầu
        SwitchState(currentWeather.CurrentWeather.GetKey());
    }

    void OnApplicationQuit()
    {

    }

    void OnEnable()
    {
        onHourChanged.RegisterListener(OnHourChanged);
        onWeatherChancesChanged.RegisterListener(OnWeatherChancesChanged);
    }

    void OnDisable()
    {
        onHourChanged.UnregisterListener(OnHourChanged);
        onWeatherChancesChanged.UnregisterListener(OnWeatherChancesChanged);
    }

    protected override IStateDatabase GetDatabase()
    {
        return weatherStateDatabase;
    }

    private void OnHourChanged()
    {
        // Kiểm tra nếu thời tiết hiện tại đã hết hạn
        if (currentWeather.Duration <= 1)
        {
            // Nếu hết hạn, quay lại thời tiết mới
            currentWeather.SetCurrentWeather(RollWeather());
            currentWeather.SetDuration(RollWeatherDuration()); // Đặt lại thời gian cho thời tiết mới
            IsSwitchState = true; // Đặt cờ để cho biết đang chuyển trạng thái

        }
        else
        {
            // Nếu chưa hết hạn, giảm thời gian còn lại
            currentWeather.SetDuration(currentWeather.Duration - 1);
        }
    }

    public void OnWeatherChanged()
    {
        // Gọi sự kiện để thông báo thay đổi thời tiết
        if (onWeatherChangedEvent != null)
        {
            onWeatherChangedEvent.RaiseEvent(currentWeather.CurrentWeather.GetKey());
        }
    }

    public void OnWeatherChancesChanged(WeatherChanceData newWeatherChances)
    {
        weatherChances = newWeatherChances;
    }





    public BaseWeatherStateSO RollWeather()
    {
        // 1. Tính tổng tất cả các tỉ lệ được cấu hình
        float totalWeight = weatherChances.NormalChance + weatherChances.RainyChance + weatherChances.SnowyChance + weatherChances.StormyChance + weatherChances.HotChance;

        // Phòng trường hợp tất cả đều bằng 0, mặc định trả về Sunny
        if (totalWeight <= 0) return weatherStateDatabase.TryGet("NormalWeather", out BaseWeatherStateSO normalWeatherState) ? normalWeatherState : null;

        // 2. Quay một số ngẫu nhiên từ 0 đến tổng tỉ lệ
        float roll = Random.Range(0f, totalWeight);
        float cumulativeWeight = 0f;

        // 3. Duyệt qua từng loại để xem số "roll" rơi vào đoạn nào

        // Kiểm tra Sunny
        cumulativeWeight += weatherChances.NormalChance;
        if (roll <= cumulativeWeight) return weatherStateDatabase.TryGet("NormalWeather", out BaseWeatherStateSO normalWeatherState) ? normalWeatherState : null;

        // Kiểm tra Rainy
        cumulativeWeight += weatherChances.RainyChance;
        if (roll <= cumulativeWeight) return weatherStateDatabase.TryGet("RainyWeather", out BaseWeatherStateSO rainyWeatherState) ? rainyWeatherState : null;

        // Kiểm tra Snowy
        cumulativeWeight += weatherChances.SnowyChance;
        if (roll <= cumulativeWeight) return weatherStateDatabase.TryGet("SnowyWeather", out BaseWeatherStateSO snowyWeatherState) ? snowyWeatherState : null;

        // Kiểm tra Stormy
        cumulativeWeight += weatherChances.StormyChance;
        if (roll <= cumulativeWeight) return weatherStateDatabase.TryGet("StormyWeather", out BaseWeatherStateSO stormyWeatherState) ? stormyWeatherState : null;

        // Cuối cùng chắc chắn là Hot
        return weatherStateDatabase.TryGet("HotWeather", out BaseWeatherStateSO hotWeatherState) ? hotWeatherState : null;
    }

    public int RollWeatherDuration()
    {
        // Implement the logic to roll the duration of the weather
        return Random.Range(1, 6); // Example: random duration between 1 and 5
    }






}