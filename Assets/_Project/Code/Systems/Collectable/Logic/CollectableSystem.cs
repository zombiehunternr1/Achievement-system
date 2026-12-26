using UnityEngine;

public class CollectableSystem : MonoBehaviour
{
    [Header("Collectable References")]
    [SerializeField] private CollectableList _allCollectablesListReference;

    [Header("Saving")]
    [SerializeField] private string _saveKey = "Collectables";

    [Header("Event Channels")]
    [SerializeField] private EventChannel _checkCollectableRequest;
    [SerializeField] private EventChannel _updateCollectablesStatus;
    [SerializeField] private EventChannel _updateProgression;
    [SerializeField] private EventChannel _saveGame;

    public void UpdateCollectable(EventPayload payload)
    {
        CollectableItem collectable = EventReader.Get<CollectableItem>(payload);
        EventDispatcher.Raise(_checkCollectableRequest, collectable);
        EventDispatcher.Raise(_updateCollectablesStatus);
        EventDispatcher.Raise(_saveGame);
    }

    public void ResetAllCollectables()
    {
        foreach (CollectableItem collectable in _allCollectablesListReference.CollectablesList)
        {
            if (collectable.ItemAmountType == CollectionItemAmount.SingleItem)
            {
                collectable.SetCollectableStatus(false);
                collectable.SetCurrentAmount(0);
            }

            for (int i = 0; i < collectable.MultiCollectables; i++)
            {
                collectable.SetCollectableStatusFromList(i, false);
                collectable.SetCurrentAmountFromList(i, 0);
            }
        }

        EventDispatcher.Raise(_updateCollectablesStatus);
    }

    #region Saving & Loading

    public void UpdateData(EventPayload payload)
    {
        if (!EventReader.TryGet<SaveLoadRequest>(payload, out SaveLoadRequest request))
        {
            return;
        }

        if (request.IsLoading)
        {
            LoadCollectableStatusFromGameData(request.Data);
        }
        else
        {
            SaveCollectableStatusToGameData(request.Data);
        }

        EventDispatcher.Raise(_updateProgression, request.Data);
    }

    private void LoadCollectableStatusFromGameData(GameData gameData)
    {
        if (!gameData.TryGetSection(_saveKey, out CollectableSaveData saveData))
        {
            saveData = new CollectableSaveData();
        }

        foreach (CollectableItem collectable in _allCollectablesListReference.CollectablesList)
        {
            collectable.LoadCollectableStatus(saveData);
        }

        EventDispatcher.Raise(_updateCollectablesStatus, gameData);
    }

    private void SaveCollectableStatusToGameData(GameData gameData)
    {
        CollectableSaveData saveData = new CollectableSaveData();

        foreach (CollectableItem collectable in _allCollectablesListReference.CollectablesList)
        {
            collectable.SaveCollectableStatus(saveData);
        }

        gameData.SetSection(_saveKey, saveData, saveData.CollectedCount, saveData.Statuses.Count);
    }
    #endregion
}