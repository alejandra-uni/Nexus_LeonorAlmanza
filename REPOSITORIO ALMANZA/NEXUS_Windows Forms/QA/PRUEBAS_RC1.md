# Plan de pruebas RC1 — NEXUS

**Fecha prevista:** 06/12/2026 · **Estado:** pendientes de verificación externa.

Los casos siguientes son instrucciones de prueba, **no resultados aprobados**. Para cada caso anotar quién prueba, fecha, equipo, versión SQL Server, captura y resultado real.

| ID | Escenario / pasos | Resultado esperado | Resultado real | Estado |
| --- | --- | --- | --- | --- |
| QA-01 | En otra PC Windows, instalar dependencias y ejecutar `NexusGame.csproj` | Abre intro y menú sin errores | No registrado | Pendiente |
| QA-02 | Configurar instancia SQL y ejecutar `SQL/NEXUS_DATABASE.sql` | Crea/reutiliza `NexusDB`, acceso sin error | No registrado | Pendiente |
| QA-03 | Crear cadete ficticio `CadeteQA1`, 20 años | Partida aparece en la lista | No registrado | Pendiente |
| QA-04 | Recolectar fragmento, guardar F5, cerrar y abrir de nuevo | Reanudar preserva ubicación y recursos | No registrado | Pendiente |
| QA-05 | Crear segunda partida `CadeteQA2` | Las dos partidas siguen visibles | No registrado | Pendiente |
| QA-06 | Eliminar `CadeteQA2` y confirmar | Desaparece solo esa partida | No registrado | Pendiente |
| QA-07 | En IRIS-07 recoger recursos y cruzar sus portales | Accede a tres mundos de la dimensión | No registrado | Pendiente |
| QA-08 | Quedar sin rutas por colapso y activar rescate | Reinicia solo mundo fallido; preserva progreso anterior | No registrado | Pendiente |
| QA-09 | Recibir daño en combate; utilizar escudo/arma | Salud, barras y recursos cambian coherentemente | No registrado | Pendiente |
| QA-10 | Completar historia y salida final | Final y tratamiento de partida activa según diseño | No registrado | Pendiente |
| QA-11 | Pulsar F10 o cerrar ventana | Sale sin excepción; pregunta por guardado cuando procede | No registrado | Pendiente |

## Datos de prueba

- CadeteQA1 (20 años) y CadeteQA2 (21 años): **perfiles del videojuego**, no credenciales de base de datos.
- SQL Server: usar **autenticación integrada Windows** y una instancia local de pruebas.
- Nunca registrar contraseñas, cadenas de conexión privadas ni datos reales.

## Registro de resultados

Para cada caso registrar: ID, fecha, probador, PC, resultado **Aprobado / Fallido / Bloqueado**, pasos de reproducción y evidencia. Crear un Issue al detectar un defecto nuevo. No marcar un caso como aprobado sin ejecutarlo.

## Limitaciones conocidas

- La representación gráfica es procedural y el laberinto utiliza perspectiva 3D simulada.
- La prueba de instalación por otra persona sigue pendiente.
- Revisar rutas colapsables y rescates en todas las dimensiones.
- No hay instalador ni ejecución en red local certificados.
