# NEXUS — v1.0.0-rc.1 (candidato sin validar)
Juego individual C# / Windows Forms / SQL Server. Conserva las tres realidades IRIS, cadete, energía, estabilidad, cristales y colapso del terreno. Nueva interfaz isométrica dibujada por código, bus controlable, salud y misiones.

## Instalación
1. Instalar Visual Studio con Desarrollo de escritorio .NET y SDK .NET 8, SQL Server y SSMS.
2. Ejecutar SQL/NEXUS_DATABASE.sql completo en SSMS. No ejecutar el script original archivado: elimina tablas.
3. Editar NexusGame/appsettings.json: cambiar Server por el nombre de instancia que aparece al conectar en SSMS. Autenticación integrada de Windows; no publicar credenciales.
4. Abrir NexusGame/NexusGame.csproj, restaurar NuGet y presionar F5. No se incluye ejecutable compilado.

## Controles
Flechas o WASD para mover bus/personaje, Enter para activar isla, Esc para regresar a estación, F5 para guardar. Estación restaura recursos. Recoger tres cristales por realidad. Evitar anomalías y terreno caído. Crear partidas independientes desde el menú, reanudar o eliminar con confirmación.

## QA
Crear partida A, entrar en IRIS-07, caminar, guardar, cerrar y reanudar; verificar posición, barras y terreno. Crear B, verificar A sigue presente; eliminar B y comprobar A. Probar conexión incorrecta y recuperación. Probar las tres misiones.

## Limitaciones
No compilado ni ejecutado en Windows en esta entrega. Perspectiva isométrica, no 3D real. Las partidas antiguas sin EstadoRC se conservan en SQL pero no aparecen en el nuevo menú. El retorno a una realidad elige una casilla disponible; la reanudación desde SQL conserva la posición exacta. Los mapas originales pueden contener zonas desconectadas. No se ha publicado en GitHub.

## Ecos de IRIS — revisión visual
- Crear cadete con nombre y edad; seleccionar, reanudar o eliminar partidas existentes.
- Base Aurora: selecciona la primera isla y pulsa Enter para activar la misión y recuperar recursos.
- Flechas/WASD: desplazamiento; Enter: activar isla; F5: guardar; Esc: regresar al bus.
- Los capítulos se desbloquean en orden al recoger tres recursos. El informe permite guardar y regresar a la base.
- El terreno colapsado se conserva al guardar dentro del mapa; al abandonar voluntariamente un capítulo incompleto se reconstruye para permitir otra ruta.
- Arte procedural 2D, agua decorativa animada, vegetación, puentes decorativos, portales visuales y barras interpoladas. No incluye física de agua ni motor 3D.
- Pruebas pendientes en Windows: compilación, conexión SQL, completar los tres capítulos, reanudar y eliminar partidas. No se ha publicado en GitHub.

## Revisión aventura
I inventario, R batería, Espacio ataque, Q escudo, Esc rescate. Base con tres zonas. Mapas ampliados a 6x8 conectados. Los resultados incompletos conservan ecos y restauran rutas. Combate por pulsaciones, no IA autónoma. El estado de combate e inventario se guarda en EstadoRC; no requiere migración adicional si RC anterior funciona. Probar en Windows antes de publicar.

## La última realidad — actualización
Ejecutar SQL/NEXUS_DATABASE.sql antes de abrir el proyecto: agrega tres realidades sin borrar las partidas. Seis capítulos, enemigos autónomos, F10 para salir. El final elimina únicamente la partida activa tras vencer al jefe final; las otras partidas permanecen. Guardar con F5. Probar guardado en combate, derrota, reanudación y final. No compilado en Windows en este entorno.

### Revisión dimensional
IRIS-07 tiene tres mapas; Enter en la casilla final (7,5) abre el siguiente tras recuperar tres ecos. IRIS-30 usa perspectiva raycasting y minimapa: A/D gira, W/S avanza. E dispara munición, T repara una casilla caída, H solicita rescate. Los ecos y el terreno se conservan tras rescate; el punto de entrada se recalcula. El inventario adicional se persiste en EstadoRC (JSON). Los códigos SQL existentes se conservan. No se ha compilado en Windows. Recomendado crear partida nueva porque cambió la geometría de mapas.

### Reintento de realidad
Si no quedan casillas vecinas transitables (salvo portal utilizable), se activa el rescate, se reinicia solo la realidad fallida y se guarda en SQL antes de volver al menú. Al reanudar se inicia en Base Aurora. Se conservan inventario y capítulos anteriores; los fragmentos, terreno y frascos del mapa fallido se reinician.
