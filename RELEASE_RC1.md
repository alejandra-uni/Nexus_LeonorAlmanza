# NEXUS — Release Candidate RC1

**Versión:** `v1.0.0-rc.1`  
**Software Engineering Bootcamp 2026 · UNIFRANZ**  
**Proyecto individual:** NEXUS: La última realidad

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

En **Assets**, descargar **`NEXUS-PORTATIL-WINDOWS-X64.zip`**, descomprimir y ejecutar **`NexusGame.exe`** en Windows de 64 bits. No se necesita Visual Studio ni SQL Server para el **modo portátil**.

La desarrolladora comprobó que el ejecutable abre y guarda/reanuda partidas. **Las pruebas independientes por un evaluador QA todavía están pendientes.**

Para evaluar **SQL Server**, usar el código del repositorio, el script `REPOSITORIO ALMANZA/NEXUS_Windows Forms/SQL/NEXUS_DATABASE.sql`, las instrucciones de [MISION_02_QA](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/tree/main/MISION_02_QA) y la variable `NEXUS_STORAGE=SQL`.

## Limitaciones conocidas

- El modo portátil guarda localmente en JSON y **no demuestra persistencia SQL Server**.
- El modo SQL requiere una instancia de SQL Server configurada; ambos modos tienen partidas separadas.
- Los gráficos usan 2D y perspectiva simulada, no un motor 3D real.
- Quedan pruebas externas pendientes de instalación, rutas colapsables, rescates y reanudación con SQL Server.
- No hay instalador interactivo conectado a GitHub, funcionalidad en red local ni firma digital del ejecutable.
- Windows puede advertir sobre el ejecutable no firmado; revisar su procedencia antes de abrirlo.

**Documentación:** [README principal](https://github.com/alejandra-uni/Nexus_LeonorAlmanza) · [Misión 02](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/tree/main/MISION_02_QA) · [Issues pendientes](https://github.com/alejandra-uni/Nexus_LeonorAlmanza/issues)

**Autora:** Leonor Alejandra Almanza Arroyo — UNIFRANZ, Universidad Franz Tamayo.
