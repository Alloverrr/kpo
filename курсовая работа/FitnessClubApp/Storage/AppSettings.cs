using System.Text.Json;

namespace FitnessClubApp.Storage;

public class AppSettings
{
    public string LastLogin { get; set; } = string.Empty;
    public bool AutoSaveOnExit { get; set; } = true;

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public static AppSettings Load(string path = "appsettings.json")
    {
        if (!File.Exists(path))
            return new AppSettings();

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<AppSettings>(json, Options) ?? new AppSettings();
    }

    public void Save(string path = "appsettings.json")
    {
        var json = JsonSerializer.Serialize(this, Options);
        File.WriteAllText(path, json);
    }
}