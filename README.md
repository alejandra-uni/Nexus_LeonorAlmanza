# NEXUS — Proyecto académico de Desarrollo de Software

Proyecto desarrollado en C# para **UNIFRANZ — Universidad Franz Tamayo**. Este repositorio conserva el trabajo original de Programación II, su documentación de ingeniería y el videojuego **NEXUS: La última realidad**, candidato a pruebas externas (RC1).

## Versiones disponibles

| Carpeta | Descripción |
| --- | --- |
| [NEXUS_CSharp_Consola](NEXUS_CSharp_Consola/) | Primera versión académica en C#/.NET, principalmente de consola; conserva también un prototipo `Nexus.UI`. |
| [NEXUS — Windows Forms y SQL Server](REPOSITORIO%20ALMANZA/NEXUS_Windows%20Forms/) | **Videojuego candidato RC1:** código fuente, instrucciones y script SQL. |
| [REPOSITORIO ALMANZA](REPOSITORIO%20ALMANZA/) | Historial y documentos del proyecto. |
| [docs](docs/) | Análisis, arquitectura, diseño y evidencias de evolución. |
| [Manual Técnico de Programación II](Manual%20T%C3%A9cnico%20de%20Programaci%C3%B3n%20II/) | Material académico. |

## Videojuego NEXUS: La última realidad — RC1

Videojuego de exploración de realidades IRIS con cadete controlable, bus, portales, recursos (energía, salud, estabilidad, fragmentos y herramientas), inventario, combate, rescates y una historia con desenlace. Se desarrolla en **C# + Windows Forms + SQL Server**.

### Instalación y ejecución

1. En Windows, instalar Visual Studio con la carga **Desarrollo de escritorio de .NET**, el SDK **.NET 8**, **SQL Server** y **SQL Server Management Studio (SSMS)**.
2. Descargar o clonar el repositorio. Acceder a [`REPOSITORIO ALMANZA/NEXUS_Windows Forms`](REPOSITORIO%20ALMANZA/NEXUS_Windows%20Forms/).
3. Ejecutar el script [`SQL/NEXUS_DATABASE.sql`](REPOSITORIO%20ALMANZA/NEXUS_Windows%20Forms/SQL/NEXUS_DATABASE.sql) mediante SSMS en la instancia local de SQL Server que se utilizará para jugar. Revisar el script antes de ejecutarlo en una base con datos previos.
4. Abrir `NexusGame/appsettings.json` y adaptar el nombre de la instancia SQL Server a la computadora. La configuración de ejemplo usa autenticación integrada de Windows. Nunca subir contraseñas reales.
5. Abrir `NexusGame/NexusGame.csproj` en Visual Studio, restaurar las dependencias NuGet y ejecutar con **F5**.

**No está certificado un instalador ni la ejecución en red local.** La compilación y el acceso a SQL Server deben verificarse en la computadora del evaluador.

### Funcionalidades y controles

- Crear un cadete y una partida; guardar, consultar, reanudar o eliminar partidas.
- Explorar realidades IRIS, recoger fragmentos, recorrer portales, completar misiones y usar el inventario.
- Administrar energía, salud, estabilidad, recursos y herramientas.
- Combatir enemigos, solicitar rescates y volver a intentar mundos incompletos.

| Tecla | Acción |
| --- | --- |
| WASD / Flechas | Desplazamiento del cadete o bus; en el laberinto pueden variar los movimientos |
| Enter | Interactuar o entrar en un portal/isla |
| Espacio | Ataque cercano |
| E | Disparo |
| Q | Escudo |
| R | Batería/recuperación |
| I | Inventario |
| T | Reparar terreno |
| H | Solicitar rescate |
| F5 | Guardar partida dentro del juego |
| Esc | Volver o solicitar rescate, según escena |
| F10 | Salir |

### Guion breve para pruebas QA

1. Crear una partida de prueba con un cadete ficticio.
2. Entrar a IRIS-07, recoger un fragmento y guardar con **F5**.
3. Cerrar completamente el juego, volver a abrirlo y **reanudar**: comprobar que el estado persisted.
4. Crear una segunda partida: comprobar que no borra la primera; eliminar solo la segunda y verificar que la primera siga.
5. Probar un rescate o misión fallida; comprobar si es posible repetir solo ese mundo.
6. Registrar cualquier error de ejecución, conexión a SQL Server, bloqueo de mapas o recuperación incorrecta del progreso.

### Limitaciones y pendientes conocidos

- Los escenarios 2D y la perspectiva del laberinto se dibujan por código; no son gráficos 3D con motor dedicado.
- La instalación y persistencia todavía **no se han verificado de manera independiente** en otro equipo. Se documentarán resultados en Issues.
- La carpeta del juego contiene archivos `bin/` y `obj/` cargados anteriormente. El `.gitignore` impide incorporarlos de nuevo, pero se recomienda retirarlos del control de versiones.
- El README interno contiene notas de distintas iteraciones de desarrollo; se priorizan aquí las instrucciones de la versión actualmente publicada.

## Estado de la entrega

**Código RC1 subido al repositorio; publicación de la Release `v1.0.0-rc.1` pendiente.** La Release definitiva deberá contener la descripción de funcionalidades, mejoras y limitaciones, e idealmente un paquete fácil de utilizar por los evaluadores.

## Autora

Leonor Alejandra Almanza Arroyo — Proyecto académico de Programación II y Desarrollo de Software — UNIFRANZ, Cochabamba, Bolivia.
