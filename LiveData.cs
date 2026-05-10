class LiveData<T>
{
    private T _value = default!;

    public T Value
    {
        get => _value;
        set
        {
            _value = value;
            OnValueChanged?.Invoke(value);
        }
    }

    public event Action<T>? OnValueChanged;

    public void Observe(Action<T> callback)
    {
        callback(_value);
        OnValueChanged += callback;
    }
}