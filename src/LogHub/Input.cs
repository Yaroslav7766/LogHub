using Microsoft.VisualBasic.FileIO;
using System.Globalization;

namespace LogHub;

public sealed class LogInput(IConfigService config)
{
    public IEnumerable<Record?> Read(TextReader input) => config.GetValue("input") switch
    {
        "csv" => Csv(input, config.GetValue("delimiter")!),
        "legacy" => Legacy(input),
        var value => throw new InvalidDataException($"Неизвестный формат входа: {value}")
    };

    internal static Record? Parse(string[] fields)
    {
        if (fields.Length != 3 || !DateTime.TryParse(fields[0], CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var date))
            return null;
        return new Record(date, fields[1].Trim(), fields[2].Trim());
    }

    public static IEnumerable<Record?> Legacy(TextReader input)
    {
        while (input.ReadLine() is { } line)
            yield return Parse(line.Split('|', 3));
    }

    public static IEnumerable<Record?> Csv(TextReader input, string delimiter) =>
        CsvFields(input, delimiter).Select(fields => fields is null ? null : Parse(fields));

    internal static IEnumerable<string[]?> CsvFields(TextReader input, string delimiter)
    {
        if (delimiter.Length != 1 || "\"\r\n".Contains(delimiter))
            throw new InvalidDataException("Недопустимый разделитель CSV.");
        using var parser = new TextFieldParser(input);
        parser.SetDelimiters(delimiter);
        parser.HasFieldsEnclosedInQuotes = true;
        var header = parser.ReadFields();
        if (header is null || !header.SequenceEqual(new[] { "date", "severity", "message" }, StringComparer.OrdinalIgnoreCase))
            throw new InvalidDataException("Ожидаются столбцы date, severity, message.");
        while (!parser.EndOfData)
        {
            string[]? fields;
            try { fields = parser.ReadFields(); }
            catch (MalformedLineException) { fields = null; }
            yield return fields;
        }
    }
}
