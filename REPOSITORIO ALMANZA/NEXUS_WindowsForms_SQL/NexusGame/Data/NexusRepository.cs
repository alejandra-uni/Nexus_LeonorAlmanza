using Microsoft.Data.SqlClient;
using NexusGame.Models;

namespace NexusGame.Data;

public class NexusRepository
{
    public int CrearCadete(Cadete c)
    {
        using var cn = Database.Open();
        using var cmd = new SqlCommand(@"
INSERT INTO dbo.Cadete(Nombre, Edad, Energia, Estabilidad, RealidadActualId)
OUTPUT INSERTED.CadeteId
VALUES(@nombre,@edad,@energia,@estabilidad,
       (SELECT RealidadId FROM dbo.Realidad WHERE Codigo=@realidad));", cn);
        cmd.Parameters.AddWithValue("@nombre", c.Nombre);
        cmd.Parameters.AddWithValue("@edad", c.Edad);
        cmd.Parameters.AddWithValue("@energia", c.Energia);
        cmd.Parameters.AddWithValue("@estabilidad", c.Estabilidad);
        cmd.Parameters.AddWithValue("@realidad", c.Realidad);
        return (int)cmd.ExecuteScalar()!;
    }

    public int CrearPartida(int cadeteId, string realidad)
    {
        using var cn = Database.Open();
        using var cmd = new SqlCommand(@"
INSERT INTO dbo.Partida(CadeteId, Estado, RealidadActualId, FilaJugador, ColumnaJugador)
OUTPUT INSERTED.PartidaId
VALUES(@cadeteId,'activa',
 (SELECT RealidadId FROM dbo.Realidad WHERE Codigo=@realidad),0,0);", cn);
        cmd.Parameters.AddWithValue("@cadeteId", cadeteId);
        cmd.Parameters.AddWithValue("@realidad", realidad);
        return (int)cmd.ExecuteScalar()!;
    }

    public void GuardarEstado(Cadete c, int partidaId, string realidad, int fila, int columna, int recursos)
    {
        using var cn = Database.Open();
        using var tx = cn.BeginTransaction();
        try
        {
            using (var cmd = new SqlCommand(@"
UPDATE dbo.Cadete
SET Energia=@energia, Estabilidad=@estabilidad,
    RealidadActualId=(SELECT RealidadId FROM dbo.Realidad WHERE Codigo=@realidad)
WHERE CadeteId=@cadeteId;", cn, tx))
            {
                cmd.Parameters.AddWithValue("@energia", c.Energia);
                cmd.Parameters.AddWithValue("@estabilidad", c.Estabilidad);
                cmd.Parameters.AddWithValue("@realidad", realidad);
                cmd.Parameters.AddWithValue("@cadeteId", c.CadeteId);
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new SqlCommand(@"
UPDATE dbo.Partida
SET RealidadActualId=(SELECT RealidadId FROM dbo.Realidad WHERE Codigo=@realidad),
    FilaJugador=@fila, ColumnaJugador=@columna,
    FechaActualizacion=SYSDATETIME(), Estado='activa'
WHERE PartidaId=@partidaId;", cn, tx))
            {
                cmd.Parameters.AddWithValue("@realidad", realidad);
                cmd.Parameters.AddWithValue("@fila", fila);
                cmd.Parameters.AddWithValue("@columna", columna);
                cmd.Parameters.AddWithValue("@partidaId", partidaId);
                cmd.ExecuteNonQuery();
            }

            using (var cmd = new SqlCommand(@"
DECLARE @misionId int = (SELECT TOP 1 MisionId FROM dbo.Mision WHERE RealidadId =
 (SELECT RealidadId FROM dbo.Realidad WHERE Codigo=@realidad));
IF @misionId IS NOT NULL
BEGIN
 MERGE dbo.ProgresoMision AS t
 USING (SELECT @partidaId PartidaId, @misionId MisionId) AS s
 ON t.PartidaId=s.PartidaId AND t.MisionId=s.MisionId
 WHEN MATCHED THEN UPDATE SET CantidadActual=@recursos,
   Estado=CASE WHEN @recursos>=3 THEN 'completada' ELSE 'en curso' END,
   FechaCompletada=CASE WHEN @recursos>=3 THEN SYSDATETIME() ELSE NULL END
 WHEN NOT MATCHED THEN INSERT(PartidaId,MisionId,CantidadActual,Estado,FechaCompletada)
 VALUES(@partidaId,@misionId,@recursos,
   CASE WHEN @recursos>=3 THEN 'completada' ELSE 'en curso' END,
   CASE WHEN @recursos>=3 THEN SYSDATETIME() ELSE NULL END);
END", cn, tx))
            {
                cmd.Parameters.AddWithValue("@partidaId", partidaId);
                cmd.Parameters.AddWithValue("@realidad", realidad);
                cmd.Parameters.AddWithValue("@recursos", recursos);
                cmd.ExecuteNonQuery();
            }
            using (var cmd = new SqlCommand(@"
IF @recursos > 0
BEGIN
 MERGE dbo.Inventario AS t
 USING (SELECT @partidaId PartidaId, 1 RecursoId) AS s
 ON t.PartidaId=s.PartidaId AND t.RecursoId=s.RecursoId
 WHEN MATCHED THEN UPDATE SET Cantidad=@recursos
 WHEN NOT MATCHED THEN INSERT(PartidaId,RecursoId,Cantidad)
 VALUES(@partidaId,1,@recursos);
END", cn, tx))
            {
                cmd.Parameters.AddWithValue("@partidaId", partidaId);
                cmd.Parameters.AddWithValue("@recursos", recursos);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
        }
        catch { tx.Rollback(); throw; }
    }

    public List<string> ObtenerCadetes()
    {
        var result = new List<string>();
        using var cn = Database.Open();
        using var cmd = new SqlCommand("SELECT Nombre, Edad, Energia, Estabilidad FROM dbo.Cadete ORDER BY CadeteId DESC;", cn);
        using var rd = cmd.ExecuteReader();
        while (rd.Read())
            result.Add($"{rd.GetString(0)} | {rd.GetInt32(1)} años | Energía {rd.GetInt32(2)} | Estabilidad {rd.GetInt32(3)}");
        return result;
    }
}
