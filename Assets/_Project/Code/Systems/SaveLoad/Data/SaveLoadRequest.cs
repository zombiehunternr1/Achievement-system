public readonly struct SaveLoadRequest
{
    public readonly GameData Data;
    public readonly bool IsLoading;
    public SaveLoadRequest(GameData data, bool isLoading)
    {
        Data = data;
        IsLoading = isLoading;
    }
}