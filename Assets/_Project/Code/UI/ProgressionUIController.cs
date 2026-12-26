using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ProgressionUIController : MonoBehaviour
{
    [Header("Total Completion")]
    [SerializeField] private TextMeshProUGUI _totalCompletionProgressionText;
    [SerializeField] private Slider _totalCompletionProgressionSlider;

    [Header("Collection")]
    [SerializeField] private TextMeshProUGUI _collectionProgressionText;
    [SerializeField] private Slider _collectionProgressionSlider;

    [Header("Achievements")]
    [SerializeField] private TextMeshProUGUI _achievementProgressionText;
    [SerializeField] private Slider _achievementProgressionSlider;
    [Header("Save Keys")]
    [SerializeField] private string _collectionSaveKey = "Collectables";
    [SerializeField] private string _achievementSaveKey = "Achievements";

    public void UpdateUIDisplay(EventPayload payload)
    {
        GameData gameData = EventReader.Get<GameData>(payload);
        RefreshDisplay(gameData);
    }

    public void UpdateData(EventPayload payload)
    {
        if (!EventReader.TryGet<SaveLoadRequest>(payload, out SaveLoadRequest request))
        {
            return;
        }

        if (request.IsLoading)
        {
            RefreshDisplay(request.Data);
        }
    }

    private void RefreshDisplay(GameData gameData)
    {
        _totalCompletionProgressionText.text = gameData.PercentageTotalComplete.ToString() + "%";
        _totalCompletionProgressionSlider.value = gameData.PercentageTotalComplete;

        int collectionPercentage = gameData.GetSectionPercentage(_collectionSaveKey);
        _collectionProgressionText.text = collectionPercentage.ToString() + "%";
        _collectionProgressionSlider.value = collectionPercentage;

        int achievementPercentage = gameData.GetSectionPercentage(_achievementSaveKey);
        _achievementProgressionText.text = achievementPercentage.ToString() + "%";
        _achievementProgressionSlider.value = achievementPercentage;
    }
}