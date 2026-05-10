
class Item
{
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public string Description { get; set; } = "";
    public int Quantity { get; set; }
}

class PlayerModel
{
    // 用 LiveData 包装可观察字段——UI 可以订阅变化
    public LiveData<string> Username { get; } = new();
    public LiveData<int> Level { get; } = new();
    public LiveData<int> Gold { get; } = new();
    public LiveData<List<Item>> Inventory { get; } = new();
}