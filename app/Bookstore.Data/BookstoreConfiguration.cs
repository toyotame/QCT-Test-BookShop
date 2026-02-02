using System;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

namespace Bookstore.Data
{
    public sealed class BookstoreConfiguration
    {
        private static readonly Lazy<BookstoreConfiguration> Lazy = new Lazy<BookstoreConfiguration>(() => new BookstoreConfiguration());

        private static BookstoreConfiguration Instance => Lazy.Value;

        private readonly Dictionary<string, string?> _appSettings = new Dictionary<string, string?>();
        private readonly Dictionary<string, string?> _connectionStrings = new Dictionary<string, string?>();

        private BookstoreConfiguration()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables()
                .Build();

            foreach (var setting in configuration.GetSection("AppSettings").GetChildren())
            {
                LoadSettingsRecursive(setting, "");
            }

            foreach (var connectionString in configuration.GetSection("ConnectionStrings").GetChildren())
            {
                _connectionStrings[connectionString.Key] = connectionString.Value;
            }
        }

        private void LoadSettingsRecursive(IConfigurationSection section, string prefix)
        {
            var key = string.IsNullOrEmpty(prefix) ? section.Key : $"{prefix}/{section.Key}";

            if (section.Value != null)
            {
                _appSettings[key] = section.Value;
            }

            foreach (var child in section.GetChildren())
            {
                LoadSettingsRecursive(child, key);
            }
        }

        public static void AddSetting(string key, string? value)
        {
            Instance._appSettings[key] = value;
        }

        public static string? GetSetting(string key)
        {
            return Instance._appSettings.TryGetValue(key, out var value) ? value : null;
        }

        public static T? GetSetting<T>(string key)
        {
            var value = Instance._appSettings.TryGetValue(key, out var v) ? v : null;
            if (value == null) return default;

            return (T?)Convert.ChangeType(value, typeof(T));
        }

        public static void AddConnectionString(string key, string? value)
        {
            Instance._connectionStrings[key] = value;
        }

        public static string? GetConnectionString(string key)
        {
            return Instance._connectionStrings.TryGetValue(key, out var value) ? value : null;
        }
    }
}
