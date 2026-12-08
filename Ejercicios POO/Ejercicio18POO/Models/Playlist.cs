namespace Ejercicio18POO.Models;
using static System.Console;
using Ejercicio18POO.Models;

public class Playlist
{
    private static Canción[]? _playlist = new Canción[10];
    public static int NumCanciones { get; set; }
    
    public static void Agregar(Canción cancion)
    {
        for (int i = 0; i < _playlist.Length; i++)
        {
            if (_playlist[i] == null)
            {
                _playlist[i] = cancion;
                NumCanciones++;
                Clear();
                WriteLine($"Canción añadida con éxito! : {cancion.Titulo}");
                return;
            }
        }
        WriteLine("No hay más hueco en la playlist");
    }

    public static void Quitar(string título)
    {
        for (int i = 0; i < _playlist?.Length; i++)
        {
            if (_playlist?[i].Titulo == título)
            {
                _playlist?[i] = null;
                NumCanciones--;
                Clear();
                WriteLine($"Canción quitada con éxito! : {título}");
                return;
            }
            else
            {
                WriteLine("No se ha encontrado esa canción");
            }
        }
    }

    public static void Mostrar()
    {
        int indice = 1;
        WriteLine();
        WriteLine($"TU PLAYLIST: {NumCanciones} CANCIONES");
        for (int i = 0; i < _playlist?.Length; i++)
        {
            if (_playlist?[i] != null)
            {
                WriteLine($"{indice} - {_playlist[i].Titulo} - Artista: {_playlist[i].Artista} - Duración: {_playlist[i].DuraciónSegundos} segundos");
                indice++;
            }
        }

        WriteLine();
        WriteLine();
    }

   
}