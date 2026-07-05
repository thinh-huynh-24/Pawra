using UnityEngine;

public class EnviromentManager : BaseSingleton<EnviromentManager>
{
    [Header("Quản lý thời gian")]
    [SerializeField] private TimeManager timeManager;

    [Header("Quản lý mùa")]
    [SerializeField] private SeasonManager seasonManager;

    [Header("Quản lý thời tiết")]
    [SerializeField] private WeatherManager weatherManager;


    // Setup Sigleton instance
    public static EnviromentManager Instance { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Start();
    }

    // void Start()
    // {
    //     // Khởi tạo các quản lý môi trường
    //     if (timeManager != null)
    //     {
    //         timeManager.SetupTime();
    //     }

    //     if (seasonManager != null)
    //     {
    //         seasonManager.SetupSeason();
    //     }

    //     if (weatherManager != null)
    //     {
    //         weatherManager.SetupWeather();
    //     }

    // }
}