using System;
using System.IO;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;

public static class AppConfig
{
    public static IConfigurationRoot Configuration { get; private set; }
    private static readonly string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

    static AppConfig()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory) // Устанавливаем путь к файлу
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        Configuration = builder.Build();
    }
    public static void isConfigExist()
    {
        if (!File.Exists(configPath))
        {
            // Создаём JSON-объект
            var defaultConfig = new JObject(
                new JProperty("mainSettings",
                    new JObject(
                        new JProperty("emailsRoot", ""),
                        new JProperty("subjectRoot", ""),
                        new JProperty("textRoot", ""),
                        new JProperty("recipientEmail", ""),
                        new JProperty("forwardEmail", "")
                    )
                ),
                new JProperty("readMessages",
                    new JObject(
                        new JProperty("filterDate", "3")
                    )
                )
            );
            string formattedJson = defaultConfig.ToString();

            // Записываем в файл
            File.WriteAllText(configPath, formattedJson);
        }
    }
    public static string GetEmailsRoot() => Configuration["mainSettings:emailsRoot"];
    public static string GetSubjectRoot() => Configuration["mainSettings:subjectRoot"];
    public static string GetTextRoot() => Configuration["mainSettings:textRoot"];
    public static string GetFilterRoot() => Configuration["mainSettings:filterRoot"];
    public static string GetRecipientEmail() => Configuration["mainSettings:recipientEmail"];
    public static string GetForwardEmail() => Configuration["mainSettings:forwardEmail"];
    public static string GetFilterDate() => Configuration["readMessages:filterDate"];
    public static void UpdateSetting(string section, string key, string value)
    {
        

            var json = File.ReadAllText(configPath);
            var jsonObj = JObject.Parse(json);

            if (jsonObj[section] != null)
            {
                jsonObj[section][key] = value;
            }
            else
            {
                throw new Exception($"Секция '{section}' не найдена в файле конфигурации.");
            }

            File.WriteAllText(configPath, jsonObj.ToString());
            LoadConfiguration(); // Перезагружаем конфигурацию
        
    }
    private static void LoadConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        Configuration = builder.Build();
    }
}
