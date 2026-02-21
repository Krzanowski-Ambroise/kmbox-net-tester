using System;
using System.IO;
using System.Text.Json;

namespace KMBoxTester
{
    public class Config
    {
        public string Ip { get; set; } = "192.168.2.188";
        public int Port { get; set; } = 1234;
        public string Uuid { get; set; } = "";
    }

    public static class ConfigManager
    {
        private const string ConfigFile = "config.json";

        public static Config Load()
        {
            if (!File.Exists(ConfigFile)) return new Config();
            try
            {
                string json = File.ReadAllText(ConfigFile);
                return JsonSerializer.Deserialize<Config>(json) ?? new Config();
            }
            catch { return new Config(); }
        }

        public static void Save(Config config)
        {
            try
            {
                string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(ConfigFile, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Failed to save config: {ex.Message}");
            }
        }
    }
}
