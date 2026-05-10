class UIMgr
{
    public static UIMgr Instance { get; } = new();

    private readonly Stack<BasePanel> _stack = new();
    private bool _running = true;

    public bool IsRunning => _running;
    public int PanelCount => _stack.Count;

    //推入新面板
    public void Push<T>() where T : BasePanel, new()
    {
        //暂停当前 Top 面板
        if (_stack.Count > 0)
            _stack.Peek().OnPause();

        //创建并进入新面板
        var panel = new T();
        panel.OnCreate();    // Awake / BindUI
        panel.OnEnter();     // PlayEnter
        _stack.Push(panel);
    }

    //弹出当前面板
    public void Pop()
    {
        if (_stack.Count == 0) return;

        var panel = _stack.Pop();
        panel.OnExit();      // PlayExit

        // 恢复下一个面板
        if (_stack.Count > 0)
            _stack.Peek().OnResume();
    }

    //退出程序
    public void Quit() => _running = false;

    //渲染当前 Top 面板
    public void Render()
    {
        if (_stack.Count > 0)
        {
            try { Console.Clear(); } catch { }
            _stack.Peek().Render();
        }
    }

    //发送按键到当前 Top 面板
    public bool HandleKey(ConsoleKeyInfo key)
    {
        if (_stack.Count > 0)
            return _stack.Peek().HandleKey(key);
        return false;
    }
}