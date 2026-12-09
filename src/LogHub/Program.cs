using LogHub;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

try
{
    var config = new ConfigService();
    foreach (var pair in Settings.Read(args))
        config.SetValue(pair.Key, pair.Value);
    using var container = Composition.Register(config, Console.Out).BuildServiceProvider(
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
