using TableroXP.Utils;

namespace TableroXP.Modelos;

public class Personaje
{
    public string ClaveFormateada { get; private set; }
    private int _clave;
    private static int _índiceClave = 0; //Lo hago static para que se comparta por todos, si no, siempre sería 0

    public string Nombre { get; init; }

    public decimal Xp { get; private set; }

    public bool Plus { get; private set; }

    public Personaje(string nombre, decimal xp, bool tienePlus)
    {
        _clave = ++_índiceClave;
        Nombre = nombre;
        Xp = xp;
        Plus = tienePlus;
        FormarClave();
    }

    private void FormarClave()
    {
        ClaveFormateada = $"{Nombre.Substring(0,2).ToUpper()}{_clave:D2}"; //Tendriamos las dos iniciales del nombre + el id auto incremental
    }

    public void GanarXpPersonaje(decimal xp)
    {
        if (Plus)
        {
            Xp += xp * 1.1m; // aplicamos el 10% de descuento
        }
        else
        {
            Xp += xp;
        }
    }

    public void GastarXpPersonaje(decimal xp)
    {
        Xp -= xp;
        if (Xp < 0)
            Xp = 0; //Para no tener números negativos
    }
    
    public override string ToString() => $"Clave: {ClaveFormateada} - Personaje: {Nombre} - Plus: {((Plus) ? "SÍ" : "NO")} - XP: {Formateador.FormatearXp(Xp)}";

}