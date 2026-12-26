using UnityEngine;

[CreateAssetMenu(fileName = "CollectableRequirement", menuName = "Scriptable Objects/Systems/Achievements/Collectable requirement")]
public class CollectableRequirement : AchievementRequirement
{
    [SerializeField] private CollectableData _collectableData = new CollectableData();

    public override bool IsRelatedTo(object source)
    {
        CollectableItem collectable = source as CollectableItem;

        if (collectable == null)
        {
            return false;
        }

        return _collectableData.IsRelatedToAchievement(collectable);
    }

    public override bool IsMet(object source)
    {
        CollectableItem collectable = source as CollectableItem;

        if (collectable == null)
        {
            return false;
        }

        return _collectableData.IsRequirementMet(collectable);
    }

    public override (int currentAmount, int goalAmount) GetProgress()
    {
        switch (_collectableData.CollectableRequirement)
        {
            case CollectableRequirementType.SingleCollectable:
                {
                    return _collectableData.GetSingleProgressionDisplay();
                }
            case CollectableRequirementType.AllCollectables:
                {
                    return _collectableData.GetAllProgressionDisplay();
                }
            default:
                {
                    return _collectableData.GetCustomAmountDisplay();
                }
        }
    }
}