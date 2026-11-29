using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LogHub.Tests;

[TestClass]
public class ProcessingTests
{
    private sealed class CaptureSink : ILogSink
    {
        public List<string> Lines { get; } = [];
        public void Write(Record record, string text) => Lines.Add(text);
    }

    [TestMethod]
    public void CsvPreservesQuotedDelimiterAndQuote()
    {
        var record = LogInput.Csv(new StringReader("date;severity;message\n2026-01-01;Info;\"а; \"\"б\"\"\""), ";").Single();
        Assert.IsNotNull(record);
        Assert.AreEqual("а; \"б\"", record.Message);
    }

    [TestMethod]
    public void DifferentDelimiterAndMultilineMessageAreSupported()
    {
        var record = LogInput.Csv(new StringReader("date,severity,message\n2026-01-01,Info,\"one\ntwo\""), ",").Single();
        Assert.IsNotNull(record);
        Assert.AreEqual("one\ntwo", record.Message.Replace("\r\n", "\n"));
    }

    [TestMethod]
    public void MissingFieldAndInvalidDateAreSkipped()
    {
        var records = LogInput.Csv(new StringReader("date;severity;message\nx;Error;fail\n2026-01-01;Info"), ";");
        Assert.AreEqual(new Counts(0, 2), Processor.Run(records, "Info", "plain", new CaptureSink()));
    }

    [TestMethod]
    public void InvalidHeaderStopsBeforeRouting()
    {
        Assert.ThrowsExactly<InvalidDataException>(() => LogInput.Csv(new StringReader("level;message"), ";").ToList());
    }

    [TestMethod]
    public void UnknownSeverityHasOriginalInfoRank()
    {
        Assert.IsTrue(SeverityFilter.Accepts("TRACE", "Info"));
        Assert.IsFalse(SeverityFilter.Accepts("TRACE", "Warning"));
        Assert.IsFalse(SeverityFilter.Accepts("Debug", "unknown"));
    }

    [TestMethod]
    public void RoutesOnlyAcceptedRecordsInInputOrder()
    {
        var sink = new CaptureSink();
        var input = LogInput.Legacy(new StringReader("2026-01-01|Debug|skip\n2026-01-01|Error| a|b \nbad\n2026-01-02|Critical| c "));
        Assert.AreEqual(new Counts(2, 2), Processor.Run(input, "Info", "plain", sink));
        CollectionAssert.AreEqual(new[] { "2026-01-01 00:00:00 [Error] a|b", "2026-01-02 00:00:00 [Critical] c" }, sink.Lines);
    }

    [TestMethod]
    public void UnknownSinkIsRejectedBeforeProcessing()
    {
        Assert.ThrowsExactly<NotSupportedException>(() => new SinkRegistry().Open("absent", new SinkContext(TextWriter.Null, "local")));
    }

    [TestMethod]
    public void JsonAndFallbackKeepLegacyText()
    {
        var record = new Record(new DateTime(2026, 1, 1), "Info", "a\"b");
        Assert.AreEqual("{\"date\":\"2026-01-01T00:00:00.0000000\",\"level\":\"info\",\"message\":\"a\\\"b\"}", LogFormatter.Format(record, "json"));
        Assert.AreEqual(record.Message, LogFormatter.Format(record, "unregistered"));
    }
}
