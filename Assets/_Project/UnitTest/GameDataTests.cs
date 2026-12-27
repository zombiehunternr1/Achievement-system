using System;
using NUnit.Framework;
using UnityEngine;

public class GameDataTests
{
    [Serializable]
    private class TestSaveData
    {
        public int Number;
        public string Text;
    }

    [Test]
    public void Section_SurvivesSaveAndLoad()
    {
        TestSaveData original = new TestSaveData();
        original.Number = 7;
        original.Text = "Feather";

        GameData gameData = new GameData();
        gameData.SetSection("Test", original, 1, 4);

        string json = JsonUtility.ToJson(gameData);
        GameData loaded = JsonUtility.FromJson<GameData>(json);

        bool found = loaded.TryGetSection("Test", out TestSaveData result);

        Assert.IsTrue(found);
        Assert.AreEqual(7, result.Number);
        Assert.AreEqual("Feather", result.Text);
        Assert.AreEqual(25, loaded.GetSectionPercentage("Test"));
    }

    [Test]
    public void MissingSection_IsNotFound()
    {
        GameData gameData = new GameData();

        bool found = gameData.TryGetSection("Missing", out TestSaveData result);

        Assert.IsFalse(found);
        Assert.IsNull(result);
        Assert.AreEqual(0, gameData.GetSectionPercentage("Missing"));
    }
}