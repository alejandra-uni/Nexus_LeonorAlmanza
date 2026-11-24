namespace NexusGame.Models;

public class SistemaNexus
{
    public Cadete CadetePrincipal { get; }
    public Cadete CadeteRespaldo { get; }

    public SistemaNexus(Cadete principal, Cadete respaldo)
    {
        CadetePrincipal = principal;
        CadeteRespaldo = respaldo;
    }
}
