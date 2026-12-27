using System;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class FileDataHandlerTests
{
    private const string ProfileId = "Test Profile";
    private const string FileName = "data.game";
    private string _folder;

    [Serializable]
    private class TestSaveData
    {
        public string Text;
    }

    [SetUp]
    public void SetUp()
    {
        _folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, true);
        }
    }

    [TestCase("")]
    [TestCase("not a save file")]
    public void BrokenFile_IsRestoredFromBackup(string brokenContent)
    {
        FileDataHandler handler = new FileDataHandler(_folder, FileName, false);
        handler.Save(CreateData("Feather"), ProfileId);
        File.WriteAllText(Path.Combine(_folder, ProfileId, FileName), brokenContent);

        LogAssert.Expect(LogType.Warning, new Regex("Failed to load data file"));
        LogAssert.Expect(LogType.Warning, new Regex("Had to roll back"));
        GameData loaded = handler.Load(ProfileId);

        AssertText(loaded, "Feather");
    }

    [Test]
    public void EncryptedSave_KeepsAccentedCharacters()
    {
        FileDataHandler handler = new FileDataHandler(_folder, FileName, true);
        handler.Save(CreateData("Café ê ë ü"), ProfileId);

        GameData loaded = handler.Load(ProfileId);

        AssertText(loaded, "Café ê ë ü");
    }

    private GameData CreateData(string text)
    {
        TestSaveData data = new TestSaveData();
        data.Text = text;

        GameData gameData = new GameData();
        gameData.SetSection("Test", data, 0, 1);
        return gameData;
    }

    private void AssertText(GameData gameData, string expected)
    {
        Assert.IsNotNull(gameData);
        Assert.IsTrue(gameData.TryGetSection("Test", out TestSaveData result));
        Assert.AreEqual(expected, result.Text);
    }
}