using LogHub;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

try
{
    var showGraph = args.Length > 0 && args[0] == "--graph";
    if (showGraph) args = args[1..];
    var config = new ConfigService();
    foreach (var pair in Settings.Read(args))
        config.SetValue(pair.Key, pair.Value);
    var services = Composition.Register(config, Console.Out);
    if (showGraph)
    {
        var graph = DependencyGraph.FromServices(services);
        var root = graph.Add(nameof(Processor));
        Console.WriteLine("DFS: " + string.Join(" → ", graph.DepthFirst(root)));
        Console.WriteLine("BFS: " + string.Join(" → ", graph.BreadthFirst(root)));
        foreach (var service in graph.DepthFirst(root))
            Console.WriteLine($"{service}: {string.Join(", ", graph.BreadthFirst(service))}");
        using var manual = graph.Manual(root, false);
        var sequence = new List<Node>();
        while (manual.MoveNext()) sequence.Add(manual.Current);
        Console.WriteLine($"Ручной DFS совпадает: {sequence.SequenceEqual(graph.DepthFirst(root))}");
        var example = new DependencyGraph();
        example.DependOn("A", "B");
        example.DependOn("B", "C");
        example.DependOn("C", "A");
        Console.WriteLine("Цикл отдельного графа: " + string.Join(" → ", example.FindCycle()));
        return 0;
    }
    using var container = services.BuildServiceProvider(
        new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    var result = container.GetRequiredService<Processor>().Run();
    // Учебный приёмник database закрывает соединение до итоговой строки.
    container.Dispose();
    Console.WriteLine(result);
    return 0;
}
catch (Exception error) when (error is IOException or InvalidDataException or NotSupportedException
    or UnauthorizedAccessException or JsonException or ArgumentException)
{
    Console.Error.WriteLine(error.Message);
    return 1;
}
