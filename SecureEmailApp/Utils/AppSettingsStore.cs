using System.Configuration;

namespace SecureEmailApp.Utils;

public static class AppSettingsStore
{
    private static readonly object SyncRoot = new();

    public static string UserConfigPath
    {
        get
        {
            var baseDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(baseDir, "SecureEmailApp", "SecureEmailApp.user.config");
        }
    }

    public static Configuration OpenWritableConfiguration()
    {
        lock (SyncRoot)
        {
            EnsureUserConfigExists();
            var map = new ExeConfigurationFileMap
            {
                ExeConfigFilename = UserConfigPath
            };

            return ConfigurationManager.OpenMappedExeConfiguration(map, ConfigurationUserLevel.None);
        }
    }

    public static string? Get(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return null;
        }

        lock (SyncRoot)
        {
            var config = OpenWritableConfiguration();
            return config.AppSettings.Settings[key]?.Value;
        }
    }

    private static void EnsureUserConfigExists()
    {
        var path = UserConfigPath;
        if (File.Exists(path))
        {
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        var sourceConfigPath = AppContext.GetData("APP_CONFIG_FILE") as string;
        if (string.IsNullOrWhiteSpace(sourceConfigPath))
        {
            var processPath = Environment.ProcessPath;
            if (!string.IsNullOrWhiteSpace(processPath))
            {
                sourceConfigPath = processPath + ".config";
            }
        }

        if (!string.IsNullOrWhiteSpace(sourceConfigPath) && File.Exists(sourceConfigPath))
        {
            File.Copy(sourceConfigPath, path, overwrite: false);
            return;
        }

        File.WriteAllText(path,
            "<?xml version=\"1.0\" encoding=\"utf-8\" ?>\r\n" +
            "<configuration>\r\n" +
            "  <appSettings>\r\n" +
            "  </appSettings>\r\n" +
            "</configuration>");
    }
}
