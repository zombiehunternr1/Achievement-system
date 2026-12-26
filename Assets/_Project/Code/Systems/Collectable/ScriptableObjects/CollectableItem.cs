using UnityEngine;

[CreateAssetMenu(fileName = "Collectable", menuName = "Scriptable Objects/Systems/Collectables/Collectable item")]
public class CollectableItem : CollectableBase
{
    [SerializeField] private CollectibleType _collectableCategory;

    public CollectibleType CollectableCategory
    {
        get
        {
            return _collectableCategory;
        }
    }

    public void LoadCollectableStatus(CollectableSaveData saveData)
    {
        if (ItemAmountType == CollectionItemAmount.SingleItem)
        {
            LoadSingleCollectableStatus(saveData);
        }
        else
        {
            LoadMultiCollectableStatus(saveData);
        }
    }

    public void SaveCollectableStatus(CollectableSaveData saveData)
    {
        if (ItemAmountType == CollectionItemAmount.SingleItem)
        {
            SaveSingleCollectableStatus(saveData);
        }
        else
        {
            SaveMultiCollectableStatus(saveData);
        }
    }

    private void LoadSingleCollectableStatus(CollectableSaveData saveData)
    {
        if (!saveData.Statuses.TryGetValue(CollectableId, out CollectableStatusDTO status))
        {
            SetCollectableStatus(false);
            SetCurrentAmount(0);
            return;
        }

        SetCollectableStatus(status.IsCollected);
        SetCurrentAmount(status.CurrentAmount);
    }

    private void LoadMultiCollectableStatus(CollectableSaveData saveData)
    {
        for (int i = 0; i < MultiCollectables; i++)
        {
            if (!saveData.Statuses.TryGetValue(CollectableIdFromList(i), out CollectableStatusDTO status))
            {
                SetCollectableStatusFromList(i, false);
                SetCurrentAmountFromList(i, 0);
                continue;
            }

            SetCollectableStatusFromList(i, status.IsCollected);
            SetCurrentAmountFromList(i, status.CurrentAmount);
        }
    }

    private void SaveSingleCollectableStatus(CollectableSaveData saveData)
    {
        saveData.SetStatus(CollectableId, name, IsCollected, CurrentAmount);
    }

    private void SaveMultiCollectableStatus(CollectableSaveData saveData)
    {
        for (int i = 0; i < MultiCollectables; i++)
        {
            saveData.SetStatus(CollectableIdFromList(i), name, IsCollectedFromList(i), CurrentAmountFromList(i));
        }
    }
}