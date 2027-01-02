using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;

public class SaveLoadSystem : MonoBehaviour, IStartupStep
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
    [Header("Save Participants (load order: top to bottom)")]
    [Tooltip("One 'Update Data' channel per system that saves and loads. Put systems that others depend on first, e.g. collectables before achievements.")]
    [FormerlySerializedAs("_dataChannels")]
    [SerializeField] private List<EventChannel> _saveLoadChannels = new List<EventChannel>();
    [SerializeField] private EventChannel _updateProgression;

    private GameData _gameData;
    private FileDataHandler _dataHandler;
    private string _selectedProfileId = "";
    private bool _isLoading;
    private bool _isSaveRequested;

    private void Awake()
    {
        if (_disableDataPersistence)
        {
            Debug.LogWarning("Data persistence is currently disabled!");
        }

        _dataHandler = new FileDataHandler(Application.persistentDataPath, _fileName, _useEncryption);
        InitializeSelectedProfileId();
    }

    public IEnumerator Initialize()
    {
        if (_disableDataPersistence)
        {
            yield break;
        }

        Task loadTask = LoadGameAsync();

        while (!loadTask.IsCompleted)
        {
            yield return null;
        }

        if (loadTask.IsFaulted)
        {
            Debug.LogException(loadTask.Exception, this);
        }
    }
    private void LateUpdate()
    {
        WritePendingSave();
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
        WritePendingSave(); // Ensure any pending save is written before loading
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
        if (_disableDataPersistence || _isLoading)
        {
            return;
        }

        _isSaveRequested = true;
    }

    private void WritePendingSave()
    {
        if (!_isSaveRequested)
        {
            return;
        }

        _isSaveRequested = false;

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
        foreach (EventChannel channel in _saveLoadChannels)
        {
            EventDispatcher.Raise(channel, request);
            await Task.Yield();
        }
    }

    private void SaveAllSystems()
    {
        SaveLoadRequest request = new SaveLoadRequest(_gameData, false);
        foreach (EventChannel channel in _saveLoadChannels)
        {
            EventDispatcher.Raise(channel, request);
        }
    }

    private void OnApplicationQuit()
    {
        SaveGame();
        WritePendingSave();
    }
}