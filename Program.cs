List<Jugador> jugadores = new List<Jugador>();
List<Asistente> asistentes = new List<Asistente>();
int op = -1;
do
{
    op = Menu();
    switch (op)
    {
        case 1:
            AgregarJugador();
            break;
        case 2:
            EditarJugador();
            break;
        case 3:
            EliminarJugador();
            break;
        case 4:
            ImprimirJugador();
            break;
        case 5:
            ImprimirJugadores();
            break;
        case 6:
            MostrarAsistentes();
            break;
        case 7:
            AgregarAsistente();
            break;
        case 8:
            EditarAsistente();
            break;
        case 9:
            EliminarAsistente();
            break;
        case 0:
            System.Console.WriteLine("¡Gracias!");
            break;
        default:
            System.Console.WriteLine("Debe seleccionar una opcion valida");
            break;

    }
} while (op != 0);

void ImprimirJugadores()
{
    foreach (Jugador jugador in jugadores)
    {
        System.Console.WriteLine(jugador);
        System.Console.WriteLine();
    }
}

void ImprimirJugador()
{
    System.Console.WriteLine("Ingrese nombre del jugador a buscar: ");
    string nombre = Console.ReadLine();
    Jugador j = BuscarJugador(nombre);
    if (j != null)
    {
        System.Console.WriteLine(j);
    }
    else
    {
        System.Console.WriteLine("Jugador no encontrado.");
    }
}

void EliminarJugador()
{
    System.Console.WriteLine("Ingrese nombre del jugador a eliminar: ");
    string nombre = Console.ReadLine();
    Jugador j = BuscarJugador(nombre);
    if (j != null)
    {
        jugadores.Remove(j);
        System.Console.WriteLine("Jugador eliminado exitosamente.");
        System.Console.WriteLine("Existen " + jugadores.Count + " jugadores.");
    }
    else
    {
        System.Console.WriteLine("Jugador no encontrado. No se hicieron cambios.");
    }
}

void AgregarJugador()
{
    System.Console.WriteLine("Ingrese nombre: ");
    string nombre= Console.ReadLine();
    if (BuscarJugador(nombre) == null)
    {
        System.Console.WriteLine("Ingrese correo: ");
        string correo = Console.ReadLine();
        int anacimiento = LeerNumero("Ingrese año de nacimiento: ");
        System.Console.WriteLine("Ingrese Nick: ");
        string nick = Console.ReadLine();
        System.Console.WriteLine("Ingrese plataforma: ");
        string plataforma = Console.ReadLine();
        Jugador j = new Jugador(nombre, correo, anacimiento, nick, plataforma);
        jugadores.Add(j);
        System.Console.WriteLine("Jugador guardado exitosamente.");
        System.Console.WriteLine("Existen " + jugadores.Count + " jugadores.");
    }
    else
    {
        System.Console.WriteLine("El jugador ya existe. No se hicieron cambios");
    }
}

void EditarJugador()
{
    System.Console.WriteLine("Ingrese nombre del jugador a editar: ");
    string nombre = Console.ReadLine();
    Jugador j = BuscarJugador(nombre);
    if (j != null)
    {
        System.Console.WriteLine("Menu de edicion");
        System.Console.WriteLine("1. Correo");
        System.Console.WriteLine("2. Año de nacimiento");
        System.Console.WriteLine("3. Nick");
        System.Console.WriteLine("4. Plataforma");
        System.Console.WriteLine("0. Salir");
        int op = LeerNumero("Seleccione una opcion: ");
        if (op == 1)
        {
            System.Console.WriteLine("Su correo es: " + j.Correo);
            System.Console.WriteLine("Ingrese nuevo correo: ");
            j.Correo = Console.ReadLine();
            System.Console.WriteLine("Correo modificado exitosamente.");
        }
        else if (op == 2)
        {
            System.Console.WriteLine("Su año de nacimiento es: " + j.ANacimiento);
            int anacimiento = LeerNumero("Ingrese nuevo año de nacimiento: ");
            j.ANacimiento = anacimiento;
            System.Console.WriteLine("Año de nacimiento modificado exitosamente.");
        }
        else if (op == 3)
        {
            System.Console.WriteLine("Su nick es: " + j.Nick);
            System.Console.WriteLine("Ingrese nuevo nick: ");
            j.Nick = Console.ReadLine();
            System.Console.WriteLine("Nick modificado exitosamente.");
        }
        else if (op == 4)
        {
            System.Console.WriteLine("Su plataforma es: " + j.Plataforma);
            System.Console.WriteLine("Ingrese nueva plataforma: ");
            j.Plataforma = Console.ReadLine();
            System.Console.WriteLine("Plataforma modificado exitosamente.");
        }
        else
        {
            System.Console.WriteLine("Debe elegir una opción válida. No se hicieron cambios.");
        }
    }
    else
    {
        System.Console.WriteLine("Jugador no encontrado.");
    }
}

Jugador BuscarJugador(string nombre)
{
    foreach (Jugador jugador in jugadores)
    {
        if (jugador.Nombre == nombre)
        {
            return jugador;
        }
    }
    return null;
}

Asistente BuscarAsistente(string nombre)
{
    foreach (Asistente asistente in asistentes)
    {
        if (asistente.Nombre == nombre)
        {
            return asistente;
        }
    }
    return null;
}
void MostrarAsistentes()
{
    if (asistentes.Count == 0)
    {
        System.Console.WriteLine("No hay asistentes registrados.");
    }
    else
    {
        System.Console.WriteLine("Lista de asistentes:");
        foreach (Asistente asistente in asistentes)
        {
            System.Console.WriteLine(asistente);
            System.Console.WriteLine();
        }
    }
}

void AgregarAsistente()
{
    System.Console.WriteLine("Ingrese nombre: ");
    string nombre = Console.ReadLine();
    if (BuscarAsistente(nombre) == null)
    {
        System.Console.WriteLine("Ingrese correo: ");
        string correo = Console.ReadLine();
        System.Console.WriteLine("Ingrese Rut: ");
        string rut = Console.ReadLine();
        Asistente a = new Asistente(nombre, correo, rut);
        asistentes.Add(a);
        System.Console.WriteLine("Asistente guardado exitosamente.");
        System.Console.WriteLine("Existen " + asistentes.Count + " asistentes.");
    }
    else
    {
        System.Console.WriteLine("El asistente ya existe. No se hicieron cambios");
    }
}

void EditarAsistente()
{
    System.Console.WriteLine("Ingrese nombre del asistente a editar: ");
    string nombre = Console.ReadLine();
    Asistente a = BuscarAsistente(nombre);
    if (a != null)
    {
        System.Console.WriteLine("Menu de edicion");
        System.Console.WriteLine("1. Correo");
        System.Console.WriteLine("2. Rut");
        System.Console.WriteLine("0. Salir");
        int op = LeerNumero("Seleccione una opcion: ");
        if (op == 1)
        {
            System.Console.WriteLine("Su correo es: " + a.Correo);
            System.Console.WriteLine("Ingrese nuevo correo: ");
            a.Correo = Console.ReadLine();
            System.Console.WriteLine("Correo modificado exitosamente.");
        }
        else if (op == 2)
        {
            System.Console.WriteLine("Su Rut es: " + a.Rut);
            System.Console.WriteLine("Ingrese nuevo Rut: ");
            a.Rut = Console.ReadLine();
            System.Console.WriteLine("Rut modificado exitosamente.");
        }
        else
        {
            System.Console.WriteLine("Debe elegir una opción válida. No se hicieron cambios.");
        }
    }
    else
    {
        System.Console.WriteLine("Asistente no encontrado.");
    }
}

void EliminarAsistente()
{
    System.Console.WriteLine("Ingrese nombre del asistente a eliminar: ");
    string nombre = Console.ReadLine();
    Asistente a = BuscarAsistente(nombre);
    if (a != null)
    {
        asistentes.Remove(a);
        System.Console.WriteLine("Asistente eliminado exitosamente.");
        System.Console.WriteLine("Existen " + asistentes.Count + " asistentes.");
    }
    else
    {
        System.Console.WriteLine("Asistente no encontrado. No se hicieron cambios.");
    }
}



int Menu()
{
    System.Console.WriteLine("CRUD Jugador");
    System.Console.WriteLine("1. Agregar jugador");
    System.Console.WriteLine("2. Editar jugador");
    System.Console.WriteLine("3. Eliminar jugador");
    System.Console.WriteLine("4. Mostrar un jugador");
    System.Console.WriteLine("5. Mostrar todos los jugadores");
    System.Console.WriteLine("6. Mostrar todos los asistentes");
    System.Console.WriteLine("7. Agregar asistente");
    System.Console.WriteLine("8. Editar asistente");
    System.Console.WriteLine("9. Eliminar asistente");
    System.Console.WriteLine("0. Salir");
    int op = LeerNumero("Seleccione una opcion: ");
    return op;
}

int LeerNumero(string v)
{
    while (true)
    {
        try
        {
            System.Console.WriteLine(v);
                return int.Parse(Console.ReadLine());
        }
        catch (SystemException e)
        {
            Console.WriteLine("Debe ingresar un numero. " + e.Message);
        }
    }
}