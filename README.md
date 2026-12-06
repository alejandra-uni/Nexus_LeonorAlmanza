# NEXUS — Proyecto académico

Videojuego y ejercicios de programación desarrollados en C# para **UNIFRANZ** (Universidad Franz Tamayo). Este repositorio reúne el trabajo inicial de Programación II, la documentación de ingeniería y el espacio para la Release Candidate RC1 de NEXUS.

## Organización

| Carpeta | Contenido |
| --- | --- |
| [NEXUS_CSharp_Consola](NEXUS_CSharp_Consola/) | Versión académica inicial en C# / .NET: proyecto de consola **Nexus** y una interfaz Windows Forms temprana **Nexus.UI**. No es el videojuego RC1. |
| [REPOSITORIO ALMANZA](REPOSITORIO%20ALMANZA/) | Entregas y documentación de evolución de NEXUS. |
| [Manual Técnico de Programación II](Manual%20T%C3%A9cnico%20de%20Programaci%C3%B3n%20II/) | Manual de contenidos del curso. |
| [docs](docs/) | Diseño, arquitectura, análisis y evidencias. |
| [ENGINEERING_REVIEW_NEXUS .md](ENGINEERING_REVIEW_NEXUS%20.md) | Revisión de ingeniería anterior. |

## NEXUS — versión de consola (H3)

Implementa en C# el registro y validación del cadete, recursos como energía y estabilidad, selección de realidades IRIS, exploración de mapas, recolección de recursos y prueba de conexión TCP.

**Ejecución:** abrir `NEXUS_CSharp_Consola/Nexus/Nexus.slnx` o `NEXUS_CSharp_Consola/Nexus/Nexus/Nexus.csproj` con Visual Studio compatible con .NET 10 y ejecutar el proyecto de consola. Esta versión **no requiere SQL Server**.

> Nota: la carpeta histórica incluye también el proyecto `Nexus.UI` de Windows Forms; se conserva como evidencia de evolución, separado de la RC1.

## NEXUS — videojuego Windows Forms + SQL Server (RC1)

La nueva versión de exploración *La última realidad* se prepara para pruebas externas. Su código fuente, script de SQL Server y manual de ejecución deben cargarse en una carpeta nueva **NEXUS_RC1_WindowsForms_SQL/**. El código RC1 aún no está publicado en este repositorio; no confundirlo con versiones anteriores.

Funcionalidades a verificar con la RC1: creación y eliminación de partidas, guardado y continuación, varias realidades, inventario, misiones, rescates y cierre del juego. La compilación, la conexión de SQL Server y la persistencia se deben validar en una computadora distinta antes de la entrega.

## Para evaluadores QA

Cuando esté publicada la Release `v1.0.0-rc.1`, sus instrucciones de instalación, configuración y ejecución estarán en el README de la carpeta RC1. Es necesario usar Visual Studio, .NET para Windows, SQL Server y el script correspondiente; **no subir contraseñas ni datos sensibles**.

**Estado:** reorganización del repositorio en preparación de RC1. La publicación de la versión candidata todavía está pendiente.

## Autoría

Leonor Alejandra Almanza Arroyo — Proyecto académico de Programación II / Desarrollo de Software — UNIFRANZ, Cochabamba, Bolivia.
