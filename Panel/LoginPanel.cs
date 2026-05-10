class LoginPanel : BasePanel
{
    public override string Title => "登录";

    private string _status = "";
    private int _editIndex = -1; // -1 = 不在编辑, 0 = 用户名, 1 = 密码
    private string _userInput = "";
    private string _pwdInput = "";

    protected internal override void OnCreate()
    {
        // ⭐ 注册组件（对应 ZZZDemo 的 BindUI）
        Binder.Bind("loginBtn", new ButtonElement { Label = "登  录" });
        Binder.Bind("exitBtn", new ButtonElement { Label = "退  出" });

        _navigableElements = ["usernameInput", "passwordInput", "loginBtn", "exitBtn"];
        _selectedIndex = 0;
    }

    protected internal override void OnEnter()
    {
        _status = "请输入用户名和密码";
        _editIndex = -1;
    }

    protected internal override void OnPause() { }
    protected internal override void OnResume() { }

    protected internal override void OnExit()
    {
        _status = "";
    }

    public override void Render()
    {
        base.Render();

        int row = 5;
        int col = 12;

        // 用户名输入框
        string uDisplay = string.IsNullOrEmpty(_userInput) ? "<输入用户名>" : _userInput;
        string uCursor = _editIndex == 0 ? " >> " : "    ";
        WriteAt(col, row++, $"{uCursor}用户名: {uDisplay}", _editIndex == 0 ? ConsoleColor.Yellow : ConsoleColor.Gray);

        // 密码输入框
        string pDisplay = string.IsNullOrEmpty(_pwdInput) ? "<输入密码>" : new string('*', _pwdInput.Length);
        string pCursor = _editIndex == 1 ? " >> " : "    ";
        WriteAt(col, row++, $"{pCursor}密  码: {pDisplay}", _editIndex == 1 ? ConsoleColor.Yellow : ConsoleColor.Gray);

        row++;
        // 按钮列表
        RenderNavigableList(row, col);

        row += _navigableElements.Count + 1;
        WriteAt(col, row, $"状态: {_status}",
            _status.Contains("成功") ? ConsoleColor.Green :
            _status.Contains("失败") ? ConsoleColor.Red : ConsoleColor.Gray);

        // 底部提示
        WriteAt(0, 20, "  ─────────────────────────────────────────────");
        WriteAt(0, 21, "  ↑↓ 切换焦点 | Enter 激活/编辑 | ESC 退出");
    }

    public override bool HandleKey(ConsoleKeyInfo key)
    {
        // 如果正在编辑输入框
        if (_editIndex >= 0)
        {
            if (key.Key == ConsoleKey.Enter)
            {
                _editIndex = -1; // 结束编辑
                _status = "输入完成";
                return true;
            }
            if (key.Key == ConsoleKey.Escape)
            {
                _editIndex = -1; // 取消编辑
                return true;
            }
            if (key.Key == ConsoleKey.Backspace)
            {
                if (_editIndex == 0 && _userInput.Length > 0)
                    _userInput = _userInput[..^1];
                if (_editIndex == 1 && _pwdInput.Length > 0)
                    _pwdInput = _pwdInput[..^1];
                return true;
            }
            if (key.KeyChar >= 32 && key.KeyChar < 127)
            {
                if (_editIndex == 0) _userInput += key.KeyChar;
                if (_editIndex == 1) _pwdInput += key.KeyChar;
                return true;
            }
            return true;
        }

        // 否则用基类的导航逻辑
        var handled = base.HandleKey(key);

        if (handled && key.Key == ConsoleKey.Enter)
        {
            // Enter 时，如果当前选中的是输入框，进入编辑模式
            if (_selectedIndex < _navigableElements.Count)
            {
                var name = _navigableElements[_selectedIndex];
                if (name == "usernameInput") { _editIndex = 0; _status = "输入用户名..."; }
                if (name == "passwordInput") { _editIndex = 1; _status = "输入密码..."; }
            }
            return true;
        }

        return handled;
    }

    protected override void ActivateElement(string name)
    {
        if (name == "loginBtn")
        {
            if (string.IsNullOrEmpty(_userInput))
            {
                _status = "请输入用户名";
                return;
            }
            _status = "登录中...";
            bool ok = PlayerService.Login(_userInput, _pwdInput);
            if (ok)
            {
                _status = "登录成功！";
                // ⭐ PushPanel —— 对应 ZZZDemo 的 UIMgr.Instance.PushPanel<T>()
                UIMgr.Instance.Push<MainPanel>();
            }
            else
            {
                _status = "登录失败（用户名或密码无效）";
            }
        }
        else if (name == "exitBtn")
        {
            UIMgr.Instance.Quit();
        }
    }
}
