using System;
using UnityEngine;

[Serializable]
public class AchievementSaveData
{
    [SerializeField] private SerializableDictionary<string, AchievementDTO> _achievements = new SerializableDictionary<string, AchievementDTO>();

    public SerializableDictionary<string, AchievementDTO> Achievements
    {
        get
        {
            return _achievements;
        }
    }

    public void SetAchievement(string id, string title, bool isUnlocked, float currentAmount)
    {
        _achievements[id] = new AchievementDTO(title, isUnlocked, currentAmount);
    }

    public int UnlockedCount
    {
        get
        {
            int count = 0;
            foreach (AchievementDTO achievement in _achievements.Values)
            {
                if (achievement.IsUnlocked)
                {
                    count++;
                }
            }
            return count;
        }
    }
}