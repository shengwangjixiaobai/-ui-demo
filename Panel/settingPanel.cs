class SettingsPanel : BasePanel
{
    public override string Title => "设  置";

    private int _volume = 70;
    private bool _soundOn = true;
    private int _focusIndex; // 0=音量, 1=音效, 2=返回

    protected internal override void OnCreate()
    {
        Binder.Bind("backBtn", new ButtonElement { Label = "返  回" });
        _navigableElements = ["volume", "sound", "backBtn"];
    }

    protected internal override void OnEnter() { _focusIndex = 0; }
    protected internal override void OnPause() { }
    protected internal override void OnResume() { }
    protected internal override void OnExit() { }

    public override void Render()
    {
        base.Render();

        int row = 5;
        int col = 12;

        // 音量 Slider
        string volPrefix = _focusIndex == 0 ? " > " : "   ";
        int barLen = 20;
        int filled = _volume * barLen / 100;
        string bar = new string('=', filled) + new string('-', barLen - filled);
        WriteAt(col, row++, $"{volPrefix}音量: [{bar}] {_volume}%",
            _focusIndex == 0 ? ConsoleColor.Yellow : ConsoleColor.Gray);

        // 音效开关
        string sfxPrefix = _focusIndex == 1 ? " > " : "   ";
        string toggle = _soundOn ? "[✓] 音效开" : "[ ] 音效关";
        WriteAt(col, row++, $"{sfxPrefix}{toggle}",
            _focusIndex == 1 ? ConsoleColor.Yellow : ConsoleColor.Gray);

        row++;
        RenderNavigableList(row, col);

        WriteAt(0, 20, "  ─────────────────────────────────────────────");
        WriteAt(0, 21, "  ↑↓ 切换 | ←→ 调整 | Enter 切换开关 | ESC 返回");
    }

    public override bool HandleKey(ConsoleKeyInfo key)
    {
        if (key.Key == ConsoleKey.Escape)
        {
            UIMgr.Instance.Pop();
            return true;
        }

        // 导航
        if (key.Key == ConsoleKey.UpArrow)
        {
            _focusIndex = (_focusIndex - 1 + 3) % 3;
            return true;
        }
        if (key.Key == ConsoleKey.DownArrow)
        {
            _focusIndex = (_focusIndex + 1) % 3;
            return true;
        }

        // 调整值
        if (_focusIndex == 0) // 音量
        {
            if (key.Key == ConsoleKey.LeftArrow) { _volume = Math.Max(0, _volume - 5); return true; }
            if (key.Key == ConsoleKey.RightArrow) { _volume = Math.Min(100, _volume + 5); return true; }
        }
        if (_focusIndex == 1) // 音效开关
        {
            if (key.Key == ConsoleKey.Enter || key.Key == ConsoleKey.Spacebar)
            { _soundOn = !_soundOn; return true; }
        }
        if (_focusIndex == 2) // 返回按钮
        {
            if (key.Key == ConsoleKey.Enter) { UIMgr.Instance.Pop(); return true; }
        }

        return false;
    }
}