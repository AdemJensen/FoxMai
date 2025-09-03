using FoxMai.Config.Interfaces;
using Tomlet.Models;

namespace FoxMai.Config.Migration;

public class ConfigMigration_Default : IConfigMigration
{
    public string FromVersion => "1.0";
    public string ToVersion => "1.0";

    public ConfigView Migrate(ConfigView src)
    {
        return src;
    }
}