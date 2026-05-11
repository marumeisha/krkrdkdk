using System.Configuration;

namespace SecureEmailApp.Utils;

public static class AppSettingsStore
{
    private static readonly object SyncRoot = new();
    private static string? _activeConfigPath;

    public static string ConfigFilesDirectory
    {
        get
        {
            var baseDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(baseDir, "SecureEmailApp", "Configs");
        }
    }

    public static string DefaultUserConfigPath
    {
        get
        {
            var baseDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(baseDir, "SecureEmailApp", "SecureEmailApp.user.config");
        }
    }

    public static string UserConfigPath => ActiveConfigPath;

    public static string ActiveConfigPath
    {
        get
        {
            lock (SyncRoot)
            {
                EnsureActiveConfigPathInitialized();
                return _activeConfigPath!;
            }
        }
    }

    public static void EnsureConfigDirectoryExists()
    {
        Directory.CreateDirectory(ConfigFilesDirectory);
    }

    public static void SetActiveConfigPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new InvalidOperationException("配置文件路径不能为空。");
        }

        lock (SyncRoot)
        {
            var fullPath = Path.GetFullPath(Environment.ExpandEnvironmentVariables(path.Trim()));
            EnsureConfigExists(fullPath);
            _activeConfigPath = fullPath;
        }
    }

    public static void ResetToDefaultConfigPath()
    {
        lock (SyncRoot)
        {
            _activeConfigPath = null;
            EnsureActiveConfigPathInitialized();
        }
    }

    public static void ExportActiveConfigTo(string targetPath, bool overwrite)
    {
        if (string.IsNullOrWhiteSpace(targetPath))
        {
            throw new InvalidOperationException("导出路径不能为空。");
        }

        lock (SyncRoot)
        {
            EnsureActiveConfigPathInitialized();
            var source = _activeConfigPath!;
            EnsureConfigExists(source);

            var target = Path.GetFullPath(Environment.ExpandEnvironmentVariables(targetPath.Trim()));
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Copy(source, target, overwrite);
        }
    }

    public static Configuration OpenWritableConfiguration()
    {
        lock (SyncRoot)
        {
            EnsureActiveConfigPathInitialized();
            var map = new ExeConfigurationFileMap
            {
                ExeConfigFilename = _activeConfigPath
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

    private static void EnsureActiveConfigPathInitialized()
    {
        EnsureConfigDirectoryExists();

        if (!string.IsNullOrWhiteSpace(_activeConfigPath))
        {
            return;
        }

        _activeConfigPath = DefaultUserConfigPath;
        EnsureConfigExists(_activeConfigPath);
    }

    private static void EnsureConfigExists(string path)
    {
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
