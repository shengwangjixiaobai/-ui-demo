class InventoryPanel : BasePanel
{
    public override string Title => "背包";

    private int _itemIndex;
    private List<Item> _items = new();

    protected internal override void OnCreate()
    {
        Binder.Bind("backBtn", new ButtonElement { Label = "返  回" });
    }

    protected internal override void OnEnter()
    {
        _items = PlayerService.Player.Inventory.Value ?? new List<Item>();
        _itemIndex = 0;
        _navigableElements = _items.Count > 0
            ? _items.Select((_, i) => $"item_{i}").Append("backBtn").ToList()
            : ["backBtn"];
    }

    protected internal override void OnPause() { }
    protected internal override void OnResume() { }
    protected internal override void OnExit() { }

    public override void Render()
    {
        base.Render();

        int row = 5;
        int col = 12;

        if (_items.Count == 0)
        {
            WriteAt(col, row, "背包是空的...", ConsoleColor.Gray);
            row += 2;
        }
        else
        {
            WriteAt(col, row, "物品列表:", ConsoleColor.White);
            row++;

            for (int i = 0; i < _items.Count; i++)
            {
                var item = _items[i];
                string prefix = i == _itemIndex ? " > " : "   ";
                WriteAt(col, row++, $"{prefix}{item.Icon} {item.Name} x{item.Quantity}",
                    i == _itemIndex ? ConsoleColor.Cyan : ConsoleColor.Gray);
            }

            row++;
            // 显示选中的物品详情
            if (_itemIndex >= 0 && _itemIndex < _items.Count)
            {
                var sel = _items[_itemIndex];
                WriteAt(col, row++, $"━━━ {sel.Name} ━━━", ConsoleColor.Yellow);
                WriteAt(col, row++, $"  描述: {sel.Description}");
                WriteAt(col, row, $"  数量: {sel.Quantity}");
            }
        }

        row += 2;
        RenderNavigableList(row, col);

        WriteAt(0, 20, "  ─────────────────────────────────────────────");
        WriteAt(0, 21, "  ↑↓ 选择物品 | ESC 返回");
    }

    public override bool HandleKey(ConsoleKeyInfo key)
    {
        // 先处理物品列表导航
        if (_items.Count > 0)
        {
            if (key.Key == ConsoleKey.UpArrow)
            {
                _itemIndex = (_itemIndex - 1 + _items.Count) % _items.Count;
                return true;
            }
            if (key.Key == ConsoleKey.DownArrow)
            {
                _itemIndex = (_itemIndex + 1) % _items.Count;
                return true;
            }
        }

        if (key.Key == ConsoleKey.Escape)
        {
            UIMgr.Instance.Pop();
            return true;
        }

        return base.HandleKey(key);
    }

    protected override void ActivateElement(string name)
    {
        if (name == "backBtn") UIMgr.Instance.Pop();
    }
}