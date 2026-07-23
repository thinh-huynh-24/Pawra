using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class SaveLoadManager : MonoBehaviour
{
    [Header("File Storage Config")]
    [SerializeField] private string fileName = "data.json";

    private GameData gameData;
    private List<ISaveable> saveableObjects;
    private FileDataHandler dataHandler;

    public static SaveLoadManager instance { get; private set; }

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Found more than one Save Load Manager in the scene.");
            Destroy(this.gameObject);
            return;
        }
        instance = this;
    }

    private void Start()
    {
        // Khởi tạo File Handler trỏ tới thư mục lưu trữ mặc định của hệ điều hành
        this.dataHandler = new FileDataHandler(Application.persistentDataPath, fileName);
        this.saveableObjects = FindAllSaveableObjects();

        LoadGame();
    }

    public void NewGame()
    {
        this.gameData = new GameData();
    }

    public void LoadGame()
    {
        // 1. Load data từ ổ cứng
        this.gameData = dataHandler.Load();

        // 2. Nếu không có file save, tạo New Game
        if (this.gameData == null)
        {
            Debug.Log("No data was found. Initializing data to defaults.");
            NewGame();
        }

        // 3. Đưa dữ liệu cho toàn bộ các script có implement ISaveable
        foreach (ISaveable saveableObj in saveableObjects)
        {
            saveableObj.LoadData(gameData);
        }

        Debug.Log("Loaded Game.");
    }

    public void SaveGame()
    {
        // 1. Thu thập dữ liệu từ tất cả các script có implement ISaveable
        foreach (ISaveable saveableObj in saveableObjects)
        {
            saveableObj.SaveData(ref gameData);
        }

        // 2. Ghi đè file save vào ổ cứng
        dataHandler.Save(gameData);

        Debug.Log("Saved Game to " + Application.persistentDataPath);
    }

    // Tiện ích: tự động Save khi thoát game (tùy chọn)
    private void OnApplicationQuit()
    {
        SaveGame();
    }

    private List<ISaveable> FindAllSaveableObjects()
    {
        // Tìm tất cả các object kiểu MonoBehaviour có implement interface ISaveable
        IEnumerable<ISaveable> saveables = FindObjectsOfType<MonoBehaviour>()
            .OfType<ISaveable>();

        return new List<ISaveable>(saveables);
    }
}