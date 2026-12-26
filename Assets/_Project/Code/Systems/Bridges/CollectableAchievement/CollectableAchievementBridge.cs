using System.Collections.Generic;
using UnityEngine;

public class CollectableAchievementBridge : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private AchievementSystem _achievementSystem;

    // Called via EventListenerGroup when progression is updated
    public void RefreshProgressionDisplays(EventPayload payload)
    {
        List<AchievementType> allAchievements = _achievementSystem.GetAllAchievements();

        for (int i = 0; i < allAchievements.Count; i++)
        {
            AchievementType achievement = allAchievements[i];

            if (!UsesExternalRequirement(achievement))
            {
                continue;
            }

            _achievementSystem.RaiseUIStatus(achievement, GetProgressionString(achievement));
        }
    }

    // Called via EventListenerGroup when a collectable is collected
    public void CheckCollectableRequest(EventPayload payload)
    {
        CollectableItem collectable = EventReader.Get<CollectableItem>(payload);
        List<AchievementType> allAchievements = _achievementSystem.GetAllAchievements();
        List<AchievementType> triggeredAchievements = new List<AchievementType>();

        for (int i = 0; i < allAchievements.Count; i++)
        {
            AchievementType achievement = allAchievements[i];

            if (!UsesExternalRequirement(achievement) || _achievementSystem.IsUnlocked(achievement.AchievementId))
            {
                continue;
            }

            if (!achievement.Requirement.IsRelatedTo(collectable))
            {
                continue;
            }

            _achievementSystem.RaiseUIStatus(achievement, GetProgressionString(achievement));

            if (achievement.Requirement.IsMet(collectable))
            {
                triggeredAchievements.Add(achievement);
            }
        }

        _achievementSystem.ProcessTriggeredAchievements(triggeredAchievements);
    }

    private bool UsesExternalRequirement(AchievementType achievement)
    {
        return achievement.CompletionEnumRequirement == CompletionRequirementType.CollectableRequirement
            && achievement.Requirement != null;
    }

    private string GetProgressionString(AchievementType achievement)
    {
        (int currentAmount, int goalAmount) = achievement.Requirement.GetProgress();
        return achievement.FormatProgressionDisplay(currentAmount, goalAmount);
    }
}