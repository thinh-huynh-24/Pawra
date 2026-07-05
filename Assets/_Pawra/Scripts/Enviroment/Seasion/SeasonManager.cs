using UnityEngine;

public class SeasonManager : BaseStateManager
{

    [Header("Current Season")]
    [SerializeField] private SeasonSO currentSeason;
    //
    [SerializeField] private bool isNextSeasonReady = false;

    [Header("Season State Database")]
    [SerializeField] private SeasonStateDatabaseSO stateDatabase;

    [Header("Sự kiện phát sinh khi mùa thay đổi")]
    [SerializeField] private SeasonDataParameterEventChannelSO onSeasonDataChanged;
    [SerializeField] private WeatherChanceDataParameterEventChannelSO onSeasonWeatherChanged;

    [Header("Sự kiện nghe mùa thay đổi")]
    [SerializeField] private IntParameterEventChannelSO onDayChangedEvent;

    void Awake()
    {
        // Khởi tạo cơ sở dữ liệu trạng thái
        stateDatabase.Initialize();

        // Chuyển sang trạng thái mùa hiện tại khi bắt đầu
        SwitchState(currentSeason.CurrentSeason.GetKey());
    }

    void OnEnable()
    {
        onDayChangedEvent.RegisterListener(HandleDayChanged);
    }

    void OnDisable()
    {
        onDayChangedEvent.UnregisterListener(HandleDayChanged);
    }

    // Cung cấp phương thức để truy cập và cập nhật giá trị để thay đổi mùa từ SeasonStateSO
    public bool IsNextSeasonReady => isNextSeasonReady;
    public void SetNextSeasonReady(bool value)
    {
        isNextSeasonReady = value;
    }

    // Lưu mùa hiện tại vào ScriptableObject khi ứng dụng đóng lại
    void OnApplicationQuit()
    {

    }

    // Lưu mùa hiện tại vào ScriptableObject
    public void SaveCurrentSeason()
    {
        if (GetCurrentState() is SeasonStateSO currentSeasonState)
        {
            currentSeason.CurrentSeason = currentSeasonState;
        }
    }

    // Nghe sự kiện thay đổi mùa và xử lý logic thay đổi mùa
    private void HandleDayChanged(int day)
    {
        if ((GetCurrentState() as SeasonStateSO)?.SeasonPreset.Data.IsLastDayOfSeason(day) == true)
        {
            SetNextSeasonReady(true);
        }
    }

    // Phát sinh sự kiện khi mùa thay đổi
    public void OnSeasonChanged(SeasonData newSeasonInfo)
    {
        onSeasonDataChanged.RaiseEvent(newSeasonInfo);
    }
    public void OnSeasonWeatherChanged(WeatherChanceData newWeatherData)
    {
        onSeasonWeatherChanged.RaiseEvent(newWeatherData);
    }
    // Ghi đè phương thức GetDatabase để trả về cơ sở dữ liệu trạng thái mùa
    protected override IStateDatabase GetDatabase()
    {
        return stateDatabase;
    }

}