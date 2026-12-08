namespace Ejercicio18POO.Models;

public class Canción
{
    public string Titulo { get; init; } //Pongo todo init ya que una canción no es "mutable"
    public string Artista { get; init; }
    public int DuraciónSegundos  { get; init; }

    
}