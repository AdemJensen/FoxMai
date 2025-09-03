using System.Collections.Generic;
using System.IO;
using System.Reflection;
using MelonLoader;
using FoxMai.Config;
using FoxMai.Config.Interfaces;
using FoxMai.Config.Migration;

namespace FoxMai.Core;

public static class ConfigLoader
{
    private static string ConfigFile => "FoxMai.toml";
    private static string ConfigExampleFile(string lang) => $"FoxMai.{lang}.toml";
    private static string OldConfigFile(string version) => $"FoxMai.toml.old-v{version}.";

    private static Config.Config config;

    public static Config.Config Config => config;

    public static bool LoadConfig(Assembly modsAssembly)
    {
        Utility.LogFunction = MelonLogger.Msg;

        config = new(
            new Config.Reflection.ReflectionManager(
                new Config.Reflection.SystemReflectionProvider(modsAssembly)));

        if (!File.Exists(ConfigFile))
        {
            var examples = GenerateExamples();
            foreach (var (lang, example) in examples)
            {
                var filename = ConfigExampleFile(lang);
                File.WriteAllText(filename, example);
            }
            MelonLogger.Error("======================================!!!");
            MelonLogger.Error("FoxMai.toml not found! Please create it.");
            MelonLogger.Error("找不到配置文件 FoxMai.toml！请创建。");
            MelonLogger.Error("Example copied to FoxMai.en.toml");
            MelonLogger.Error("示例已复制到 FoxMai.zh.toml");
            MelonLogger.Error("=========================================");
            return false;
        }

        var configText = File.ReadAllText(ConfigFile);
        var configView = new ConfigView(configText);
        var configVersion = ConfigMigrationManager.Instance.GetVersion(configView);
        if (configVersion != ConfigMigrationManager.Instance.LatestVersion)
        {
            File.WriteAllText(OldConfigFile(configVersion), configText);
            configView = (ConfigView)ConfigMigrationManager.Instance.Migrate(configView);
        }

        // Read FoxMai.toml to load settings
        ConfigParser.Instance.Parse(config, configView);

        return true;
    }

    public static void SaveConfig(string lang)
    {
        File.WriteAllText(ConfigFile, SerailizeCurrentConfig(lang));
    }

    private static string SerailizeCurrentConfig(string lang) =>
        new ConfigSerializer(new IConfigSerializer.Options()
        {
            Lang = lang,
            IncludeBanner = true,
            OverrideLocaleValue = true
        }).Serialize(config);

    private static IDictionary<string, string> GenerateExamples()
    {
        var examples = new Dictionary<string, string>();
        foreach (var lang in (string[]) ["en", "zh"])
        {
            examples[lang] = SerailizeCurrentConfig(lang);
        }
        return examples;
    }
}
