using LogHub;

if (args.Length is < 1 or > 2)
{
    Console.Error.WriteLine("LogHub <входной файл> [конфигурация]");
    return 2;
}
try
{
    string config = args.Length == 2 ? args[1] : "loghub.config";
    var options = new Dictionary<string, string>();
    if (args.Length == 2 || File.Exists(config))
    {
        foreach (var line in File.ReadLines(config))
        {
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#')) continue;
            var parts = line.Split('=', 2);
            if (parts.Length == 2) options[parts[0].Trim()] = parts[1].Trim();
        }
    }
    string sinkName = options.GetValueOrDefault("sink", "console");
    var context = new SinkContext(Console.Out, options.GetValueOrDefault("connection", sinkName == "sqlite" ? "loghub.sqlite" : "local"));
    Counts result;
    var sink = new SinkRegistry().Open(sinkName, context);
    using (sink as IDisposable)
    using (var reader = File.OpenText(args[0]))
    {
        var input = options.GetValueOrDefault("input", "legacy") switch
        {
            "csv" => LogInput.Csv(reader, options.GetValueOrDefault("delimiter", ",")),
            "legacy" => LogInput.Legacy(reader),
            var unknown => throw new InvalidDataException($"Неизвестный формат входа: {unknown}")
        };
        result = Processor.Run(input, options.GetValueOrDefault("minSeverity", "Info"), options.GetValueOrDefault("format", "plain"), sink);
    }
    Console.WriteLine(result);
    return 0;
}
catch (Exception error) when (error is IOException or InvalidDataException or NotSupportedException or UnauthorizedAccessException)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}
