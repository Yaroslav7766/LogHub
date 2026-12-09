namespace LogHub;

public sealed record Record(DateTime Date, string Severity, string Message);

public sealed class SeverityFilter(IConfigService config)
{
    public bool Includes(Record record) => Accepts(record.Severity, config.GetValue("minSeverity")!);

    public static bool Accepts(string level, string minimum) => Rank(level) >= Rank(minimum);

    private static int Rank(string value) => value switch
    {
        "Debug" => 0,
        "Warning" => 2,
        "Error" => 3,
        "Critical" => 4,
        _ => 1
    };
}
