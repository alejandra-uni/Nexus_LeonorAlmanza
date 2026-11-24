using Microsoft.Data.SqlClient;
using System.Text.Json;

namespace NexusGame.Data;

public static class Database
{
    private sealed class Settings
    {
        public Dictionary<string, string> ConnectionStrings { get; set; } = new();
    }

    private static string ConnectionString
    {
        get
        {
            string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(path))
                path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            var settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText(path));
            return settings?.ConnectionStrings.GetValueOrDefault("Nexus")
                ?? throw new InvalidOperationException("No se encontró ConnectionStrings:Nexus.");
        }
    }

    public static SqlConnection Open()
    {
        var cn = new SqlConnection(ConnectionString);
        cn.Open();
        return cn;
    }

    public static void Initialize()
    {
        using var cn = Open();
        using var cmd = new SqlCommand("SELECT 1 FROM dbo.Realidad", cn);
        cmd.ExecuteScalar();
    }
}
