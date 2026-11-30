# ENGINEERING REVIEW — NEXUS

**ABC: Software Engineering Bootcamp 2026**  
**Jornada 01:** Engineering Review  
**Fecha:** 30 de noviembre de 2026  
**Producto:** NEXUS — versión Windows Forms + SQL Server  
**Responsable:** Leonor Alejandra Almanza Arroyo

---

## Introducción

En esta revisión técnica presento el estado de mi proyecto NEXUS, un videojuego desarrollado en C# con Windows Forms y una propuesta de integración con SQL Server. El objetivo es identificar los conocimientos que apliqué, revisar las operaciones de la base de datos y establecer los recursos de infraestructura que necesitaría para una futura implementación.

El análisis corresponde a la versión que tengo actualmente en la carpeta `NEXUS_WindowsForms_SQL`. Es la última versión que preparé, pero no la considero todavía definitiva. La revisión se basa en el código fuente y en el script SQL; por tanto, cuando una función está escrita pero no se ha comprobado su ejecución, lo indico como una funcionalidad que necesita pruebas.

---

# MISIÓN 01 — Technical Assessment

En mi proyecto identifiqué cinco fragmentos que muestran la aplicación de lógica de programación, arreglos y colecciones, programación orientada a objetos, Windows Forms e integración de C# con SQL Server.

## 1. Lógica de programación: validación del movimiento del jugador

**Archivo:** `NexusGame/UI/GameForm.cs`  
**Método:** `MoveTo(int r, int c)`

```csharp
if(r<0 || r>=6 || c<0 || c>=8) return;
if(Math.Abs(r-playerRow)+Math.Abs(c-playerCol)>1)
{
    AddStory("Movimiento inválido: avanza una casilla por vez.");
    return;
}

int cell=realidad.Mapa[r,c];

if(fallen[r,c])
{
    AddStory("IRIS: el piso de esta casilla colapsó. Ruta perdida.");
    return;
}

if(cell==0)
{
    AddStory("IRIS: zona acuática. Ruta bloqueada.");
    return;
}

int oldRow=playerRow, oldCol=playerCol;
playerRow=r;
playerCol=c;

if(cell==3 && !collected[r,c])
{
    collected[r,c]=true;
    resources++;
    cadete.GastarEnergia(5);
}
else if(cell==4)
{
    cadete.ReducirEstabilidad(5);
}
```

**Explicación:** En este método utilizo condicionales para comprobar que el jugador no salga de los límites del mapa, que avance solamente a una casilla cercana y que no entre en una zona bloqueada o que ya colapsó. También identifico el tipo de casilla para aplicar sus efectos: recoger un recurso o encontrar una anomalía.

**Importancia en NEXUS:** Esta lógica controla la exploración y hace que los movimientos tengan consecuencias dentro del videojuego, porque pueden modificar los recursos, la energía y la estabilidad del cadete.

## 2. Arreglos y colecciones: representación de las realidades

**Archivo:** `NexusGame/Models/Realidad.cs`  
**Elementos:** propiedad `Mapa` y método `Catalogo()`.

```csharp
public int[,] Mapa { get; init; } = new int[6, 8];

public static List<Realidad> Catalogo() => new()
{
    new Realidad {
        Codigo = "IRIS-07",
        Nombre = "Valle de Cristal",
        Mapa = new int[,] {
            {1,1,1,1,0,1,0,0},
            {1,1,3,1,1,1,1,0},
            {1,1,1,3,2,0,0,0},
            {1,0,0,0,3,1,0,0},
            {1,1,1,1,0,0,0,0},
            {1,4,1,1,0,0,0,0}
        }
    }
};
```

**Explicación:** Utilizo una matriz bidimensional de 6 filas por 8 columnas para representar las casillas de una realidad. Además, empleo una colección `List<Realidad>` para almacenar y organizar los objetos que representan los diferentes escenarios del videojuego.

**Importancia en NEXUS:** Las matrices me permiten construir los mapas y diferenciar sus casillas, mientras que la lista facilita organizar las realidades disponibles y acceder a ellas durante la exploración.

También utilizo matrices booleanas como `collected` y `fallen` en `GameForm.cs` para controlar qué recursos ya recogí y qué casillas colapsaron durante la partida.

## 3. Programación orientada a objetos: clase Cadete

**Archivo:** `NexusGame/Models/Cadete.cs`  
**Elemento:** clase `Cadete`.

```csharp
public class Cadete
{
    public int CadeteId { get; set; }
    public string Nombre { get; set; } = "";
    public int Edad { get; set; }

    private int energia = 100;
    private int estabilidad = 100;

    public int Energia
    {
        get => energia;
        set => energia = Math.Clamp(value, 0, 100);
    }

    public int Estabilidad
    {
        get => estabilidad;
        set => estabilidad = Math.Clamp(value, 0, 100);
    }

    public void RecuperarEnergia() => Energia += 20;
    public void GastarEnergia(int cantidad) => Energia -= cantidad;
    public void AumentarEstabilidad(int cantidad) => Estabilidad += cantidad;
    public void ReducirEstabilidad(int cantidad) => Estabilidad -= cantidad;
}
```

**Explicación:** En esta clase represento al personaje principal mediante propiedades y métodos. La energía y la estabilidad se manejan con campos privados y propiedades que limitan sus valores entre 0 y 100. Los métodos permiten recuperar o disminuir estos atributos.

**Importancia en NEXUS:** La clase reúne la información y el comportamiento del cadete en un solo objeto. Así puedo modificar sus atributos desde diferentes partes del juego sin tener que repetir la misma lógica.

## 4. Windows Forms y eventos: registro del cadete

**Archivo:** `NexusGame/UI/RegisterForm.cs`  
**Método:** `StartGame(object? sender, EventArgs e)`  
**Evento:** `start.Click`.

```csharp
start.Click += StartGame;

private void StartGame(object? sender, EventArgs e)
{
    if (string.IsNullOrWhiteSpace(name.Text))
    {
        MessageBox.Show("Escribe el nombre del cadete.", "NEXUS");
        return;
    }

    var cadete = new Cadete(
        name.Text.Trim(),
        (int)age.Value,
        reality.Text,
        (int)energy.Value,
        (int)stability.Value
    );

    var repo = new NexusRepository();
    cadete.CadeteId = repo.CrearCadete(cadete);
    int partidaId = repo.CrearPartida(cadete.CadeteId, cadete.Realidad);

    Hide();
    using var hub = new HubForm(cadete, partidaId);
    hub.ShowDialog();
    Close();
}
```

**Explicación:** En el formulario de registro vinculo el evento `Click` del botón con el método `StartGame`. Cuando el usuario presiona el botón, valido el nombre, creo el objeto `Cadete`, registro sus datos y creo una partida. Después abro el formulario principal del Hub.

**Importancia en NEXUS:** Este evento permite que el usuario interactúe con el videojuego mediante controles gráficos y conecta el registro del cadete con el inicio de una nueva partida.

En los demás formularios también utilizo eventos de botones, teclado y temporizadores para controlar las acciones y la navegación.

## 5. Integración de C# con SQL Server: guardado del estado

**Archivo:** `NexusGame/Data/NexusRepository.cs`  
**Método:** `GuardarEstado(...)`.

```csharp
using var cn = Database.Open();
using var tx = cn.BeginTransaction();

try
{
    using (var cmd = new SqlCommand(@"
        UPDATE dbo.Cadete
        SET Energia = @energia,
            Estabilidad = @estabilidad
        WHERE CadeteId = @cadeteId;", cn, tx))
    {
        cmd.Parameters.AddWithValue("@energia", c.Energia);
        cmd.Parameters.AddWithValue("@estabilidad", c.Estabilidad);
        cmd.Parameters.AddWithValue("@cadeteId", c.CadeteId);
        cmd.ExecuteNonQuery();
    }

    // En el mismo método también se actualizan
    // los datos de la partida, la misión y el inventario.

    tx.Commit();
}
catch
{
    tx.Rollback();
    throw;
}
```

**Explicación:** Utilizo `Microsoft.Data.SqlClient` para conectarme a SQL Server y ejecutar instrucciones SQL desde C#. En el método de guardado inicio una transacción, actualizo los datos del cadete y realizo otras operaciones relacionadas con la partida. Si las operaciones terminan correctamente, confirmo la transacción; si ocurre un error, ejecuto `Rollback()`.

**Importancia en NEXUS:** Esta integración permite almacenar información del jugador y su progreso en una base de datos, en lugar de depender únicamente de los datos que permanecen en memoria mientras el juego está abierto.

### Resultado de mi evaluación técnica

| Conocimiento solicitado | Estado en mi proyecto |
|---|---|
| Lógica de programación | Implementado |
| Arreglos o colecciones | Implementado |
| Programación orientada a objetos | Implementado |
| Formularios y eventos Windows Forms | Implementado en el código |
| Integración de C# con SQL Server | Implementada en el código; conexión y operaciones requieren pruebas de ejecución |

**Mejoras que identifico:** necesito comprobar la compilación y ejecución en Windows, verificar la conexión real con SQL Server y completar la recuperación de partidas. También necesito persistir el estado de las casillas recogidas y derrumbadas para que el mapa pueda restaurarse correctamente.

---

# MISIÓN 02 — Database Assessment

## 2.1. Estructura de la base de datos

En el script `SQL/NEXUS_DATABASE.sql` definí siete tablas para organizar la información del videojuego:

| Tabla | Función dentro de NEXUS |
|---|---|
| `Realidad` | Almacena las realidades disponibles en el videojuego. |
| `Cadete` | Guarda los datos y atributos del jugador. |
| `Partida` | Registra las partidas creadas por cada cadete. |
| `Mision` | Contiene las misiones del videojuego. |
| `ProgresoMision` | Relaciona las partidas con el avance de sus misiones. |
| `Recurso` | Registra los tipos de recursos disponibles. |
| `Inventario` | Almacena los recursos asociados a una partida. |

La estructura utiliza claves primarias y foráneas para relacionar los registros. También incluye restricciones y valores predeterminados para controlar los datos almacenados.

## 2.2. Matriz de operaciones CRUD

La siguiente matriz resume las operaciones que identifiqué en el script SQL y en la capa de acceso a datos `NexusRepository.cs`.

| Tabla | Create | Read | Update | Delete |
|---|---|---|---|---|
| `Realidad` | Sí, mediante el script SQL | Sí, consultas por código | No requerido para el catálogo actual | No requerido |
| `Cadete` | Sí, `CrearCadete()` | Sí, `ObtenerCadetes()` | Sí, mediante `GuardarEstado()` | Pendiente |
| `Partida` | Sí, `CrearPartida()` | Pendiente: falta recuperar partidas guardadas | Sí, mediante `GuardarEstado()` | No requerido actualmente |
| `Mision` | Sí, mediante datos iniciales del script | Sí, consulta de misión en el guardado | Pendiente | No requerido actualmente |
| `ProgresoMision` | Sí, mediante `MERGE` | Pendiente: falta recuperar el progreso guardado | Sí, mediante `MERGE` | No requerido actualmente |
| `Recurso` | Sí, mediante datos iniciales del script | Parcial: el guardado utiliza directamente un identificador de recurso | No requerido para el catálogo actual | No requerido |
| `Inventario` | Sí, mediante `MERGE` | Pendiente: falta recuperar el inventario guardado | Sí, mediante `MERGE` | No requerido actualmente |

## 2.3. Evaluación de guardar y continuar una partida

### Guardar partida

En mi código ya existe una operación de guardado parcial:

- El botón `GUARDAR PARTIDA` llama al método `SaveSafe()`.
- Algunas acciones del juego también ejecutan el guardado.
- El método `GuardarEstado()` actualiza datos del cadete y de la partida.
- Se utiliza una transacción SQL para agrupar las operaciones y evitar que queden aplicadas parcialmente si ocurre un error.
- También se contempla el almacenamiento del progreso de misión y del inventario.

Por lo tanto, considero que el guardado está implementado en el código, pero todavía necesita pruebas completas para confirmar que conserva correctamente todos los datos.

### Continuar partida

La opción de continuar una partida todavía está pendiente. En esta versión puedo crear una partida y mantener su identificador durante la ejecución, pero aún necesito implementar la recuperación completa de los datos guardados cuando se vuelve a abrir el videojuego.

Actualmente identifico estas limitaciones:

1. No tengo implementado un listado de partidas guardadas para que el jugador pueda seleccionar una.
2. Falta consultar la base de datos y reconstruir el objeto del cadete y el estado de la partida.
3. Las matrices `collected` y `fallen` se mantienen en memoria y no se guardan en SQL Server.
4. Falta recuperar el inventario y el progreso de las misiones al continuar.
5. El guardado que se realiza desde el Hub puede enviar valores de posición y recursos en cero, lo que podría sobrescribir información anterior.

## 2.4. Mejoras pendientes de la base de datos

A partir de la revisión, considero prioritario realizar las siguientes mejoras:

- Implementar una consulta para mostrar las partidas guardadas de cada cadete.
- Crear el método para recuperar una partida seleccionada.
- Restaurar la energía, estabilidad, realidad, posición, inventario y progreso de misión.
- Guardar el estado de las casillas recogidas y derrumbadas.
- Corregir el guardado desde el Hub para evitar que reemplace datos válidos por valores en cero.
- Probar las operaciones de creación, consulta y actualización directamente desde la aplicación.
- Incorporar la eliminación de partidas si se habilita una opción para administrar los guardados.

También identifiqué que el script SQL contiene una letra `a` antes del primer comentario (`a/* NEXUS...`). Esa letra debe retirarse para que el archivo comience correctamente con el comentario SQL. Además, el script elimina y vuelve a crear las tablas, por lo que su ejecución nuevamente puede borrar los datos que ya estén almacenados.

---

# MISIÓN 03 — Infrastructure Request

## 3.1. Componentes que necesito implementar en el servidor

Para desplegar NEXUS propongo una arquitectura cliente-servidor. La aplicación Windows Forms se instalaría en los equipos de los usuarios y el servidor virtualizado alojaría la base de datos SQL Server.

En el servidor necesito instalar el motor de base de datos y configurar el acceso de red. La aplicación de escritorio no necesita ejecutarse directamente en el servidor, porque está diseñada para utilizarse desde equipos Windows.

## 3.2. Solicitud preliminar de recursos

| Recurso solicitado | Configuración propuesta |
|---|---|
| Plataforma de virtualización | Proxmox |
| Sistema operativo | Windows Server 2022 |
| vCPU | 2 vCPU |
| Memoria RAM | 4 GB |
| Almacenamiento | 60 GB SSD |
| Motor de base de datos | Microsoft SQL Server Express 2022 |
| Herramienta de administración | SQL Server Management Studio (SSMS) |
| Aplicación cliente | NEXUS desarrollado en C# Windows Forms |
| Runtime del cliente | .NET Desktop Runtime correspondiente al framework del proyecto |

La versión del motor SQL Server indicada es mi propuesta para el despliegue; el código utiliza `Microsoft.Data.SqlClient`, pero la versión exacta del servidor debe confirmarse en el entorno donde se instale.

## 3.3. Conexión de los usuarios

Los usuarios ejecutarían NEXUS desde sus equipos Windows. La aplicación se conectaría al servidor de base de datos mediante la red local, utilizando TCP/IP y una cadena de conexión configurada para el servidor institucional.

La conexión actual de desarrollo utiliza un nombre de equipo específico y autenticación integrada de Windows. Para una implementación en Proxmox necesitaría adaptar esa configuración al nombre o dirección del servidor y establecer credenciales y permisos adecuados.

También sería necesario configurar el firewall para permitir únicamente las conexiones autorizadas al motor SQL Server y evitar exponer la base de datos a redes que no correspondan.

## 3.4. Justificación de los recursos

Solicito inicialmente 2 vCPU, 4 GB de RAM y 60 GB de almacenamiento porque NEXUS es un proyecto académico de escritorio, con una base de datos pequeña y siete tablas principales. Esta configuración representa una propuesta inicial para pruebas y uso con pocos usuarios.

El almacenamiento permitiría alojar el sistema operativo, SQL Server y la base de datos, además de reservar espacio para copias de seguridad. Si aumenta la cantidad de usuarios o el volumen de información, sería necesario revisar y ampliar los recursos.

La asignación definitiva queda sujeta a la evaluación y autorización del docente y del administrador de infraestructura.

---

# Conclusión general

Con esta revisión pude identificar que mi proyecto NEXUS ya cuenta con una estructura organizada en C# y Windows Forms, con clases para representar al cadete y las realidades, matrices para construir los mapas, eventos para controlar la interacción del usuario y una capa de acceso a datos para trabajar con SQL Server.

En la parte de base de datos definí siete tablas relacionadas para almacenar cadetes, partidas, realidades, misiones, progreso e inventario. El código contempla el registro de cadetes y partidas, además de operaciones para guardar parte del estado del juego. Sin embargo, todavía necesito completar la recuperación de partidas y la persistencia de todos los elementos del mapa.

Como siguiente etapa de desarrollo, mi prioridad será verificar la conexión con SQL Server, probar el guardado desde la aplicación y completar la función de continuar una partida. Para una futura implementación, propongo utilizar una máquina virtual en Proxmox con Windows Server y SQL Server Express, con recursos iniciales adecuados para un entorno académico pequeño.

Esta evaluación me permite reconocer los avances que ya tiene NEXUS y establecer de manera concreta los aspectos técnicos que debo mejorar antes de considerarlo listo para una implementación más amplia.

---

## Evidencias técnicas del proyecto

La revisión se apoya en los siguientes archivos de mi proyecto:

| Evidencia | Archivo |
|---|---|
| Lógica de movimiento y exploración | `NexusGame/UI/GameForm.cs` |
| Matrices y catálogo de realidades | `NexusGame/Models/Realidad.cs` |
| Clase y atributos del cadete | `NexusGame/Models/Cadete.cs` |
| Registro y eventos de Windows Forms | `NexusGame/UI/RegisterForm.cs` |
| Conexión y operaciones con SQL Server | `NexusGame/Data/Database.cs` y `NexusGame/Data/NexusRepository.cs` |
| Estructura de tablas y relaciones | `SQL/NEXUS_DATABASE.sql` |
| Configuración de conexión | `NexusGame/appsettings.json` |

**Alcance de la evidencia:** este documento presenta una revisión del código y del script SQL de la versión analizada. La compilación, la conexión real con SQL Server y las pruebas de guardado y recuperación deben confirmarse mediante la ejecución del proyecto en el equipo de desarrollo.
