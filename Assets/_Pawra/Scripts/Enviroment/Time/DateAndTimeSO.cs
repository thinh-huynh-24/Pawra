using UnityEngine;

[System.Serializable]
public struct TimeInfo
{
    [SerializeField] private int hour;
    [SerializeField] private int minute;
    public int Hour { get => hour; set => hour = value; }
    public int Minute { get => minute; set => minute = value; }
}
[System.Serializable]
public struct DateInfo
{
    [SerializeField] private int day;
    [SerializeField] private int year;
    public int Day { get => day; set => day = value; }
    public int Year { get => year; set => year = value; }
}

[CreateAssetMenu(fileName = "DateAndTimeSO", menuName = "Save/DateAndTimeSO")]
public class DateAndTimeSO : ScriptableObject
{


    [Header("Giờ và phút hiện tại")]
    [SerializeField] private TimeInfo currentTime;

    [Header("Ngày, tháng và năm hiện tại")]
    [SerializeField] private DateInfo currentDate;

    public TimeInfo CurrentTime { get => currentTime; set => currentTime = value; }
    public int Hour { get => currentTime.Hour; set => currentTime.Hour = value; }
    public int Minute { get => currentTime.Minute; set => currentTime.Minute = value; }
    public DateInfo CurrentDate { get => currentDate; set => currentDate = value; }
    public int Day { get => currentDate.Day; set => currentDate.Day = value; }
    public int Year { get => currentDate.Year; set => currentDate.Year = value; }

}