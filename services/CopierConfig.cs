using System.IO;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using copier.Helper;

public class CopierConfig
{
    public string Password { get; set; } = "";
    public int Limit { get; set; } = 1024;
}

public static class CopierConfigService
{
    public static CopierConfig Load(string path)
    {
        AppFileLogger.AddText($"Loading config from: {path}");

        if (!File.Exists(path))
        {
            var defaultConfig = new CopierConfig();
            Save(path, defaultConfig);
            return defaultConfig;
        }

        var yaml = File.ReadAllText(path);

        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();

        var config = deserializer.Deserialize<CopierConfig>(yaml)
                     ?? new CopierConfig();

        AppFileLogger.AddText($"Loaded Limit: {config.Limit}");

        return config;
    }

    public static void Save(string path, CopierConfig config)
    {
        var serializer = new SerializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();

        var yaml = serializer.Serialize(config);

        File.WriteAllText(path, yaml);

        AppFileLogger.AddText($"Config saved to: {path}");
        AppFileLogger.AddText($"Saved Limit: {config.Limit}");
    }
}
