using FoxMai.Config.Interfaces;

namespace FoxMai.Config.Migration;

public interface IConfigMigration
{
    public string FromVersion { get; }
    public string ToVersion { get; }
    public ConfigView Migrate(ConfigView config);
}
