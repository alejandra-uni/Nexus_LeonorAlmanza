using System.Text.Json;

namespace NexusGame.UI;

/// <summary>
/// Guardado portátil: no necesita SQL Server ni Visual Studio.
/// Es independiente de las partidas del modo académico con SQL Server.
/// </summary>
public static class LocalSaveStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private static readonly object Sync = new();

    public static string SavePath
    {
        get
        {
            var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrWhiteSpace(folder))
                folder = AppContext.BaseDirectory;
            return Path.Combine(folder, "NEXUS", "partidas.json");
        }
    }

    public static List<RCState> List()
    {
        lock (Sync)
        {
            if (!File.Exists(SavePath)) return new List<RCState>();
            try
            {
                return JsonSerializer.Deserialize<List<RCState>>(File.ReadAllText(SavePath))
                       ?? new List<RCState>();
            }
            catch (JsonException ex)
            {
                throw new InvalidOperationException(
                    "El archivo de partidas locales está dañado. Revisa " + SavePath
                    + " antes de crear partidas nuevas.", ex);
            }
        }
    }

    public static void Save(RCState state)
    {
        lock (Sync)
        {
            var partidas = List();
            if (state.Id <= 0)
                state.Id = partidas.Count == 0 ? 1 : partidas.Max(p => p.Id) + 1;

            partidas.RemoveAll(p => p.Id == state.Id);
            partidas.Insert(0, state);
            Write(partidas);
        }
    }

    public static void Delete(int id)
    {
        lock (Sync)
        {
            var partidas = List();
            partidas.RemoveAll(p => p.Id == id);
            Write(partidas);
        }
    }

    private static void Write(List<RCState> partidas)
    {
        var file = SavePath;
        Directory.CreateDirectory(Path.GetDirectoryName(file)!);
        var temp = file + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(partidas, JsonOptions));
        File.Move(temp, file, overwrite: true);
    }
}
