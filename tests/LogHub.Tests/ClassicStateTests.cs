using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass, DoNotParallelize]
public sealed class ClassicStateTests
{
    private const string Key = "experiment.profile";

    [TestMethod]
    public void A_WriteProfile()
    {
        ClassicConfigService.Instance().SetValue(Key, "file");
        Assert.AreEqual("file", ClassicConfigService.Instance().GetValue(Key));
    }

    [TestMethod]
    [Ignore("После A_WriteProfile общий экземпляр хранит file; отдельно ключ отсутствует.")]
    public void B_ExpectEmptyProfile()
    {
        Assert.IsNull(ClassicConfigService.Instance().GetValue(Key));
    }
}
