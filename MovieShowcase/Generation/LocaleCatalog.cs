using System.Text.Json;

namespace MovieShowcase.Generation;

public class LocaleCatalog
{
    private readonly Dictionary<string, LocaleData> _locales;

    public LocaleCatalog(string folder)
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        _locales = Directory.GetFiles(folder, "*.json").Select(file => JsonSerializer.Deserialize<LocaleData> 
            (File.ReadAllText(file), options) !)
            .ToDictionary(LocaleCatalog => LocaleCatalog.Code);
    }

    public IEnumerable<LocaleData> All => _locales.Values.OrderBy(locale => locale.Code, StringComparer.Ordinal);

    public LocaleData? Find(string code) => _locales.GetValueOrDefault(code);
}