using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AchievementSystem : MonoBehaviour, IStartupStep
{
    [Header("Achievement List Reference")]
    [SerializeField] private AchievementTypeList _allAchievementsListReference;
    [Header("Saving")]
    [SerializeField] private string _saveKey = "Achievements";

    [Header("Event Channels")]
    [SerializeField] private EventChannel _setupAchievementUI;
    [SerializeField] private EventChannel _updateAchievementUIStatus;
    [SerializeField] private EventChannel _achievementUnlockedUI;
    [SerializeField] private EventChannel _updateProgression;
    [SerializeField] private EventChannel _saveGame;

    private readonly Dictionary<string, bool> _unlockedState = new Dictionary<string, bool>();

    public bool IsUnlocked(string achievementId)
    {
        if (_unlockedState.TryGetValue(achievementId, out bool value))
        {
            return value;
        }

        return false;
    }

    public IEnumerator Initialize()
    {
        EventDispatcher.Raise(_setupAchievementUI, _allAchievementsListReference.AllAchievements);
        yield break;
    }

    public List<AchievementType> GetAllAchievements()
    {
        return _allAchievementsListReference.AllAchievements;
    }

    public void ResetAllAchievements()
    {
        List<AchievementType> allAchievements = _allAchievementsListReference.AllAchievements;

        for (int i = 0; i < allAchievements.Count; i++)
        {
            AchievementType achievement = allAchievements[i];
            _unlockedState[achievement.AchievementId] = false;
            achievement.SetCurrentValue(0);
            StartCoroutine(DelayUpdateUnlockedStatus(achievement));
        }

        EventDispatcher.Raise(_saveGame);
    }

    public void UpdateReceivedAchievement(EventPayload payload)
    {
        AchievementTrigger trigger = EventReader.Get<AchievementTrigger>(payload);
        AchievementType achievement = FindAchievementById(trigger.Id);

        if (achievement == null)
        {
            Debug.LogWarning("Couldn't find achievement with ID: " + trigger.Id);
            return;
        }

        if (IsEligibleForUnlock(achievement, trigger.Value))
        {
            UnlockAchievement(achievement);
        }
        else
        {
            RaiseUIStatus(achievement);
        }
    }

    public void ProcessTriggeredAchievements(List<AchievementType> confirmedAchievements)
    {
        List<AchievementType> allAchievements = _allAchievementsListReference.AllAchievements;

        Dictionary<AchievementType, List<AchievementType>> dependencyGraph =
            BuildDependencyGraph(confirmedAchievements, allAchievements);

        List<AchievementType> sorted = TopologicalSort(dependencyGraph);

        for (int i = 0; i < sorted.Count; i++)
        {
            AchievementType achievement = sorted[i];

            if (confirmedAchievements.Contains(achievement))
            {
                UnlockAchievement(achievement);
            }
            else
            {
                if (IsEligibleForUnlock(achievement))
                {
                    UnlockAchievement(achievement);
                }
            }
        }
    }

    private void UnlockAchievement(AchievementType achievement)
    {
        if (IsUnlocked(achievement.AchievementId))
        {
            return;
        }

        _unlockedState[achievement.AchievementId] = true;

        EventDispatcher.Raise(_saveGame);
        RaiseUIStatus(achievement);
        EventDispatcher.Raise(_achievementUnlockedUI,
            new AchievementStatusPayload(
                achievement,
                true,
                achievement.GetProgressionDisplay(IsUnlocked)));

        CheckPendingAchievementUnlocks();
    }

    private void CheckPendingAchievementUnlocks()
    {
        List<AchievementType> allAchievements = _allAchievementsListReference.AllAchievements;

        for (int i = 0; i < allAchievements.Count; i++)
        {
            AchievementType achievement = allAchievements[i];

            if (achievement.CompletionEnumRequirement != CompletionRequirementType.AchievementRequirement ||
                IsUnlocked(achievement.AchievementId))
            {
                continue;
            }

            if (achievement.IsAchievementGoalReached(IsUnlocked))
            {
                UnlockAchievement(achievement);
                return;
            }

            RaiseUIStatus(achievement);
        }
    }

    // Core version — used for all requirement types the core handles natively
    public void RaiseUIStatus(AchievementType achievement)
    {
        EventDispatcher.Raise(_updateAchievementUIStatus,
            new AchievementStatusPayload(
                achievement,
                IsUnlocked(achievement.AchievementId),
                achievement.GetProgressionDisplay(IsUnlocked)));
    }

    // Extension version — called by CollectableAchievementBridge with a
    // pre-computed string for achievements the core cannot display on its own
    public void RaiseUIStatus(AchievementType achievement, string progressionDisplay)
    {
        EventDispatcher.Raise(_updateAchievementUIStatus,
            new AchievementStatusPayload(
                achievement,
                IsUnlocked(achievement.AchievementId),
                progressionDisplay));
    }

    #region Coroutines

    private IEnumerator DelayUpdateUnlockedStatus(AchievementType achievement)
    {
        yield return new WaitForSeconds(0.01f);

        if (achievement.CompletionEnumRequirement == CompletionRequirementType.ExternalRequirement)
        {
            yield break;
        }

        RaiseUIStatus(achievement);
    }

    #endregion

    #region Saving & Loading
    public void UpdateData(EventPayload payload)
    {
        if (!EventReader.TryGet<SaveLoadRequest>(payload, out SaveLoadRequest request))
        {
            return;
        }

        if (request.IsLoading)
        {
            LoadAchievementDataFromGameData(request.Data);
        }
        else
        {
            SaveAchievementDataToGameData(request.Data);
        }

        EventDispatcher.Raise(_updateProgression, request.Data);
    }

    private void LoadAchievementDataFromGameData(GameData gameData)
    {
        if (!gameData.TryGetSection(_saveKey, out AchievementSaveData saveData))
        {
            saveData = new AchievementSaveData();
        }

        List<AchievementType> allAchievements = _allAchievementsListReference.AllAchievements;

        for (int i = 0; i < allAchievements.Count; i++)
        {
            AchievementType achievement = allAchievements[i];
            saveData.Achievements.TryGetValue(achievement.AchievementId, out AchievementDTO dto);

            bool isUnlocked = false;

            if (dto != null)
            {
                isUnlocked = dto.IsUnlocked;
            }

            _unlockedState[achievement.AchievementId] = isUnlocked;
            achievement.LoadAchievementStatus(dto);
            RaiseUIStatus(achievement);
        }
    }

    private void SaveAchievementDataToGameData(GameData gameData)
    {
        AchievementSaveData saveData = new AchievementSaveData();

        foreach (AchievementType achievement in _allAchievementsListReference.AllAchievements)
        {
            achievement.SaveAchievementStatus(saveData, IsUnlocked(achievement.AchievementId));
        }

        gameData.SetSection(_saveKey, saveData, saveData.UnlockedCount, saveData.Achievements.Count);
    }

    #endregion

    #region Helpers

    private AchievementType FindAchievementById(string achievementID)
    {
        List<AchievementType> allAchievements = _allAchievementsListReference.AllAchievements;

        for (int i = 0; i < allAchievements.Count; i++)
        {
            AchievementType achievement = allAchievements[i];

            if (achievement != null && achievement.AchievementId == achievementID)
            {
                return achievement;
            }
        }

        return null;
    }

    private List<AchievementType> TopologicalSort(
        Dictionary<AchievementType, List<AchievementType>> dependencyGraph)
    {
        List<AchievementType> sortedList = new List<AchievementType>();
        HashSet<AchievementType> visited = new HashSet<AchievementType>();

        void Visit(AchievementType node)
        {
            if (visited.Contains(node))
            {
                return;
            }

            visited.Add(node);

            List<AchievementType> neighbors = dependencyGraph[node];

            for (int i = 0; i < neighbors.Count; i++)
            {
                Visit(neighbors[i]);
            }

            sortedList.Add(node);
        }

        foreach (AchievementType achievement in dependencyGraph.Keys)
        {
            Visit(achievement);
        }

        sortedList.Reverse();
        return sortedList;
    }

    private Dictionary<AchievementType, List<AchievementType>> BuildDependencyGraph(
        List<AchievementType> triggeredAchievements,
        List<AchievementType> allAchievements)
    {
        Dictionary<AchievementType, List<AchievementType>> dependencyGraph =
            new Dictionary<AchievementType, List<AchievementType>>();

        for (int i = 0; i < triggeredAchievements.Count; i++)
        {
            AchievementType achievement = triggeredAchievements[i];

            if (!dependencyGraph.ContainsKey(achievement))
            {
                dependencyGraph[achievement] = new List<AchievementType>();
            }

            for (int j = 0; j < allAchievements.Count; j++)
            {
                AchievementType maybeDependent = allAchievements[j];

                if (!maybeDependent.IsUnlockedAfterAchievement || IsUnlocked(maybeDependent.AchievementId))
                {
                    continue;
                }

                if (maybeDependent.UnlockAfterAchievements.Contains(achievement))
                {
                    if (!dependencyGraph.ContainsKey(maybeDependent))
                    {
                        dependencyGraph[maybeDependent] = new List<AchievementType>();
                    }

                    if (!dependencyGraph[achievement].Contains(maybeDependent))
                    {
                        dependencyGraph[achievement].Add(maybeDependent);
                    }
                }
            }
        }

        return dependencyGraph;
    }

    private bool IsEligibleForUnlock(AchievementType achievement, object context = null)
    {
        if (IsUnlocked(achievement.AchievementId))
        {
            return false;
        }

        switch (achievement.CompletionEnumRequirement)
        {
            case CompletionRequirementType.NoRequirement:
                {
                    return true;
                }
            case CompletionRequirementType.ValueRequirement:
                {
                    if (context != null)
                    {
                        achievement.SetCurrentValue(context);
                    }

                    return achievement.IsValueGoalReached;
                }
            case CompletionRequirementType.AchievementRequirement:
                {
                    return achievement.IsAchievementGoalReached(IsUnlocked);
                }
        }

        return false;
    }

    #endregion
}