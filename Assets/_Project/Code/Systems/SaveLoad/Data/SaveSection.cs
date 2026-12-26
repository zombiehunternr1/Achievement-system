using System;
using UnityEngine;

[Serializable]
public class SaveSection
{
    [SerializeField] private string _json;
    [SerializeField] private int _completedCount;
    [SerializeField] private int _totalCount;

    public string Json
    {
        get
        {
            return _json;
        }
    }

    public int CompletedCount
    {
        get
        {
            return _completedCount;
        }
    }

    public int TotalCount
    {
        get
        {
            return _totalCount;
        }
    }

    public SaveSection(string json, int completedCount, int totalCount)
    {
        _json = json;
        _completedCount = completedCount;
        _totalCount = totalCount;
    }
}