using System.Text.Json;

namespace conzol;

public static class AdatTarolo
{
    private static readonly string FileName =
        Path.Combine(AppContext.BaseDirectory, "adatok.json");

    public static TaroltAdatok Betoltes()
    {
        if (!File.Exists(FileName))
            return new TaroltAdatok();

        var json = File.ReadAllText(FileName);
        return JsonSerializer.Deserialize<TaroltAdatok>(json)
               ?? new TaroltAdatok();
    }

    public static void Mentes(TaroltAdatok adat)
    {
        var json = JsonSerializer.Serialize(adat, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(FileName, json);
    }
}
