namespace LogHub;

public class FileSource(IConfigService config)
{
    public virtual TextReader Open() => File.OpenText(config.GetValue("source")!);
}
