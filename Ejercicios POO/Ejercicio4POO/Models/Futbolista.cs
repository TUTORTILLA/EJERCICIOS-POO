namespace Ejercicio4POO.Models;

public class Futbolista
{
    public string Nombre { get; init; }
    public double Media { get; set; }
    public Posición Pos { get; init; }

    public enum Posición
    {
        Portero,
        Defensa,
        Centro,
        Delantero
    }

    public Futbolista(string nombre, double media, Posición  posicion)
    {
        Nombre = nombre;
        Media = media;
        Pos = posicion;
    }
    
    public override string ToString() => $"Nombre:  {Nombre}, Media: {Media}, Posición {Pos}";
    
}