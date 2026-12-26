using UnityEngine;

public abstract class AchievementRequirement : ScriptableObject
{
    // Is this source (for example a collected item) relevant to this requirement?
    public abstract bool IsRelatedTo(object source);

    // Has the requirement been completed?
    public abstract bool IsMet(object source);

    public abstract (int currentAmount, int goalAmount) GetProgress();
}