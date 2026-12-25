using System;
using System.Threading.Tasks;
using UnityEngine;

public class SaveLoadSystem : MonoBehaviour
{
    [Header("File Storage Config")]
    [SerializeField] private string _fileName;
    [SerializeField] private bool _useEncryption;

    [Header("Debugging")]
    [SerializeField] private bool _disableDataPersistence = false;
    [SerializeField] private bool _initializeDataIfNull = false;
    [SerializeField] private bool _overrideSelectedProfileId = false;
    [SerializeField] private string _profileName = "Game Data";

    [Header("Event Channels")]
    [SerializeField] private EventChannel _resetGame;
    [SerializeField] private EventChannel _updateAchievementData;
    [SerializeField] private EventChannel _updateCollectableData;
    [SerializeField] private EventChannel _updateProgression;

    private GameData _gameData;
    private FileDataHandler _dataHandler;
    private string _selectedProfileId = "";
    private bool _isLoading;

    private void Awake()
    {
        if (_disableDataPersistence)
        {
            Debug.LogWarning("Data persistence is currently disabled!");
        }

        _dataHandler = new FileDataHandler(Application.persistentDataPath, _fileName, _useEncryption);
        InitializeSelectedProfileId();
    }

    private void Start()
    {
        LoadGame();
    }

    public void NewGame()
    {
        _gameData = new GameData();
        EventDispatcher.Raise(_resetGame);
        SaveGame();
    }

    public void LoadGame()
    {
        if (_disableDataPersistence)
        {
            return;
        }
        // Start async load of saved game state (fire-and-forget)
        // It will automatically clear itself after it finishes
        _ = LoadGameAsync();
    }

    private async Task LoadGameAsync()
    {
        _gameData = _dataHandler.Load(_selectedProfileId);

        if (_gameData == null && _initializeDataIfNull)
        {
            NewGame();
            return;
        }

        if (_gameData == null)
        {
            return;
        }

        _isLoading = true;
        try
        {
            await LoadAllSystems();
        }
        finally
        {
            _isLoading = false;
        }

        EventDispatcher.Raise(_updateProgression, _gameData);
    }

    public void SaveGame()
    {
        if (_disableDataPersistence)
        {
            return;
        }

        if (_isLoading)
        {
            return;
        }

        if (_gameData == null)
        {
            Debug.LogWarning("No data was found! A new game needs to be started before data can be saved!");
            return;
        }

        _gameData.SetLastUpdated(DateTime.Now.ToBinary());
        SaveAllSystems();
        _dataHandler.Save(_gameData, _selectedProfileId);

        EventDispatcher.Raise(_updateProgression, _gameData);
    }

    private void InitializeSelectedProfileId()
    {
        _selectedProfileId = _dataHandler.MostRecentlyUpdatedProfileId;

        if (_overrideSelectedProfileId)
        {
            _selectedProfileId = _profileName;
            Debug.LogWarning("Overrode selected profile ID with test ID: " + _profileName);
        }
        if (string.IsNullOrEmpty(_selectedProfileId))
        {
            _selectedProfileId = _profileName;
        }
    }

    private async Task LoadAllSystems()
    {
        SaveLoadRequest request = new SaveLoadRequest(_gameData, true);
        EventDispatcher.Raise(_updateCollectableData, request);
        await Task.Yield();
        EventDispatcher.Raise(_updateAchievementData, request);
    }

    private void SaveAllSystems()
    {
        SaveLoadRequest request = new SaveLoadRequest(_gameData, false);
        EventDispatcher.Raise(_updateCollectableData, request);
        EventDispatcher.Raise(_updateAchievementData, request);
    }

    private void OnApplicationQuit()
    {
        SaveGame();
    }
}