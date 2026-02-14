using Microsoft.Extensions.Options;

namespace AutoWorkshopService.Tests.Helpers;

public sealed class FakeOptionsMonitor<T> : IOptionsMonitor<T> where T : class, new()
{
    public FakeOptionsMonitor(T currentValue) => CurrentValue = currentValue;
    public T CurrentValue { get; private set; }
    public T Get(string? name) => CurrentValue;
    public IDisposable? OnChange(Action<T, string?> listener) => null;
    public void Set(T newValue) => CurrentValue = newValue;
}
