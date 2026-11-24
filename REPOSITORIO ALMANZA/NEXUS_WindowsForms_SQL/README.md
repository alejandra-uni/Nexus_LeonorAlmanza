# NEXUS — Transit Hub + exploración IRIS

## Flujo modificado
1. Intro NEXUS.
2. Registro del cadete.
3. **Hub de realidades**: selecciona destinos con botones ◀/▶, teclas A/D o Enter; el bus NEXUS TRANSIT se desplaza visualmente.
4. Aborda el destino para entrar al mapa de exploración existente.
5. En el Hub puedes recuperar energía (+20) y guardar el estado en SQL.
6. En el mapa, el piso de las casillas que abandonas colapsa y quedan marcadas como ╳, bloqueando el retorno; se mantienen recursos/anomalías y la lógica de NEXUS.

## Requisitos / ejecución
Windows, Visual Studio 2022 con .NET Desktop Development, SQL Server/LocalDB. Ejecuta `SQL/NEXUS_DATABASE.sql`, revisa `NexusGame/appsettings.json`, abre `NexusGame/NexusGame.csproj`, restaura, compila y ejecuta.

**Importante:** no pude compilar ni ejecutar Windows Forms en este entorno. Las casillas colapsadas son estado de sesión y no están guardadas por la persistencia SQL existente. El menú Hub guarda energía/realidad/posición básica, pero no incorpora todavía una lista completa de partidas guardadas ni restauración de las casillas caídas. Verifica antes de entregar.


## Corrección de Hub (paquete reparado)
El Hub ahora muestra tres nodos de realidad conectados, clicables y seleccionables con A/D o flechas; ENTER o el botón ABORDAR abre el GameForm original. El bus animado se mueve por la ruta dentro del panel. El mapa de cuadrícula original se conserva y los clics en casillas se limitan a movimientos adyacentes para evitar saltos. La compilación debe verificarse en Visual Studio/Windows.
