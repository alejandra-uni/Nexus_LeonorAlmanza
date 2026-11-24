using NexusGame.Data;
using NexusGame.UI;

namespace NexusGame;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            Database.Initialize();
            Application.Run(new IntroForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "No se pudo iniciar NEXUS.\n\n" + ex.Message +
                "\n\nRevisa la conexión en appsettings.json y ejecuta primero SQL\\NEXUS_DATABASE.sql.",
                "NEXUS - Error de inicio", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
