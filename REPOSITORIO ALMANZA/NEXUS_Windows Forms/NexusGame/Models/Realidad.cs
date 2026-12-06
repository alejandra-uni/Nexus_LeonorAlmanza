namespace NexusGame.Models;

public class Realidad
{
    public string Codigo { get; init; } = "";
    public string Nombre { get; init; } = "";
    public string Descripcion { get; init; } = "";
    public int[,] Mapa { get; init; } = new int[6, 8];

    public static List<Realidad> Catalogo() => new()
    {
        new Realidad {
            Codigo="IRIS-07", Nombre="Valle de Cristal",
            Descripcion="Formaciones luminosas y cristales de energía.",
            Mapa=new int[,] {
                {1,1,1,1,1,1,1,1}, {1,1,3,1,1,1,1,1},
                {1,1,1,3,2,1,1,1}, {1,1,1,1,3,1,1,1},
                {1,1,1,1,1,1,1,1}, {1,4,1,1,1,1,1,1}
            }
        },
        new Realidad {
            Codigo="IRIS-12", Nombre="Sector Abisal",
            Descripcion="Una zona profunda con señales desconocidas.",
            Mapa=new int[,] {
                {1,1,1,1,1,1,1,1}, {1,1,1,3,1,1,1,1},
                {1,1,4,1,3,4,1,1}, {1,1,1,3,2,1,1,1},
                {1,1,1,1,1,1,1,1}, {1,1,1,1,1,1,1,1}
            }
        },
        new Realidad {
            Codigo="IRIS-21", Nombre="Zona de Interferencia",
            Descripcion="Una realidad afectada por interferencias.",
            Mapa=new int[,] {
                {1,1,1,3,1,1,1,1}, {1,3,3,1,1,1,1,1},
                {1,1,1,2,4,1,1,1}, {1,1,1,1,1,1,1,1},
                {1,1,4,1,1,1,1,1}, {1,1,1,1,1,1,1,1}
            }
        },
new Realidad { Codigo="IRIS-30", Nombre="Laberinto de Neón", Descripcion="Encuentra los ecos entre corredores. Aurora oculta algo.", Mapa=new int[,] {{1,1,1,0,1,1,3,1},{0,0,1,0,1,0,0,1},{3,1,1,1,1,1,1,1},{1,0,0,0,0,1,0,1},{1,1,3,1,1,1,0,1},{1,1,1,1,0,1,3,1}} },
new Realidad { Codigo="IRIS-31", Nombre="Santuario perdido", Descripcion="Los recuerdos de Aurora están fragmentados.", Mapa=new int[,] {{1,1,1,1,1,1,1,1},{1,0,3,1,0,1,3,1},{1,1,1,1,1,1,1,1},{1,1,0,2,1,0,1,1},{1,3,1,1,1,1,1,1},{1,1,1,1,3,1,1,1}} },
new Realidad { Codigo="IRIS-32", Nombre="Núcleo de IRIS", Descripcion="Recupera los tres ecos y vence a la última guardiana.", Mapa=new int[,] {{1,1,1,1,1,1,1,1},{1,1,3,1,1,1,1,1},{1,1,1,1,2,1,1,1},{1,1,1,3,1,1,1,1},{1,1,1,1,1,3,1,1},{1,1,1,1,1,1,1,1}} }
    };
}
