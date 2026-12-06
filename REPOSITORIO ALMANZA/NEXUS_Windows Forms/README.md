# NEXUS — La última realidad · Release Candidate RC1

**Software Engineering Bootcamp 2026** · C# · Windows Forms · SQL Server · UNIFRANZ

## 1. Descripción

NEXUS es un videojuego individual de exploración de realidades. Un cadete recorre islas y mapas de la red IRIS para recuperar fragmentos de memoria y descubrir la verdad detrás de la Base Aurora. Incluye controles de teclado, misiones, recursos, combate, portales, rescate, inventario y desenlace narrativo.

**Alcance visual:** gráficos generados por código en Windows Forms, mapas isométricos y una perspectiva 3D simulada para el laberinto. No utiliza un motor gráfico 3D.

## 2. Requisitos y ejecución (Windows)

- Visual Studio 2022 o posterior, con **Desarrollo de escritorio de .NET**.
- SDK y runtime **.NET 8** para Windows.
- SQL Server (Express o Developer) y SQL Server Management Studio (SSMS).
- Acceso a NuGet para restaurar el paquete `Microsoft.Data.SqlClient` (5.2.2).

### Pasos

1. Descarga el repositorio o la Release y localiza esta carpeta: `REPOSITORIO ALMANZA/NEXUS_Windows Forms`.
2. Abre SSMS y conéctate a tu instancia local de SQL Server.
3. Abre `SQL/NEXUS_DATABASE.sql` en SSMS, **revísalo** y ejecútalo. Crea la base `NexusDB` si no existe y prepara tablas/datos. Si tienes una base anterior, haz copia de seguridad antes de modificarla.
4. Abre `NexusGame/appsettings.json` y sustituye únicamente el valor de servidor/instancia por el que usas en SSMS. Se utiliza autenticación integrada de Windows; no publiques contraseñas reales.
5. Abre `NexusGame/NexusGame.csproj` en Visual Studio, restaura paquetes NuGet y ejecuta con **F5** (o Compilar > Compilar solución y luego Iniciar).
6. Se abrirá la introducción. Selecciona **Iniciar sistema**, crea una partida y visita la Base Aurora para comenzar.

**Importante:** no hay instalador verificado ni un ejecutable autónomo publicado como parte de esta RC. El método de entrega es compilar desde el código fuente. No se necesita ejecutar archivos de `bin` ni `obj` del repositorio: Visual Studio los genera.

## 3. Funciones disponibles para QA

- Crear cadete y partida nueva con nombre y edad.
- Consultar, reanudar y eliminar partidas con confirmación.
- Guardar progreso en SQL Server: recursos, ubicación, misiones e inventario.
- Explorar las realidades IRIS y cruzar portales; IRIS-07 tiene tres mundos.
- Recuperar ecos, usar recursos, inventario, herramientas y combates.
- Sistema de rescate y reintento de realidad fallida.
- Cierre del juego con guardado opcional y final de la historia.

## 4. Controles

| Tecla | Acción |
| --- | --- |
| WASD / Flechas | Mover bus/cadete; en laberinto A/D gira y W/S avanza |
| Enter | Entrar en isla, usar portal o interactuar |
| Espacio | Atacar con espada en combate |
| E | Disparar |
| Q | Utilizar escudo |
| R | Consumir batería para recuperar energía |
| I | Abrir inventario |
| T | Reparar terreno si hay herramientas |
| H | Solicitar rescate |
| F5 | Guardar partida en SQL Server |
| Esc | Volver o solicitar rescate según la escena |
| F10 | Salir del videojuego |

## 5. Prueba mínima recomendada (sin cuentas reales)

Usa perfiles ficticios como **CadeteQA1 (20 años)** y **CadeteQA2 (21 años)**; se crean desde el menú, no son usuarios de SQL Server ni contraseñas.

1. Crea CadeteQA1, recorre IRIS-07 y recoge un fragmento.
2. Presiona F5. Cierra completamente el juego y vuelve a abrirlo.
3. Reanuda CadeteQA1 y verifica posición, recursos y progreso.
4. Crea CadeteQA2 y comprueba que ambas partidas aparecen.
5. Elimina CadeteQA2 y verifica que CadeteQA1 sigue disponible.
6. Queda atrapado por colapso de terreno: comprueba el informe de derrota, regreso a Aurora y reintento solamente de la realidad fallida.
7. Comprueba que otra persona puede completar estos pasos usando únicamente este README.

**Resultados:** anota fecha, equipo, acción, resultado esperado, resultado observado y evidencia en `QA/PRUEBAS_RC1.md`.

## 6. Limitaciones y seguimiento

- Instalar, compilar, conectarse a SQL Server y reanudar partida en **otra computadora** aún requiere una prueba independiente documentada.
- Algunas rutas de terreno colapsable pueden quedar bloqueadas; verificar la detección y reintento en todos los mundos.
- Gráficos 2D y 3D simulado: no hay física 3D realista ni multijugador.
- La opción de ejecución en red local y el instalador conectado a GitHub no están implementados.
- Los problemas pendientes se registran en la sección **Issues** del repositorio.

## 7. Estructura del proyecto

```text
NEXUS_Windows Forms/
├── NexusGame/
│   ├── NexusGame.csproj
│   ├── Program.cs
│   ├── appsettings.json
│   ├── Data/
│   ├── Models/
│   └── UI/
├── SQL/
│   └── NEXUS_DATABASE.sql
├── QA/
│   └── PRUEBAS_RC1.md
└── README.md
```

## 8. Autoría

Leonor Alejandra Almanza Arroyo · UNIFRANZ — Universidad Franz Tamayo · Cochabamba, Bolivia.

**Versión:** `v1.0.0-rc.1` — candidata para evaluación QA, no lanzamiento final certificado.
