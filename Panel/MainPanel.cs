using System.Text;

class MainPanel : BasePanel
{
    public override string Title => "主菜单";

    protected internal override void OnCreate()
    {
        Binder.Bind("inventoryBtn", new ButtonElement { Label = "背  包" });
        Binder.Bind("settingsBtn", new ButtonElement { Label = "设  置" });
        Binder.Bind("logoutBtn", new ButtonElement { Label = "注  销" });

        _navigableElements = ["inventoryBtn", "settingsBtn", "logoutBtn"];
    }

    protected internal override void OnEnter()
    {
        // 订阅 LiveData 变化
        // 当 Player.Level 变化时，下一次渲染会自动显示新值
        PlayerService.Player.Level.Observe(_ => { /* 可做响应式更新 */ });
        _selectedIndex = 0;
    }

    protected internal override void OnPause() { }
    protected internal override void OnResume() { }

    protected internal override void OnExit()
    {
        // 不做登出——只是被盖住，回来还能看到
    }

    public override void Render()
    {
        base.Render();

        var player = PlayerService.Player;
        int row = 5;
        int col = 12;

        WriteAt(col, row++, $"欢迎回来，{player.Username.Value}！", ConsoleColor.Yellow);
        WriteAt(col, row++, $"等级: {player.Level.Value}    金币: {player.Gold.Value}");
        WriteAt(col, row++, $"背包物品: {player.Inventory.Value?.Count ?? 0} 种");
        row++;

        RenderNavigableList(row, col);

        WriteAt(0, 20, "  ─────────────────────────────────────────────");
        WriteAt(0, 21, "  ↑↓ 切换 | Enter 选择 | ESC 返回登录");
    }

    public override bool HandleKey(ConsoleKeyInfo key)
    {
        if (key.Key == ConsoleKey.Escape)
        {
            // 退出到登录（对应 ZZZDemo 的做法：Pop 当前面板）
            UIMgr.Instance.Pop();
            return true;
        }
        return base.HandleKey(key);
    }

    protected override void ActivateElement(string name)
    {
        switch (name)
        {
            case "inventoryBtn": UIMgr.Instance.Push<InventoryPanel>(); break;
            case "settingsBtn": UIMgr.Instance.Push<SettingsPanel>(); break;
            case "logoutBtn":
                PlayerService.Logout();
                // Pop 所有面板（回到登录）
                while (UIMgr.Instance.PanelCount > 0)
                    UIMgr.Instance.Pop();
                UIMgr.Instance.Push<LoginPanel>();
                break;
        }
    }
}