using System;
using System.IO;
using System.Text.Json;

namespace RengaKMPlugin
{
    public static class ConfigManager
    {
        private static readonly string FolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "RengaKMPlugin");
        private static readonly string FilePath = Path.Combine(FolderPath, "settings.json");

        public static WeldingConfig Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    string json = File.ReadAllText(FilePath);
                    var cfg = JsonSerializer.Deserialize<WeldingConfig>(json);
                    if (cfg != null) return cfg;
                }
            }
            catch { /* Игнорируем ошибки чтения, возвращаем настройки по умолчанию */ }

            return new WeldingConfig();
        }

        public static void Save(WeldingConfig config)
        {
            try
            {
                Directory.CreateDirectory(FolderPath);
                string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
            }
            catch { /* Игнорируем ошибки записи */ }
        }
    }
}