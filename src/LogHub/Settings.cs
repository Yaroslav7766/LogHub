using System.Text.Json;

namespace LogHub;

internal static class Settings
{
    internal static Dictionary<string, string> Read(string[] args)
    {
        if (args.Length == 0 || args is ["--settings", _])
        {
            var path = Path.GetFullPath(args.Length == 0 ? "appsettings.json" : args[1]);
            var values = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path))
                ?? throw new InvalidDataException("Пустая конфигурация.");
            foreach (var key in new[] { "source", "sink", "input", "minSeverity", "format" })
                Require(values, key);
            if (values["input"] != "csv" && values["input"] != "legacy")
                throw new InvalidDataException("Неизвестный формат входа.");
            if (values["input"] == "csv")
            {
                var separator = Require(values, "delimiter");
                if (separator.Length != 1 || "\"\r\n".Contains(separator))
                    throw new InvalidDataException("Недопустимый разделитель CSV.");
            }
            if (values["minSeverity"] is not ("Debug" or "Info" or "Warning" or "Error" or "Critical"))
                throw new InvalidDataException("Недопустимый порог важности.");
            if (values["format"] is not ("plain" or "csv" or "json"))
                throw new InvalidDataException("Неизвестный формат вывода.");
            var directory = Path.GetDirectoryName(path)!;
            values["source"] = Path.GetFullPath(values["source"], directory);
            string? outputKey = values["sink"] switch { "file" => "filePath", "sqlite" => "connection", _ => null };
            if (outputKey is not null)
            {
                values[outputKey] = Path.GetFullPath(Require(values, outputKey), directory);
                if (string.Equals(values[outputKey], values["source"], StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Выходной путь совпадает с источником.");
            }
            return values;
        }
        if (args.Length > 2 || args[0].StartsWith("--", StringComparison.Ordinal))
            throw new InvalidDataException("LogHub [--settings файл.json] или LogHub вход [файл.config]");
        var legacy = new Dictionary<string, string> { ["input"] = "legacy", ["sink"] = "console",
            ["minSeverity"] = "Info", ["format"] = "plain", ["delimiter"] = "," };
        var configPath = args.Length == 2 ? args[1] : "loghub.config";
        if (args.Length == 2 || File.Exists(configPath))
            foreach (var line in File.ReadLines(configPath))
            {
                if (line.StartsWith('#')) continue;
                var parts = line.Split('=', 2);
                if (parts.Length == 2) legacy[parts[0].Trim()] = parts[1].Trim();
            }
        legacy["source"] = args[0];
        return legacy;
    }

    private static string Require(Dictionary<string, string> values, string key) =>
        values.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value)
            ? value : throw new InvalidDataException($"Не задан параметр {key}.");
}
