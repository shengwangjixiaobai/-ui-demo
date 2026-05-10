static class PlayerService
{
    public static PlayerModel Player { get; } = new();

    //模拟登录
    public static bool Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return false;

        // 更新 Model → 自动触发 LiveData.OnValueChanged → UI 更新
        Player.Username.Value = username;
        Player.Level.Value = 1;
        Player.Gold.Value = 500;

        Player.Inventory.Value = new List<Item>
        {
            new() { Name = "铁剑",   Icon = "/\\", Description = "一把锋利的铁剑",       Quantity = 1 },
            new() { Name = "生命药水", Icon = "!!", Description = "恢复 50 HP",           Quantity = 3 },
            new() { Name = "木盾",    Icon = "[]", Description = "普通的木制盾牌",        Quantity = 1 },
            new() { Name = "金币袋",  Icon = "$",  Description = "装着神秘药草的口袋",    Quantity = 2 },
            new() { Name = "魔法卷轴", Icon = "?", Description = "上面写满了看不懂的文字", Quantity = 1 },
        };

        return true;
    }

    public static void Logout()
    {
        Player.Username.Value = "";
        Player.Level.Value = 0;
        Player.Gold.Value = 0;
        Player.Inventory.Value = new List<Item>();
    }
}