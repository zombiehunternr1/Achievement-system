using System;
using UnityEngine;

[Serializable]
public class GameData
{
    [SerializeField] private long _lastUpdated;
    [SerializeField] private SerializableDictionary<string, SaveSection> _sections = new SerializableDictionary<string, SaveSection>();

    public long LastUpdated
    {
        get
        {
            return _lastUpdated;
        }
    }

    public int PercentageTotalComplete
    {
        get
        {
            int completedCount = 0;
            int totalCount = 0;

            foreach (SaveSection section in _sections.Values)
            {
                completedCount += section.CompletedCount;
                totalCount += section.TotalCount;
            }

            return CalculatePercentage(completedCount, totalCount);
        }
    }

    public int GetSectionPercentage(string key)
    {
        if (_sections.TryGetValue(key, out SaveSection section))
        {
            return CalculatePercentage(section.CompletedCount, section.TotalCount);
        }

        return 0;
    }

    public void SetSection(string key, object data, int completedCount, int totalCount)
    {
        _sections[key] = new SaveSection(JsonUtility.ToJson(data), completedCount, totalCount);
    }

    public bool TryGetSection<T>(string key, out T data) where T : class
    {
        if (_sections.TryGetValue(key, out SaveSection section))
        {
            data = JsonUtility.FromJson<T>(section.Json);
            return data != null;
        }

        data = null;
        return false;
    }

    public void SetLastUpdated(long value)
    {
        _lastUpdated = value;
    }

    private int CalculatePercentage(int completedCount, int totalCount)
    {
        if (totalCount == 0)
        {
            return 0;
        }

        return completedCount * 100 / totalCount;
    }
}