
abstract class BasePanel
{
    //面板标题（显示在顶部）
    public abstract string Title { get; }

    //组件引用系统——每个面板独有一个 Binder
    public Binder Binder { get; } = new();

    /// <summary>可交互元素的导航列表（按钮、输入框）</summary>
    protected List<string> _navigableElements = new();
    protected int _selectedIndex;

    // ─── 生命周期（子类重写） ───

    protected internal abstract void OnCreate();
    protected internal abstract void OnEnter();
    protected internal abstract void OnPause();
    protected internal abstract void OnResume();
    protected internal abstract void OnExit();

    // ─── 框架内部方法 ───

    /// <summary>每帧渲染面板内容到控制台</summary>
    public virtual void Render()
    {
        // 画标题
        Console.WriteLine($"  ╔════════════════════════════════════╗");
        Console.WriteLine($"  ║  {Title,-34} ║");
        Console.WriteLine($"  ╚════════════════════════════════════╝");
    }

    /// <summary>处理按键</summary>
    public virtual bool HandleKey(ConsoleKeyInfo key)
    {
        switch (key.Key)
        {
            case ConsoleKey.UpArrow:
                _selectedIndex = (_selectedIndex - 1 + _navigableElements.Count) % _navigableElements.Count;
                return true;

            case ConsoleKey.DownArrow:
                _selectedIndex = (_selectedIndex + 1) % _navigableElements.Count;
                return true;

            case ConsoleKey.Enter:
                if (_navigableElements.Count > 0)
                {
                    var name = _navigableElements[_selectedIndex];
                    ActivateElement(name);
                }
                return true;

            case ConsoleKey.Tab:
                // Tab 切换焦点到下一个元素
                _selectedIndex = (_selectedIndex + 1) % Math.Max(1, _navigableElements.Count);
                return true;
        }
        return false;
    }

    /// <summary>激活某个元素（按钮点击 / 输入框聚焦）</summary>
    protected virtual void ActivateElement(string name)
    {
        var btn = Binder.Get<ButtonElement>(name);
        btn?.OnClick?.Invoke();
    }

    /// <summary>包装 Console.Write，方便子类渲染</summary>
    protected void WriteAt(int left, int top, string text, ConsoleColor? color = null)
    {
        try
        {
            Console.SetCursorPosition(left, top);
            if (color != null) Console.ForegroundColor = color.Value;
            Console.Write(text);
            if (color != null) Console.ResetColor();
        }
        catch { }
    }

    protected void WriteLine(string text = "") => Console.WriteLine(text);

    /// <summary>渲染可交互元素列表（带焦点指示器）</summary>
    protected void RenderNavigableList(int startRow, int col)
    {
        for (int i = 0; i < _navigableElements.Count; i++)
        {
            var name = _navigableElements[i];
            var btn = Binder.Get<ButtonElement>(name);
            var input = Binder.Get<InputElement>(name);

            string display;
            if (btn != null)
            {
                display = $"[ {btn.Label} ]";
            }
            else if (input != null)
            {
                var val = string.IsNullOrEmpty(input.Value) ? input.Placeholder : input.Value;
                display = $"{input.Label}: {val}";
            }
            else
            {
                display = name;
            }

            string prefix = i == _selectedIndex ? " > " : "   ";
            var cursorColor = i == _selectedIndex ? ConsoleColor.Cyan : ConsoleColor.Gray;
            WriteAt(col, startRow + i, $"{prefix}{display}", cursorColor);
        }
    }
}







