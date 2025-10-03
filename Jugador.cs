public class Jugador : Persona
{
    public string Nick { get; set; }
    public string Plataforma { get; set; }
    public Jugador()
    {
    }

    public Jugador(string nombre, string correo,
    int anacimiento, string nick, string plataforma) : base(nombre, correo, anacimiento)
    {
        Nick = nick;
        Plataforma = plataforma;
    }

    public override string ToString()
    {
        return base.ToString() + "\nNick: " + Nick + "\nPlataforma: " + Plataforma;
    }
    
}