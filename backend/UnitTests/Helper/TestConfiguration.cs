using Microsoft.Extensions.Configuration;

namespace UnitTests.Helper;

internal static class TestConfiguration
{
    internal static IConfiguration Create(params (string Key, string? Value)[] settings)
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(settings.ToDictionary(pair => pair.Key, pair => pair.Value))
            .Build();
    }
}
