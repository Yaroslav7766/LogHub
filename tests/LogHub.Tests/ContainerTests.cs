using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class ContainerTests
{
    private static ServiceProvider Create() => new ServiceCollection()
        .AddSingleton<IConfigService, ConfigService>().BuildServiceProvider();

    [TestMethod]
    public void OneContainerSharesUpdates()
    {
        using var provider = Create();
        var first = provider.GetRequiredService<IConfigService>();
        var second = provider.GetRequiredService<IConfigService>();
        Assert.AreSame(first, second);
        first.SetValue("profile", "sqlite");
        Assert.AreEqual("sqlite", second.GetValue("profile"));
    }

    [TestMethod]
    public void TwoContainersIsolateUpdates()
    {
        using var left = Create();
        using var right = Create();
        left.GetRequiredService<IConfigService>().SetValue("profile", "file");
        Assert.IsNull(right.GetRequiredService<IConfigService>().GetValue("profile"));
    }

    private sealed class StubConfig : IConfigService
    {
        public string? GetValue(string key) => key switch { "sink" => "console", "minSeverity" => "Error", _ => null };
        public void SetValue(string key, string value) => throw new NotSupportedException();
    }

    [TestMethod]
    public void FilterUsesSubstitutedConfiguration()
    {
        using var provider = Composition.Register(new StubConfig(), TextWriter.Null).BuildServiceProvider();
        var filter = provider.GetRequiredService<SeverityFilter>();
        Assert.IsFalse(filter.Includes(new Record(DateTime.UnixEpoch, "Info", "отладка")));
        Assert.IsTrue(filter.Includes(new Record(DateTime.UnixEpoch, "Error", "сбой")));
    }
}
