using UnityEngine;
public class TimeManager : BaseStateManager
{

    [Header("Thời gian và ngày tháng")]
    [SerializeField] private DateAndTimeSO timeAndDate;

    private float _deltaTime = 0f;
    [SerializeField] private float _timeCounter = 0f;
    [Header("Thời gian tua nhanh")]
    [SerializeField] private bool isFastForward = false;
    public bool IsFastForward => isFastForward;
    [SerializeField] private int targetTimeFastForward = 0;
    public int TargetTimeFastForward
    {
        get => targetTimeFastForward;
        set => targetTimeFastForward = value;
    }
    [Header("Thời gian bỏ qua")]
    [SerializeField] private bool isSkipTime = false;
    [SerializeField] private int hoursToSkip = 0;

    // Logic tinh toán tick thời gian
    [Header("Logic tính toán tick thời gian")]
    [SerializeField] private TickLogicSO tickLogic;

    [Header("Các trạng thái thời gian")]
    public TimeStateDatabase stateDatabase;

    [Header("Sự kiện phát sinh khi thời gian thay đổi")]
    // Phát giờ và phút hiện tại khi thời gian thay đổi
    [SerializeField] private TimeInfoParameterEventChannelSO onTimeChanged;
    // // Phát sinh sự kiện khi phút thay đổi
    // [SerializeField] private VoidEventChannelSO onMinuteChanged;
    // Phát sinh sự kiện khi giờ thay đổi
    [SerializeField] private VoidEventChannelSO onHourChanged;
    // Phát ngày và tháng hiện tại khi ngày thay đổi
    [SerializeField] private DateInfoParameterEventChannelSO onDateChanged;
    // Phát sinh sự kiện khi ngày thay đổi
    [SerializeField] private IntParameterEventChannelSO onDayChanged;
    // //Phát sinh khi năm thay đổi
    // [SerializeField] private VoidEventChannelSO onYearChanged;
    //
    // [SerializeField] private IntParameterEventChannelSO onTimeSkip;

    [Header("Sự kiện nghe sinh khi mùa thay đổi")]
    [SerializeField] private SeasonDataParameterEventChannelSO onSeasonChangedEvent;


    void Awake()
    {
        // Khởi tạo cơ sở dữ liệu trạng thái
        stateDatabase.Initialize();

        // Chuyển sang trạng thái bình thường khi bắt đầu
        SwitchState(stateDatabase.TryGet("Normal", out BaseActiveTimeStateSO normalState) ? normalState.GetKey() : null);
    }

    void OnApplicationQuit()
    {
    }

    public DateAndTimeSO TimeAndDate => timeAndDate;
    public float TimeCounter
    {
        get => _timeCounter; set => _timeCounter = value;
    }
    // Hàm thêm thời gian dựa trên deltaTime đã được tính toán từ tick logic
    private void AddTime(float deltaTime)
    {
        // Cập nhật thời gian thực tế
        _timeCounter += deltaTime;

        // Cập nhật thời gian và ngày tháng dựa trên timeCouter
        if (_timeCounter >= 1f)
        {
            timeAndDate.Minute++;
            _timeCounter = 0f;
            // OnMinuteChanged();

            if (timeAndDate.Minute >= 60)
            {
                timeAndDate.Minute = 0;

                timeAndDate.Hour++;
                OnHourChanged();

                if (timeAndDate.Hour >= 24)
                {
                    timeAndDate.Hour = 0;

                    timeAndDate.Day++;
                    OnDayChanged();
                    //SaveCurrentDate(currentDate, timeAndDate);
                }
            }

            // Phát sinh sự kiện thay đổi thời gian
            //SaveCurrentTime(currentTime, timeAndDate);
            OnTimeChanged();

        }
    }
    public void SetIsSkipTime(bool value)
    {
        isSkipTime = value;
    }
    public int HoursToSkip => hoursToSkip;
    public void SetHoursToSkip(int value)
    {
        hoursToSkip = value;
    }
    public bool IsSkipTime => isSkipTime;

    public void SetIsFastForward(bool value)
    {
        isFastForward = value;
    }
    // Cập nhật thời gian dựa trên tick logic
    protected virtual void Update()
    {
        // Cập nhật thời gian dựa trên tick logic
        if (tickLogic.ShouldTick(ref _deltaTime, GetCurrentState() as BaseActiveTimeStateSO != null ? (GetCurrentState() as BaseActiveTimeStateSO).GetTimeScale() : 0f))
        {
            AddTime(1f);
        }

        base.Update();
    }

    protected override IStateDatabase GetDatabase()
    {
        return stateDatabase;
    }
    void OnEnable()
    {
        // Đăng ký lắng nghe sự kiện thay đổi mùa từ bên ngoài
        //onSeasonChanged.RegisterListener(HandleSeasonChanged);
        onSeasonChangedEvent.RegisterListener(HandleSeasonChanged);

    }

    void OnDisable()
    {
        // Hủy đăng ký lắng nghe sự kiện thay đổi mùa từ bên ngoài
        //onSeasonChanged.UnregisterListener(HandleSeasonChanged);
        onSeasonChangedEvent.UnregisterListener(HandleSeasonChanged);
    }

    // EVENTS //
    // Xử lý sự kiện thay đổi mùa từ bên ngoài
    private void HandleSeasonChanged(SeasonData newSeasonInfo)
    {
        if (timeAndDate.Day >= newSeasonInfo.DayToChangeSeason)
        {
            timeAndDate.Day = 1;
            // OnDayChanged();
            if (newSeasonInfo.IsLastSeason)
            {
                timeAndDate.Year++;
                // OnYearChanged();
            }
            OnDateChanged();
        }
    }

    // Sự kiện phát sinh khi thời gian thay đổi
    public void OnTimeChanged()
    {
        onTimeChanged.RaiseEvent(timeAndDate.CurrentTime);
    }

    // public void OnMinuteChanged()
    // {
    //     onMinuteChanged.RaiseEvent();
    // }

    public void OnHourChanged()
    {
        onHourChanged.RaiseEvent();
    }

    public void OnDateChanged()
    {
        onDateChanged.RaiseEvent(timeAndDate.CurrentDate);
    }
    public void OnDayChanged()
    {
        onDayChanged.RaiseEvent(timeAndDate.Day);
    }
    // public void OnYearChanged()
    // {
    //     onYearChanged.RaiseEvent();
    // }
    // public void OnTimeSkip(int hoursToSkip)
    // {
    //     onTimeSkip.RaiseEvent(hoursToSkip);
    // }

}