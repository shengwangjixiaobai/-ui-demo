
/// <summary>
/// 按钮元素。用 ↓↑ 导航到它，按 Enter 触发 OnClick。
/// </summary>
class ButtonElement
{
    public string Label { get; set; } = "";
    public Action? OnClick { get; set; }
}

/// <summary>
/// 输入框元素。选中时可直接打字输入。
/// </summary>
class InputElement
{
    public string Label { get; set; } = "";
    public string Value { get; set; } = "";
    public string Placeholder { get; set; } = "";
}

/// <summary>
/// 信息标签——纯展示，不可交互。
/// </summary>
class LabelElement
{
    public string Text { get; set; } = "";
}

class Binder
{
    private readonly Dictionary<string, object> _map = new();

    public void Bind(string name, object element) => _map[name] = element;

    public T? Get<T>(string name) where T : class
        => _map.TryGetValue(name, out var v) ? v as T : null;

    public IEnumerable<KeyValuePair<string, object>> AllElements => _map;
}
