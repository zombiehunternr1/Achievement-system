using NUnit.Framework;
using UnityEngine;

public class ProgressionDataTests
{
    private ProgressionData CreatePercentageData()
    {
        // 1 is ProgressionDisplayFormat.Percentage
        return JsonUtility.FromJson<ProgressionData>("{\"_progressionEnumDisplay\":1}");
    }

    [Test]
    public void OneOfThree_ShowsThirtyThreePercent()
    {
        string result = CreatePercentageData().GetProgressionDisplayType(1, 3);

        Assert.AreEqual("33%", result);
    }

    [Test]
    public void GoalOfZero_ShowsInvalidGoal()
    {
        string result = CreatePercentageData().GetProgressionDisplayType(1, 0);

        Assert.AreEqual("Invalid goal!", result);
    }
}