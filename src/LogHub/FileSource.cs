namespace LogHub;

public sealed class FileSource(IConfigService config)
{
    public TextReader Open() => File.OpenText(config.GetValue("source")!);
}
