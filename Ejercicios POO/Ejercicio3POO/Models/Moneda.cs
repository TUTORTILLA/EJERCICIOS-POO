namespace Ejercicio3POO.Models;
using static System.Console;
public class Moneda
{
    public int _lanzamientos { get; private set;}
    public void Lanzar()
    {
        _lanzamientos++;
        if (Random.Shared.Next(0, 2) <= 1)
        {
            WriteLine("CARA");
        }
        else
        {
            WriteLine("CRUZ");
        }
    }

    
}