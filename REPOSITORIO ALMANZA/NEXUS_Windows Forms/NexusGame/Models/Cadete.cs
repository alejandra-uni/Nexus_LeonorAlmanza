namespace NexusGame.Models;

public class Cadete
{
    public int CadeteId { get; set; }
    public string Nombre { get; set; } = "";
    public int Edad { get; set; }
    private int energia = 100;
    private int estabilidad = 100;

    public int Energia
    {
        get => energia;
        set => energia = Math.Clamp(value, 0, 100);
    }

    public int Estabilidad
    {
        get => estabilidad;
        set => estabilidad = Math.Clamp(value, 0, 100);
    }

    public string Realidad { get; set; } = "IRIS-07";

    public Cadete() { }

    public Cadete(string nombre, int edad, string realidad, int energia, int estabilidad)
    {
        Nombre = nombre;
        Edad = edad;
        Realidad = realidad;
        Energia = energia;
        Estabilidad = estabilidad;
    }

    public void RecuperarEnergia() => Energia += 20;
    public void GastarEnergia(int cantidad) => Energia -= cantidad;
    public void AumentarEstabilidad(int cantidad) => Estabilidad += cantidad;
    public void ReducirEstabilidad(int cantidad) => Estabilidad -= cantidad;
}
