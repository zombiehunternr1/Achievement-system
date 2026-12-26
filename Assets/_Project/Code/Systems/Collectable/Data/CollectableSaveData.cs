using System;
using UnityEngine;

[Serializable]
public class CollectableSaveData
{
    [SerializeField] private SerializableDictionary<string, CollectableStatusDTO> _statuses = new SerializableDictionary<string, CollectableStatusDTO>();

    public SerializableDictionary<string, CollectableStatusDTO> Statuses
    {
        get
        {
            return _statuses;
        }
    }

    public void SetStatus(string id, string collectableName, bool isCollected, float currentAmount)
    {
        _statuses[id] = new CollectableStatusDTO(collectableName, isCollected, currentAmount);
    }

    public int CollectedCount
    {
        get
        {
            int count = 0;
            foreach (CollectableStatusDTO status in _statuses.Values)
            {
                if (status.IsCollected)
                {
                    count++;
                }
            }
            return count;
        }
    }
}