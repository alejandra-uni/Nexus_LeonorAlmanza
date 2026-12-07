# NEXUS — La última realidad | UNIFRANZ

**Software Engineering Bootcamp 2026 · Release Candidate RC1**

Videojuego individual de exploración, misiones y realidades IRIS, desarrollado en **C#, Windows Forms y SQL Server** como proyecto académico de UNIFRANZ (Universidad Franz Tamayo).

## Empieza aquí

**[MISIÓN 02 — Instrucciones y paquete QA](MISION_02_QA/README.md)**

- **Jugar sin Visual Studio ni SQL Server:** descarga directamente el [**ZIP NEXUS-PORTATIL-WINDOWS-X64.zip**](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/releases/download/v1.0.0-rc.1/NEXUS-PORTATIL-WINDOWS-X64.zip) desde la Release oficial `v1.0.0-rc.1`. Extrae el ZIP y abre `NexusGame.exe` en Windows x64. Guarda partidas localmente en JSON.
- **Evaluación técnica con SQL Server:** utiliza el código fuente y el modo `NEXUS_STORAGE=SQL`, siguiendo el manual.
- **[Funciones y limitaciones](MISION_02_QA/FUNCIONALIDADES_Y_LIMITACIONES.md)** · **[Datos y casos de prueba](REPOSITORIO%20ALMANZA/NEXUS_Windows%20Forms/QA/PRUEBAS_RC1.md)**

## ¿De qué trata?

Despiertas en una estación sin recuerdos. Aurora te guía hacia seis realidades donde debes recuperar fragmentos de memoria. Explora islas, usa el bus, cruza portales, recolecta recursos, combate enemigos y descubre la historia detrás de IRIS.

### Funcionalidades destacadas

- Crear cadete y partidas independientes; **guardar, reanudar y eliminar**.
- Base Aurora, exploración con bus, mundos de IRIS-07, misiones y portales.
- Barras de salud, energía y estabilidad; frascos de energía e inventario.
- Enemigos, disparos, rescates, suelos colapsables y laberinto con perspectiva simulada.
- Escenas narrativas, capítulos desbloqueables y desenlace final.

## Organización del repositorio

| Ruta | Contenido |
|---|---|
| [MISION_02_QA](MISION_02_QA/) | **Guía de evaluación, funciones, limitaciones y datos de prueba** |
| [REPOSITORIO ALMANZA/NEXUS_Windows Forms](REPOSITORIO%20ALMANZA/NEXUS_Windows%20Forms/) | **Código fuente actual de NEXUS**, script SQL y README técnico |
| [NEXUS_CSharp_Consola](NEXUS_CSharp_Consola/) | Versión académica anterior en C# y prototipo inicial |
| [docs](docs/) | Documentación de arquitectura y diseño |
| [Manual Técnico de Programación II](Manual%20T%C3%A9cnico%20de%20Programaci%C3%B3n%20II/) | Material del curso |

## Estado de la RC1

El código y las instrucciones están disponibles. El ejecutable portátil Windows x64 **se compiló y está adjunto directamente a la [Release oficial RC1](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/releases/tag/v1.0.0-rc.1)** en **Assets**. [**Descargar el ZIP directamente**](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/releases/download/v1.0.0-rc.1/NEXUS-PORTATIL-WINDOWS-X64.zip). No hay que entrar en Actions ni iniciar sesión para buscar un artefacto. La compilación no sustituye la prueba de ejecución y guardado por otro estudiante. La prueba por un estudiante QA externo está pendiente; no se afirma que se haya verificado.

**Pendientes conocidos:** gráficos 2D/3D simulado, posibles rutas bloqueadas, instalación externa por probar, sin instalador ni red local. Se documentan en [Funciones y limitaciones](MISION_02_QA/FUNCIONALIDADES_Y_LIMITACIONES.md) y en Issues.

**Misión 03:** consulta la [Release oficial v1.0.0-rc.1](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/releases/tag/v1.0.0-rc.1) para descargar el juego y revisar las limitaciones conocidas.

## Créditos

Leonor Alejandra Almanza Arroyo · UNIFRANZ — Universidad Franz Tamayo · Cochabamba, Bolivia.
