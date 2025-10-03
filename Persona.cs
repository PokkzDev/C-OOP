public class Persona
{
    public int ANacimiento { get; set; }
    public string Nombre { get; set; }
    public string Correo { get; set; }

    public Persona()
    {
        Console.WriteLine("Soy el constructor.");
        Console.WriteLine("Hice un objeto Persona.");
        Nombre = "Sin nombre.";
        ANacimiento = 0;
        Correo = "Sin correo asignado";
    }
    public Persona(string nombre, string correo, int anacimiento)
    {
        Nombre = nombre;
        Correo = correo;
        ANacimiento = anacimiento;
    }

    private int CalcularEdad()
    {
        return DateTime.Now.Year - ANacimiento;
    }

    public override string ToString()
    {
        return "Nombre: " + Nombre + "\nCorreo: " + Correo + "\nAño nacimiento: " +
        ANacimiento + "\nEdad: "+CalcularEdad();
    }
}