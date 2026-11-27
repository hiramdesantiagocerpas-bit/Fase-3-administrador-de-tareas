using System;
using System.Collections.Generic;
using System.Globalization;

List<Tarea> tareas = new List<Tarea>();

string opcion = "";

// Menú principal del Administrador de Tareas
while (opcion != "6")
{
    opcion = MostrarMenu();

    switch (opcion)
    {
        case "1":
            AgregarTarea(tareas);
            break;

        case "2":
            VerTareas(tareas);
            break;

        case "3":
            CambiarEstado(tareas);
            break;

        case "4":
            BuscarPorID(tareas);
            break;

        case "5":
            BuscarPorPalabra(tareas);
            break;

        case "6":
            Console.WriteLine("Has seleccionado Salir. ¡Hasta pronto!");
            break;

        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
}

// Muestra el menú principal y devuelve la opción seleccionada.
// Parámetros: ninguno.
// Retorno: una cadena con la opción elegida por el usuario.
static string MostrarMenu()
{
    DateTime fechaActual = DateTime.Now;

    Console.WriteLine("=================================");
    Console.WriteLine("   ADMINISTRADOR DE TAREAS (ALUMNO)");
    Console.WriteLine("=================================");
    Console.WriteLine("Fecha: " + fechaActual.ToString("dd/MM/yyyy"));
    Console.WriteLine("=================================");
    Console.WriteLine("1. Agregar Tarea");
    Console.WriteLine("2. Ver Tareas");
    Console.WriteLine("3. Cambiar Estado");
    Console.WriteLine("4. Buscar Tarea por ID");
    Console.WriteLine("5. Buscar por Palabra Clave");
    Console.WriteLine("6. Salir");
    Console.Write("Ingrese una opción: ");

    return Console.ReadLine() ?? "";
}

// Agrega una nueva tarea a la lista.
// Parámetros: recibe la lista de tareas.
// Retorno: ninguno.
static void AgregarTarea(List<Tarea> tareas)
{
    Console.WriteLine("==== AGREGAR TAREA ====");

    Console.Write("Título de la tarea: ");
    string titulo = Console.ReadLine() ?? "";

    Console.Write("Materia: ");
    string materia = Console.ReadLine() ?? "";

    Console.Write("Descripción de la tarea: ");
    string descripcion = Console.ReadLine() ?? "";

    // Solicita una fecha válida.
    DateTime fechaEntrega = LeerFecha();

    // Genera un ID para la nueva tarea.
    int id = 1;

    foreach (Tarea tarea in tareas)
    {
        if (tarea.Id >= id)
        {
            id = tarea.Id + 1;
        }
    }

    Tarea nuevaTarea = new Tarea(
        id, titulo, materia, descripcion, fechaEntrega);

    tareas.Add(nuevaTarea);

    Console.WriteLine("Tarea agregada con éxito :)");
    Console.WriteLine("ID de la tarea: " + id);
}

// Solicita y valida una fecha de entrega.
// Parámetros: ninguno.
// Retorno: devuelve una fecha válida de tipo DateTime.
static DateTime LeerFecha()
{
    // CORREGIDO: la variable inicia con un valor.
    DateTime fechaEntrega = DateTime.MinValue;

    bool fechaValida = false;

    do
    {
        Console.Write("Fecha de entrega (dd/MM/yyyy): ");
        string entrada = Console.ReadLine() ?? "";

        try
        {
            fechaEntrega = DateTime.ParseExact(
                entrada,
                "dd/MM/yyyy",
                CultureInfo.InvariantCulture);

            fechaValida = true;
        }
        catch (FormatException)
        {
            Console.WriteLine(
                "Fecha incorrecta. Utiliza el formato dd/MM/yyyy.");
        }

    } while (!fechaValida);

    return fechaEntrega;
}

// Muestra todas las tareas registradas.
// Parámetros: recibe la lista de tareas.
// Retorno: ninguno.
static void VerTareas(List<Tarea> tareas)
{
    Console.WriteLine("==== VER TAREAS ====");

    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas registradas.");
    }

    foreach (Tarea tarea in tareas)
    {
        MostrarTarea(tarea);

        if (tarea.Estado != "ENTREGADO")
        {
            Console.WriteLine(
                ObtenerRecordatorio(tarea.FechaEntrega));
        }

        Console.WriteLine("---------------------------------");
    }

    Console.WriteLine("Presiona Enter para volver al menú.");
    Console.ReadLine();
}

// Muestra los detalles de una tarea.
// Parámetros: recibe un objeto de tipo Tarea.
// Retorno: ninguno.
static void MostrarTarea(Tarea tarea)
{
    Console.WriteLine("ID: " + tarea.Id);
    Console.WriteLine("Título: " + tarea.Titulo);
    Console.WriteLine("Materia: " + tarea.Materia);
    Console.WriteLine("Descripción: " + tarea.Descripcion);
    Console.WriteLine("Fecha de entrega: " +
        tarea.FechaEntrega.ToString("dd/MM/yyyy"));
    Console.WriteLine("Estado: " + tarea.Estado);
}

// Busca una tarea utilizando su ID.
// Parámetros: recibe la lista de tareas y el ID que se desea buscar.
// Retorno: devuelve la tarea encontrada o null si no existe.
static Tarea? BuscarTarea(List<Tarea> tareas, int id)
{
    foreach (Tarea tarea in tareas)
    {
        if (tarea.Id == id)
        {
            return tarea;
        }
    }

    return null;
}

// Busca y muestra una tarea por su ID.
// Parámetros: recibe la lista de tareas.
// Retorno: ninguno.
static void BuscarPorID(List<Tarea> tareas)
{
    Console.WriteLine("==== BUSCAR TAREA POR ID ====");

    int id = LeerEntero("Ingresa el ID de la tarea: ");

    Tarea? tareaEncontrada = BuscarTarea(tareas, id);

    if (tareaEncontrada != null)
    {
        MostrarTarea(tareaEncontrada);

        if (tareaEncontrada.Estado != "ENTREGADO")
        {
            Console.WriteLine(
                ObtenerRecordatorio(tareaEncontrada.FechaEntrega));
        }
    }
    else
    {
        Console.WriteLine("No se encontró una tarea con ese ID.");
    }

    Console.WriteLine("Presiona Enter para volver al menú.");
    Console.ReadLine();
}

// Busca tareas que contengan una palabra en su descripción.
// Parámetros: recibe la lista de tareas.
// Retorno: ninguno.
static void BuscarPorPalabra(List<Tarea> tareas)
{
    Console.WriteLine("==== BUSCAR POR PALABRA CLAVE ====");

    Console.Write("Ingresa una palabra clave: ");
    string palabra = Console.ReadLine() ?? "";

    bool encontrada = false;

    if (string.IsNullOrWhiteSpace(palabra))
    {
        Console.WriteLine("Debes ingresar una palabra clave.");
        return;
    }

    foreach (Tarea tarea in tareas)
    {
        if (tarea.Descripcion.Contains(
            palabra, StringComparison.OrdinalIgnoreCase))
        {
            MostrarTarea(tarea);

            if (tarea.Estado != "ENTREGADO")
            {
                Console.WriteLine(
                    ObtenerRecordatorio(tarea.FechaEntrega));
            }

            Console.WriteLine("---------------------------------");
            encontrada = true;
        }
    }

    if (!encontrada)
    {
        Console.WriteLine(
            "No se encontraron tareas con esa palabra.");
    }

    Console.WriteLine("Presiona Enter para volver al menú.");
    Console.ReadLine();
}

// Calcula los días restantes para la entrega de una tarea.
// Parámetros: recibe la fecha de entrega.
// Retorno: devuelve un mensaje con el recordatorio correspondiente.
static string ObtenerRecordatorio(DateTime fechaEntrega)
{
    DateTime fechaActual = DateTime.Now.Date;

    int diasRestantes =
        (fechaEntrega.Date - fechaActual).Days;

    if (diasRestantes < 0)
    {
        return "⚠️ Tarea atrasada";
    }

    if (diasRestantes == 0)
    {
        return "🔴 Entrega hoy";
    }

    if (diasRestantes == 1)
    {
        return "🟠 Entrega mañana";
    }

    if (diasRestantes >= 2 && diasRestantes <= 6)
    {
        return "🟡 Entrega en " + diasRestantes + " días";
    }

    if (diasRestantes == 7)
    {
        return "🟢 Entrega en una semana";
    }

    return "";
}

// Permite cambiar el estado de una tarea.
// Parámetros: recibe la lista de tareas.
// Retorno: ninguno.
static void CambiarEstado(List<Tarea> tareas)
{
    Console.WriteLine("==== CAMBIAR ESTADO ====");

    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas registradas.");
        return;
    }

    foreach (Tarea tarea in tareas)
    {
        Console.WriteLine(tarea.Id + ". " + tarea.Titulo);
        Console.WriteLine("   Materia: " + tarea.Materia);
        Console.WriteLine("   Fecha de entrega: " +
            tarea.FechaEntrega.ToString("dd/MM/yyyy"));
        Console.WriteLine("   Estado: " + tarea.Estado);
        Console.WriteLine("---------------------------------");
    }

    int id = LeerEntero("Selecciona el ID de una tarea: ");

    // Busca la tarea utilizando el método BuscarTarea.
    Tarea? tareaSeleccionada = BuscarTarea(tareas, id);

    if (tareaSeleccionada == null)
    {
        Console.WriteLine("No se encontró esa tarea.");
        return;
    }

    Console.WriteLine("==== NUEVO ESTADO ====");
    Console.WriteLine("1. PENDIENTE");
    Console.WriteLine("2. ENTREGADO");
    Console.WriteLine("3. SIN ENTREGAR");

    Console.Write("Selecciona un estado: ");
    string nuevoEstado = Console.ReadLine() ?? "";

    // Actualiza el estado de la tarea.
    switch (nuevoEstado)
    {
        case "1":
            tareaSeleccionada.Estado = "PENDIENTE";
            break;

        case "2":
            tareaSeleccionada.Estado = "ENTREGADO";
            break;

        case "3":
            tareaSeleccionada.Estado = "SIN ENTREGAR";
            break;

        default:
            Console.WriteLine("Estado no válido.");
            return;
    }

    Console.WriteLine("Estado actualizado correctamente :)");
}

// Solicita un número entero y controla entradas incorrectas.
// Parámetros: recibe el mensaje que se mostrará al usuario.
// Retorno: devuelve el número entero ingresado.
static int LeerEntero(string mensaje)
{
    // CORREGIDO: la variable inicia con un valor.
    int numero = 0;

    bool entradaValida = false;

    do
    {
        Console.Write(mensaje);
        string entrada = Console.ReadLine() ?? "";

        try
        {
            numero = int.Parse(entrada);
            entradaValida = true;
        }
        catch (FormatException)
        {
            Console.WriteLine("Debes ingresar un número válido.");
        }
        catch (OverflowException)
        {
            Console.WriteLine("El número ingresado es demasiado grande.");
        }

    } while (!entradaValida);

    return numero;
}

// Clase que contiene la información de cada tarea.
public class Tarea
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public string Materia { get; set; } = "";
    public string Descripcion { get; set; } = "";
    public DateTime FechaEntrega { get; set; }

    // Estado inicial de la tarea.
    public string Estado { get; set; } = "PENDIENTE";

    // Constructor que recibe los datos para crear una tarea.
    public Tarea(int id, string titulo, string materia,
        string descripcion, DateTime fechaEntrega)
    {
        Id = id;
        Titulo = titulo;
        Materia = materia;
        Descripcion = descripcion;
        FechaEntrega = fechaEntrega;
    }
}
