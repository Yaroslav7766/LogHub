using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public class SeverityTests
{
    [TestMethod]
    public void InfoThresholdRejectsDebugAndAcceptsInfo()
    {
        Assert.IsFalse(SeverityFilter.Accepts("Debug", "Info"));
        Assert.IsTrue(SeverityFilter.Accepts("Info", "Info"));
    }
}
