using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class CollectableData
{
    [SerializeField] private CollectableRequirementType _collectableRequirement;
    [SerializeField] private CollectableItem _collectableReference;
    [SerializeField] private CollectableList _collectableListReference;
    [Tooltip("This value is for the minimum amount required per collectable type in the list")]
    [SerializeField] private int _minimumGoalAmount;

    public CollectableRequirementType CollectableRequirement
    {
        get
        {
            return _collectableRequirement;
        }
    }

    public (int currentAmount, int totalAmount) GetCustomAmountDisplay()
    {
        int currentAmount = GetCurrentCollectedAmountPerCategory();
        int totalAmount = GetUniqueCategoryCount();
        return (currentAmount, totalAmount);
    }

    public (int currentAmount, int totalAmount) GetAllProgressionDisplay()
    {
        int currentAmount = 0;
        int totalAmount = 0;

        foreach (CollectableItem collectable in _collectableListReference.CollectablesList)
        {
            if (collectable.Category == null)
            {
                continue;
            }

            if (collectable.ItemAmountType == CollectionItemAmount.SingleItem)
            {
                if (collectable.IsCollected)
                {
                    currentAmount++;
                }
                totalAmount++;
            }
            else
            {
                (int multiCurrent, int multiTotal) = CalculateMultiCollectableProgression(collectable);
                currentAmount += multiCurrent;
                totalAmount += multiTotal;
            }
        }

        return (currentAmount, totalAmount);
    }

    public (int currentAmount, int totalAmount) GetSingleProgressionDisplay()
    {
        int currentAmount = 0;

        if (_collectableReference.ItemAmountType == CollectionItemAmount.SingleItem)
        {
            if (_collectableReference.IsCollected)
            {
                currentAmount = 1;
            }
            return (currentAmount, 1);
        }

        return CalculateMultiCollectableProgression(_collectableReference);
    }

    public bool IsRequirementMet(CollectableItem collectable)
    {
        if (_collectableRequirement == CollectableRequirementType.SingleCollectable)
        {
            return IsItemRequirementMet(collectable);
        }

        if (_collectableRequirement == CollectableRequirementType.AllCollectables)
        {
            return AreAllCollectablesRequirementMet();
        }

        if (_collectableRequirement == CollectableRequirementType.Custom)
        {
            return AreCategoriesMeetingGoal(_minimumGoalAmount);
        }

        return false;
    }

    public bool IsRelatedToAchievement(CollectableItem collectable)
    {
        if (_collectableRequirement == CollectableRequirementType.SingleCollectable)
        {
            return _collectableReference != null && _collectableReference == collectable;
        }

        return _collectableListReference.CollectablesList.Contains(collectable);
    }

    private Dictionary<CollectableCategory, int> GetCollectableTotalPerCategory()
    {
        Dictionary<CollectableCategory, int> collectedAmountPerCategory = new Dictionary<CollectableCategory, int>();

        foreach (CollectableItem collectable in _collectableListReference.CollectablesList)
        {
            if (collectable.Category == null)
            {
                continue;
            }

            if (!collectedAmountPerCategory.TryGetValue(collectable.Category, out int currentAmount))
            {
                currentAmount = 0;
            }

            if (collectable.ItemAmountType == CollectionItemAmount.SingleItem && collectable.IsCollected)
            {
                currentAmount++;
            }
            else
            {
                for (int i = 0; i < collectable.MultiCollectables; i++)
                {
                    if (collectable.IsCollectedFromList(i))
                    {
                        currentAmount++;
                    }
                }
            }

            collectedAmountPerCategory[collectable.Category] = currentAmount;
        }

        return collectedAmountPerCategory;
    }

    private int GetCurrentCollectedAmountPerCategory()
    {
        int totalCategoriesMeetingGoal = 0;

        foreach (int total in GetCollectableTotalPerCategory().Values)
        {
            if (total >= _minimumGoalAmount)
            {
                totalCategoriesMeetingGoal++;
            }
        }

        return totalCategoriesMeetingGoal;
    }

    private int GetUniqueCategoryCount()
    {
        return GetCollectableTotalPerCategory().Count;
    }

    private (int currentAmount, int totalAmount) CalculateMultiCollectableProgression(CollectableItem collectable)
    {
        int currentAmount = 0;
        int totalAmount = collectable.MultiCollectables;

        for (int i = 0; i < totalAmount; i++)
        {
            if (collectable.IsCollectedFromList(i))
            {
                currentAmount++;
            }
        }

        return (currentAmount, totalAmount);
    }

    private bool AreCategoriesMeetingGoal(int goalAmount)
    {
        foreach (int total in GetCollectableTotalPerCategory().Values)
        {
            if (total < goalAmount)
            {
                return false;
            }
        }

        return true;
    }

    private bool AreRequirementsMetForCollectable(CollectableItem collectable)
    {
        if (collectable.ItemAmountType == CollectionItemAmount.SingleItem)
        {
            return collectable.IsCollected;
        }

        for (int i = 0; i < collectable.MultiCollectables; i++)
        {
            if (!collectable.IsCollectedFromList(i))
            {
                return false;
            }
        }

        return true;
    }

    private bool IsItemRequirementMet(CollectableItem collectable)
    {
        return AreRequirementsMetForCollectable(collectable) && _collectableReference.IsMatchingId(collectable.CollectableId);
    }

    private bool AreAllCollectablesRequirementMet()
    {
        foreach (CollectableItem collectable in _collectableListReference.CollectablesList)
        {
            if (collectable.Category == null)
            {
                continue;
            }

            if (!AreRequirementsMetForCollectable(collectable))
            {
                return false;
            }
        }

        return true;
    }
}