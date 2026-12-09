using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class ConfigurationTests
{
    [TestMethod]
    public void ClassicPublishesOneInstanceAcrossThreads()
    {
        var instances = Enumerable.Range(0, 32).AsParallel().Select(_ => ClassicConfigService.Instance()).ToArray();
        Assert.IsTrue(instances.All(value => ReferenceEquals(instances[0], value)));
    }

    [TestMethod]
    public void LazySharesValuesAcrossReferences()
    {
        var first = LazyConfigService.Instance();
        var second = LazyConfigService.Instance();
        Assert.AreSame(first, second);
        var key = Guid.NewGuid().ToString();
        first.SetValue(key, "console");
        second.SetValue(key, "sqlite");
        Assert.AreEqual("sqlite", first.GetValue(key));
    }

    [TestMethod]
    public void OrdinaryInstancesKeepSeparateValues()
    {
        var left = new ConfigService();
        var right = new ConfigService();
        left.SetValue("profile", "file");
        Assert.IsNull(right.GetValue("profile"));
        left.SetValue("profile", "console");
        Assert.AreEqual("console", left.GetValue("profile"));
    }
}
