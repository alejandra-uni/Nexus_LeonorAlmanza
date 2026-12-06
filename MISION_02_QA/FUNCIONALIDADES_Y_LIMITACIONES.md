# Misión 02 — Funcionalidades y limitaciones actuales

## NEXUS: La última realidad

La persona que juega despierta en una estación olvidada, recibe instrucciones de Aurora y viaja entre realidades IRIS para recuperar fragmentos de memoria. Cada misión aporta información para comprender la historia.

### Funcionalidades del videojuego

- Introducción con historia y reconocimiento académico a UNIFRANZ.
- Registro del cadete con nombre y edad.
- Menú para crear nuevas partidas, consultar, reanudar y eliminar guardados.
- Base Aurora y bus de exploración.
- Seis capítulos y distintas realidades; IRIS-07 contiene tres mundos conectados por portales.
- Recursos, frascos de energía, barras de salud, energía y estabilidad.
- Inventario, baterías, escudos, herramientas y disparos.
- Combates con enemigos, algunos a distancia.
- Suelos que colapsan, puentes, laberinto con perspectiva simulada, rescates y reintentos.
- Final narrativo y tratamiento de la partida finalizada.
- Dos modalidades de guardado: **local JSON (portátil)** o **SQL Server (académico)**. Son almacenes separados.

### Controles

| Control | Función |
|---|---|
| WASD / Flechas | Caminar o mover el bus; algunas escenas tienen controles específicos |
| Enter | Interactuar con islas o portales |
| Espacio | Ataque cercano |
| E | Disparo |
| Q | Escudo |
| R | Recuperar energía |
| I | Inventario |
| T | Reparar terreno |
| H | Pedir rescate |
| F5 | Guardar partida |
| Esc | Regresar o rescatarse según escena |
| F10 | Salir del juego |

### Limitaciones y errores conocidos

- La versión portátil **no** escribe en SQL Server; para probar CRUD SQL se debe utilizar el modo académico.
- Los datos guardados en modo local no se transfieren automáticamente a SQL y viceversa.
- Los gráficos son 2D con una perspectiva simulada en el laberinto; no hay motor 3D.
- Algunos caminos pueden quedar aislados al colapsar el terreno; existe mecanismo de rescate, pendiente de pruebas externas en todos los escenarios.
- El ejecutable portátil Windows x64 se compiló correctamente en GitHub Actions; su funcionamiento y guardado fueron comprobados por la desarrolladora. Las pruebas por un evaluador externo siguen pendientes.
- No existe instalador tradicional ni funcionamiento en red local.
- El juego no tiene firma digital comercial.
- La compatibilidad y el guardado en equipos de QA externos no se han verificado todavía.

Los errores encontrados durante QA deben registrarse en la sección **Issues** de GitHub.
