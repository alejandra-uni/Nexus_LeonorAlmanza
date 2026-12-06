# NEXUS — La última realidad · RC1

Videojuego de exploración desarrollado en C#, Windows Forms y SQL Server para **UNIFRANZ**.

La guía actualizada de la Misión 02 está aquí:

**[Abrir MISION_02_QA — instrucciones para evaluadores](../../MISION_02_QA/README.md)**

## Dos maneras de ejecutar NEXUS

### 1. Portátil (sin Visual Studio ni SQL Server)

Descarga el ejecutable generado por GitHub Actions (cuando la compilación finalice con éxito), extrae el paquete y ejecuta `NexusGame.exe` en Windows x64.

**Guardado:** `%LOCALAPPDATA%\NEXUS\partidas.json`. El modo portátil está diseñado para jugar y comprobar funcionalidades, pero **no prueba SQL Server**.

### 2. Académica (con SQL Server)

1. Instala .NET 8, Visual Studio (Desarrollo de escritorio .NET), SQL Server y SSMS.
2. Revisa y ejecuta `SQL/NEXUS_DATABASE.sql` en SSMS. Respalda bases anteriores.
3. Configura el nombre de la instancia en `NexusGame/appsettings.json`; usa la autenticación integrada de Windows.
4. Activa la variable de entorno `NEXUS_STORAGE=SQL` para el proceso de NEXUS.
5. Abre `NexusGame/NexusGame.csproj`, compila y ejecuta.

En PowerShell, para un exe previamente publicado:

```powershell
$env:NEXUS_STORAGE = "SQL"
.\NexusGame.exe
```

**Importante:** ambos modos guardan partidas en lugares diferentes y **no sincronizan datos**.

## Funcionalidades disponibles

- Cadetes, creación, consulta, reanudación y eliminación de partidas.
- Base Aurora, bus, realidades IRIS y varios mundos conectados por portales.
- Misiones, recursos, frascos de energía, inventario y herramientas.
- Enemigos, combate cercano o a distancia, escudos, rescates y reintentos.
- Laberinto con perspectiva simulada, suelo colapsable y final narrativo.

## Controles principales

WASD/Flechas: movimiento · Enter: interactuar · Espacio: atacar · E: disparar · Q: escudo · R: batería · I: inventario · T: reparar terreno · H: rescate · F5: guardar · F10: salir.

## Datos de prueba

Usa perfiles ficticios `CadeteQA1` (20 años) y `CadeteQA2` (21 años). No se requieren credenciales reales de jugadores.

## Limitaciones conocidas

- Gráficos 2D y perspectiva 3D simulada, sin motor 3D.
- La versión portátil no demuestra persistencia SQL Server.
- Sin instalador gráfico ni conexión en red local.
- Las pruebas externas de instalación, guardado y reintentos están pendientes.
- La compilación y disponibilidad del exe dependen del resultado de GitHub Actions.

## Recursos de la evaluación

- [Instrucciones completas](../../MISION_02_QA/README.md)
- [Funcionalidades y limitaciones](../../MISION_02_QA/FUNCIONALIDADES_Y_LIMITACIONES.md)
- [Datos de prueba](../../MISION_02_QA/DATOS_Y_PRUEBAS.md)
- [Registro QA](QA/PRUEBAS_RC1.md)
- [Issues](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/issues)

**Autora:** Leonor Alejandra Almanza Arroyo · UNIFRANZ — Universidad Franz Tamayo.
