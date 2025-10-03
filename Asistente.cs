public class Asistente
{
    // Propiedades

    public string Nombre { get; set; }
    public string Correo { get; set; }
    public string Rut { get; set; }

    // Constructor
    public Asistente(string nombre, string correo, string rut)
    {
        Nombre = nombre;
        Correo = correo;
        Rut = rut;
    }

    // Override ToString()
    public override string ToString()
    {
        return $"Nombre: {Nombre}, Correo: {Correo}, Rut: {Rut}";
    }

}