using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public sealed class ImporterTests
{
    [TestMethod]
    public void CsvPreservesQuotedDelimiter() =>
        Assert.AreEqual("a;b", LogInput.Csv(new StringReader("date;severity;message\n2026-01-01;Info;\"a;b\""), ";").Single()?.Message);

    [TestMethod]
    public void CsvSupportsComma()
    {
        var row = LogInput.Csv(new StringReader("date,severity,message\n2026-01-01,Info,ok"), ",").Single();
        Assert.AreEqual("ok", row?.Message);
    }

    [TestMethod]
    public void CsvPreservesInvalidRowsAsSkips() =>
        Assert.IsNull(LogInput.Csv(new StringReader("date;severity;message\ninvalid;Info;ok"), ";").Single());

    [TestMethod]
    public void MemoryPreservesRecordsAndSkips()
    {
        var row = new Record(DateTime.UnixEpoch, "Other", "test");
        CollectionAssert.AreEqual(new Record?[] {row, null}, new InMemoryLogImporter([row, null]).Import().ToArray());
    }

    [TestMethod]
    public void TemplateRunsStepsInOrder()
    {
        var importer = new TracingImporter(false);
        Assert.IsNotNull(importer.Import().Single());
        CollectionAssert.AreEqual(new[] {"open", "read", "parse", "validate", "dispose"}, importer.Steps);
    }

    [TestMethod]
    public void TemplateClosesSourceOnParseFailure()
    {
        var importer = new TracingImporter(true);
        Assert.ThrowsExactly<InvalidDataException>(() => importer.Import().ToArray());
        Assert.AreEqual("dispose", importer.Steps.Last());
    }

    private sealed class MemorySource(string text) : FileSource(new ConfigService())
    {
        public override TextReader Open() => new StringReader(text);
    }

    [TestMethod]
    public void JsonImportsValidObject()
    {
        var importer = new JsonLogImporter(new MemorySource(
            """[{"date":"2026-01-01","severity":"Info","message":"ok"}]"""));
        Assert.AreEqual("ok", importer.Import().Single()?.Message);
    }

    [TestMethod]
    public void JsonRejectsUnknownSeverity()
    {
        var importer = new JsonLogImporter(new MemorySource(
            """[{"date":"2026-01-01","severity":"Other","message":"ok"}]"""));
        Assert.IsNull(importer.Import().Single());
    }

    [TestMethod]
    public void JsonTreatsNonObjectsAsInvalidRecords()
    {
        Assert.IsNull(new JsonLogImporter(new MemorySource("[42]")).Import().Single());
    }

    private sealed class TracingImporter(bool fail) : LogImporterBase<Probe, string>
    {
        public List<string> Steps { get; } = [];

        protected override Probe Open()
        {
            Steps.Add("open");
            return new Probe(Steps);
        }

        protected override IEnumerable<string> Read(Probe source)
        {
            Steps.Add("read");
            yield return "record";
        }

        protected override Record? Parse(string raw)
        {
            Steps.Add("parse");
            if (fail) throw new InvalidDataException();
            return new Record(DateTime.UnixEpoch, "Info", raw);
        }

        protected override bool Validate(Record? record)
        {
            Steps.Add("validate");
            return base.Validate(record);
        }
    }

    private sealed class Probe(List<string> steps) : IDisposable
    {
        public void Dispose() => steps.Add("dispose");
    }
}
