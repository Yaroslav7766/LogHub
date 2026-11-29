namespace LogHub;

public sealed record Record(DateTime Date, string Severity, string Message);

public static class SeverityFilter
{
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
