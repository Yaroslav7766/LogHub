using Microsoft.Data.Sqlite;

namespace LogHub;

[Sink("console")]
public sealed class ConsoleSink(SinkContext context) : ILogSink
{
    public void Write(Record record, string text)
    {
        var previous = Console.ForegroundColor;
        try
        {
            Console.ForegroundColor = record.Severity is "Error" or "Critical" ? ConsoleColor.Red : ConsoleColor.Gray;
            context.Output.WriteLine(text);
        }
        finally { Console.ForegroundColor = previous; }
    }
}

[Sink("file")]
public sealed class FileSink : ILogSink, IDisposable
{
    public FileSink(SinkContext context)
    {
        writer = new StreamWriter(context.FilePath ?? $"logs-{DateTime.Now:yyyyMMdd}.txt", append: true) { AutoFlush = true };
    }
    private readonly StreamWriter writer;
    public void Write(Record record, string text) => writer.WriteLine(text);
    public void Dispose() => writer.Dispose();
}

[Sink("database")]
public sealed class TeachingDatabaseSink : ILogSink, IDisposable
{
    private readonly TextWriter output;
    public TeachingDatabaseSink(SinkContext context)
    {
        output = context.Output;
        output.WriteLine($"[БД] соединение открыто: {context.Connection}");
    }
    public void Write(Record record, string text) =>
        output.WriteLine($"[БД] INSERT INTO logs(date, severity, message) VALUES(@d, @s, @m) -> {record.Date:O}, {record.Severity}, {text}");
    public void Dispose() => output.WriteLine("[БД] соединение закрыто");
}

[Sink("sqlite")]
public sealed class SqliteSink : ILogSink, IDisposable
{
    private readonly SqliteConnection database;

    public SqliteSink(SinkContext context)
    {
        database = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = context.Connection }.ToString());
        try
        {
            database.Open();
            using var command = database.CreateCommand();
            command.CommandText = "CREATE TABLE IF NOT EXISTS logs (date TEXT NOT NULL, severity TEXT NOT NULL, message TEXT NOT NULL)";
            command.ExecuteNonQuery();
        }
        catch { database.Dispose(); throw; }
    }

    public void Write(Record record, string text)
    {
        using var command = database.CreateCommand();
        command.CommandText = "INSERT INTO logs(date,severity,message) VALUES ($date,$level,$text)";
        command.Parameters.AddWithValue("$date", record.Date.ToString("O"));
        command.Parameters.AddWithValue("$level", record.Severity);
        command.Parameters.AddWithValue("$text", text);
        command.ExecuteNonQuery();
    }
    public void Dispose() => database.Dispose();
}

