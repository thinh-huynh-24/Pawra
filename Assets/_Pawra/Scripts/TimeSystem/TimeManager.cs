using UnityEngine;
using UnityEngine.InputSystem;


[System.Serializable]
public struct TimeInfo
{
    public int Hour;
    public int Minute;
}

[System.Serializable]
public struct DateInfo
{
    public int Day;
    public int Year;
}

public class TimeManager : BaseSingleton<TimeManager>, ISaveable
{
    [Header("Thời gian hiện tại (Internal)")]
    [SerializeField] private TimeInfo currentTime;

    [Header("Ngày tháng hiện tại (Internal)")]
    [SerializeField] private DateInfo currentDate;

    [Header("Shared Variables (Cho Nông trại, NPC đọc)")]
    [Tooltip("Kéo file CurrentTimeData.asset vào đây")]
    public CurrentTimeVariableSO currentTimeVariable;
    [Tooltip("Kéo file CurrentDateData.asset vào đây")]
    public CurrentDateVariableSO currentDateVariable;

    [Header("Cài đặt tốc độ")]
    [Tooltip("Số giây ngoài đời thực tương ứng với 1 phút trong game")]
    [SerializeField] private float realSecondsPerGameMinute = 0.625f;

    private float timeScaleMultiplier = 1f;

    [Header("Debug Fast Forward")]
    [SerializeField] private float fastForwardMultiplier = 20f;

    [Header("Cài đặt Tua nhanh (Skip Time)")]
    [SerializeField] private float skipTimeMultiplier = 1000f; // Tốc độ chạy vùn vụt khi gọi Skip
    private bool isSkipping = false;
    private int minutesToSkip = 0; // Số phút còn lại cần tua

    [Header("Sự kiện")]
    [SerializeField] private TimeInfoParameterEventChannelSO onTimeChanged;
    [SerializeField] private VoidEventChannelSO onHourChanged;
    [SerializeField] private DateInfoParameterEventChannelSO onDateChanged;
    [SerializeField] private IntParameterEventChannelSO onDayChanged;
    [SerializeField] private SeasonConfigSOParameterEventChannelSO onSeasonChangedEvent;

    private float _accumulatedRealTime = 0f;

    // Public properties để các script khác có thể đọc (read-only)
    public int Hour => currentTime.Hour;
    public int Minute => currentTime.Minute;
    public int Day => currentDate.Day;
    public int Year => currentDate.Year;
    public TimeInfo CurrentTime => currentTime;
    public DateInfo CurrentDate => currentDate;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        UpdateSharedVariables();
    }

    private void OnEnable()
    {
        if (onSeasonChangedEvent != null)
            onSeasonChangedEvent.RegisterListener(HandleSeasonChanged);
    }

    private void OnDisable()
    {
        if (onSeasonChangedEvent != null)
            onSeasonChangedEvent.UnregisterListener(HandleSeasonChanged);
    }

    private void Update()
    {
        HandleDebugInput();

        // Nếu đang skip, dùng tốc độ cực nhanh, nếu không thì dùng tốc độ debug/bình thường
        float currentMultiplier = isSkipping ? skipTimeMultiplier : timeScaleMultiplier;

        _accumulatedRealTime += Time.deltaTime * currentMultiplier;

        if (_accumulatedRealTime >= realSecondsPerGameMinute)
        {
            int minutesToAdd = Mathf.FloorToInt(_accumulatedRealTime / realSecondsPerGameMinute);
            _accumulatedRealTime -= minutesToAdd * realSecondsPerGameMinute;

            // Kiểm soát việc trừ dần số phút khi đang tua nhanh
            if (isSkipping)
            {
                if (minutesToAdd >= minutesToSkip)
                {
                    minutesToAdd = minutesToSkip;
                    isSkipping = false; // Đã đến đích, tắt tua nhanh
                    minutesToSkip = 0;
                }
                else
                {
                    minutesToSkip -= minutesToAdd;
                }
            }

            AdvanceTime(minutesToAdd);
        }
    }

    private void AdvanceTime(int minutesToAdd)
    {
        bool hourChanged = false;
        bool dayChanged = false;

        int totalMinutes = currentTime.Minute + minutesToAdd;
        currentTime.Minute = totalMinutes % 60;
        int hoursToAdd = totalMinutes / 60;

        if (hoursToAdd > 0)
        {
            int totalHours = currentTime.Hour + hoursToAdd;
            currentTime.Hour = totalHours % 24;
            int daysToAdd = totalHours / 24;
            hourChanged = true;

            if (daysToAdd > 0)
            {
                currentDate.Day += daysToAdd;
                dayChanged = true;
            }
        }

        // --- CẬP NHẬT TRẠM TRUNG CHUYỂN NGAY LÚC NÀY ---
        UpdateSharedVariables();

        // Phát sự kiện
        if (onTimeChanged != null)
            onTimeChanged.RaiseEvent(currentTime);

        if (hourChanged)
        {
            if (onHourChanged != null)
                onHourChanged.RaiseEvent();
        }

        if (dayChanged)
        {
            if (onDayChanged != null)
                onDayChanged.RaiseEvent(currentDate.Day);

            if (onDateChanged != null)
                onDateChanged.RaiseEvent(currentDate);
        }
    }

    // Hàm tiện ích: Ghi dữ liệu ra Shared SO
    private void UpdateSharedVariables()
    {
        if (currentTimeVariable != null)
            currentTimeVariable.Value = currentTime;

        if (currentDateVariable != null)
            currentDateVariable.Value = currentDate;
    }

    private void HandleDebugInput()
    {
        // Khi đang dùng hệ thống Skip bằng code thì vô hiệu hóa Debug phím Space
        if (isSkipping)
            return;

        if (Keyboard.current != null && Keyboard.current.spaceKey.isPressed)
        {
            timeScaleMultiplier = fastForwardMultiplier;
        }
        else
        {
            timeScaleMultiplier = 1f;
        }
    }

    // ==========================================
    // CÁC HÀM TUA NHANH THỜI GIAN CÔNG KHAI
    // ==========================================

    /// <summary> Tua nhanh lên phía trước X tiếng </summary>
    public void SkipHours(int hours)
    {
        if (isSkipping || hours <= 0)
            return;

        minutesToSkip = hours * 60;
        isSkipping = true;
    }

    /// <summary> Tua nhanh thời gian đến đúng một giờ cụ thể (Ví dụ: ngủ tới 6h sáng) </summary>
    public void SkipToHour(int targetHour)
    {
        if (isSkipping)
            return;

        int hoursToSkip = 0;
        if (targetHour > Hour)
        {
            hoursToSkip = targetHour - Hour;
        }
        else
        {
            // Nếu target hour nhỏ hơn giờ hiện tại (VD đang 22h, skip tới 6h) -> Tua qua ngày hôm sau
            hoursToSkip = (24 - Hour) + targetHour;
        }

        // Trừ đi số phút lẻ hiện tại để đồng hồ dừng chính xác ở 00 phút
        minutesToSkip = (hoursToSkip * 60) - Minute;

        if (minutesToSkip > 0)
        {
            isSkipping = true;
        }
    }

    private void HandleSeasonChanged(SeasonConfigSO newSeasonConfig)
    {
        // ... (Mình giữ nguyên logic cũ của bạn ở đây)
        if (currentDate.Day >= newSeasonConfig.DaysInSeason)
        {
            currentDate.Day = 1;

            // (Lưu ý: Bạn có thể cần bổ sung biến isLastSeason vào SeasonConfigSO nếu nó đang báo lỗi đỏ)
            // if (newSeasonConfig.isLastSeason) { currentDate.Year++; }

            UpdateSharedVariables(); // Cập nhật lại ngày về 1 ra file SO

            if (onDateChanged != null)
                onDateChanged.RaiseEvent(currentDate);
        }
    }

    // ==========================================
    // TÍNH NĂNG SAVE/LOAD GAME
    // ==========================================
    public void LoadData(GameData data)
    {
        currentTime = data.currentTime;
        currentDate = data.currentDay;

        // Báo cho các Shared SO biết là vừa load game xong
        UpdateSharedVariables();

        if (onTimeChanged != null)
            onTimeChanged.RaiseEvent(currentTime);
        if (onHourChanged != null)
            onHourChanged.RaiseEvent();
        if (onDayChanged != null)
            onDayChanged.RaiseEvent(currentDate.Day);
        if (onDateChanged != null)
            onDateChanged.RaiseEvent(currentDate);
    }

    public void SaveData(ref GameData data)
    {
        data.currentTime = currentTime;
        data.currentDay = currentDate;
    }
}