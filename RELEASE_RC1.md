# NEXUS — Release Candidate RC1

**Versión:** `v1.0.0-rc.1`  
**Software Engineering Bootcamp 2026 · UNIFRANZ**  
**Proyecto individual:** NEXUS: La última realidad

## Descargar ejecutable NEXUS

**[⬇ Descargar directamente NEXUS-PORTATIL-WINDOWS-X64.zip](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/releases/download/v1.0.0-rc.1/NEXUS-PORTATIL-WINDOWS-X64.zip)**

Extrae el ZIP y ejecuta **`NexusGame.exe`** en Windows de 64 bits. El modo portátil guarda las partidas localmente, sin configurar SQL Server ni abrir Visual Studio.

**[Ver la Release oficial v1.0.0-rc.1](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/releases/tag/v1.0.0-rc.1)**

## Funcionalidades disponibles

NEXUS es un videojuego de aventuras desarrollado en **C# y Windows Forms**, con persistencia SQL Server en el modo académico.

- Crear cadetes y partidas independientes; **guardar, reanudar y eliminar**.
- Explorar la Base Aurora, conducir el bus y acceder a realidades IRIS.
- Recorrer mundos conectados por portales, reunir fragmentos y completar misiones.
- Usar inventario, frascos de energía, baterías, escudos y herramientas.
- Enfrentarse a enemigos, emplear ataques y solicitar rescates.
- Afrontar caminos que colapsan, laberintos de perspectiva simulada y el desenlace de la historia.

## Mejoras de esta semana

- Correcciones de errores de compilación detectados durante el desarrollo.
- Más realidades, escenarios, animaciones, recursos, combates y reintentos de misión.
- Guardado y reanudación de partidas.
- **Ejecutable portátil Windows x64** que abre sin Visual Studio ni SQL Server y conserva partidas en el equipo.
- Documentación de instalación, configuración, controles, datos de prueba y problemas pendientes.
- Actualizaciones registradas en commits e Issues.

## Descargar y ejecutar

Desde el [enlace de descarga directa](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/releases/download/v1.0.0-rc.1/NEXUS-PORTATIL-WINDOWS-X64.zip) o desde **Assets**, descargar **`NEXUS-PORTATIL-WINDOWS-X64.zip`**, descomprimir y ejecutar **`NexusGame.exe`** en Windows de 64 bits. No se necesita Visual Studio ni SQL Server para el **modo portátil**.

**Estado comprobado por la desarrolladora:** el ejecutable portátil se abrió correctamente en Windows sin Visual Studio ni SQL Server; se pudo jugar, guardar el progreso, cerrar el programa y continuar una partida guardada al abrirlo de nuevo. La versión está preparada para la jornada de evaluación QA.

Para evaluar **SQL Server**, usar el código del repositorio, el script `REPOSITORIO ALMANZA/NEXUS_Windows Forms/SQL/NEXUS_DATABASE.sql`, las instrucciones de [MISION_02_QA](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/tree/main/MISION_02_QA) y la variable `NEXUS_STORAGE=SQL`.

## Estado de funcionamiento

Se verificó en la computadora de desarrollo que el ejecutable portátil inicia y permite jugar, guardar y recuperar partidas incluso después de cerrar el programa. Los evaluadores podrán repetir estas comprobaciones durante el Quality Assurance Day.

## Limitaciones técnicas conocidas

- El modo portátil guarda las partidas localmente en JSON; **no utiliza SQL Server**.
- El modo académico conserva la conexión a SQL Server y necesita configurar una instancia. Los guardados de ambos modos son independientes.
- Los escenarios son 2D con perspectiva simulada, no un motor 3D real.
- No incluye instalador interactivo ni funcionamiento en red local.
- El ejecutable no tiene firma digital comercial. Windows puede mostrar una advertencia de seguridad 

Estas limitaciones técnicas no impidieron que la desarrolladora ejecutara el juego y comprobara el guardado portátil. La evaluación externa es una etapa posterior, no un error detectado.

**Documentación:** [README principal](https://github.com/alejandra-uni/Nexus_LeonorAlmanza) · [Misión 02](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/tree/main/MISION_02_QA) · [Issues pendientes](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/issues)

**Autora:** Leonor Alejandra Almanza Arroyo — UNIFRANZ, Universidad Franz Tamayo.
