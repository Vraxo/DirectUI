using System.Text.Json;

namespace DirectUI;

internal static class SettingsManager
{
    private static readonly string SettingsDirectory = Path.Combine(AppContext.BaseDirectory, "Data");
    private static readonly string SettingsFilePath = Path.Combine(SettingsDirectory, "settings.json");

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static void SaveSettings(DirectUISettings settings)
    {
        try
        {
            Directory.CreateDirectory(SettingsDirectory);
            string json = JsonSerializer.Serialize(settings, SerializerOptions);
            File.WriteAllText(SettingsFilePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DirectUI] Error saving settings to {SettingsFilePath}: {ex.Message}");
        }
    }

    public static DirectUISettings LoadSettings()
    {
        if (!File.Exists(SettingsFilePath))
        {
            return new DirectUISettings();
        }

        try
        {
            string json = File.ReadAllText(SettingsFilePath);
            return JsonSerializer.Deserialize<DirectUISettings>(json, SerializerOptions) ?? new DirectUISettings();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DirectUI] Error loading settings from {SettingsFilePath}. Using defaults. Error: {ex.Message}");
            return new DirectUISettings();
        }
    }
}