using NexusGame.Data;
using NexusGame.UI;
namespace NexusGame;
internal static class Program {
 [STAThread] static void Main(){ ApplicationConfiguration.Initialize(); Application.Run(new RCWelcome()); }
}
