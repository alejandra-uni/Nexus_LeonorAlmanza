# Misión 02 — Guía para instalar y ejecutar NEXUS

Este directorio reúne lo necesario para estudiantes de control de calidad (QA) de UNIFRANZ.

## Opción A — Jugar directamente, sin Visual Studio y sin SQL Server

**Modo portátil (partidas locales).**

1. Entra a la [Release oficial NEXUS v1.0.0-rc.1](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/releases/tag/v1.0.0-rc.1).
2. Descarga el archivo adjunto **`NEXUS-PORTATIL-WINDOWS-X64.zip`** en **Assets** (no el ZIP de código fuente).
3. Extrae el ZIP en una carpeta de Windows.
4. Ejecuta `NexusGame.exe` en Windows de 64 bits.
5. Crea un cadete, juega y utiliza **F5** para guardar.
6. Cierra el juego y vuelve a abrirlo: elige **Reanudar**.

**No necesitas Visual Studio, SQL Server ni instalar .NET 8**: el comando de publicación incluye el runtime .NET. Puede haber archivos auxiliares junto al .exe; no los elimines.

Las partidas se guardan automáticamente en **`%LOCALAPPDATA%\NEXUS\partidas.json`** y quedan disponibles después de cerrar el programa.

**Importante:** este modo guarda localmente en JSON. **No sirve para demostrar persistencia SQL Server.** Las partidas locales y las partidas SQL son independientes.

La compilación del ejecutable portátil ya fue exitosa. Si la Release aún no muestra el archivo adjunto, también puede descargarse desde el [resultado de compilación](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/actions/runs/47707905888) iniciando sesión en GitHub.

## Opción B — Compilar y probar NEXUS con SQL Server (integración académica)

Este modo sigue siendo necesario para evaluar las operaciones de persistencia de la asignatura.

1. En Windows, instala Visual Studio con **Desarrollo de escritorio .NET**, SDK .NET 8, SQL Server y SSMS.
2. En SSMS, revisa y ejecuta `REPOSITORIO ALMANZA/NEXUS_Windows Forms/SQL/NEXUS_DATABASE.sql` en tu instancia de pruebas. Haz copia de seguridad de bases anteriores.
3. Edita `REPOSITORIO ALMANZA/NEXUS_Windows Forms/NexusGame/appsettings.json` y ajusta la instancia a tu equipo. Se usa autenticación integrada de Windows; no hace falta publicar usuarios ni claves de SQL.
4. Configura la variable de entorno **`NEXUS_STORAGE=SQL`** en el proceso que ejecutará NEXUS.
5. Abre `NexusGame.csproj` en Visual Studio y ejecuta el videojuego o compílalo con `dotnet publish`.

En PowerShell desde la carpeta que contiene el exe:

```powershell
$env:NEXUS_STORAGE = "SQL"
.\NexusGame.exe
```

Si ejecutas desde Visual Studio, debe heredarse la misma variable de entorno desde la sesión que lo inicia. **Sin `NEXUS_STORAGE=SQL` se activa el guardado local**, incluso si SQL Server está instalado.

## Comprobación rápida para QA

- Crear `CadeteQA1`, edad 20; guardar con F5, cerrar, volver a abrir y reanudar.
- Crear `CadeteQA2`, edad 21; comprobar que la primera partida sigue.
- Eliminar solo la segunda partida.
- Explorar IRIS-07, recoger fragmentos, usar inventario y probar un rescate.
- Para evaluar SQL: repetir las pruebas con `NEXUS_STORAGE=SQL`.

## Atención

- Los datos de ejemplo son cadetes ficticios dentro del juego, **no credenciales de SQL Server**.
- La versión portátil es solo para Windows x64.
- No hay ejecución en red local ni instalador interactivo.
- El programa tiene gráficos 2D y perspectiva simulada, no un motor 3D.
- Si Windows muestra una advertencia por tratarse de un ejecutable sin firma digital, revisa la procedencia del archivo antes de ejecutarlo.
