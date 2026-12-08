using static System.Console;
using Ejercicio18POO.Models;


bool salir = false;
int inputPlayer = 0;

do
{
    WriteLine("1. Agregar Canción");
    WriteLine("2. Quitar Canción");
    WriteLine("3. Mostrar Playlist");
    WriteLine("4. Salir");
    
    int.TryParse(ReadLine(), out inputPlayer);


    if (inputPlayer < 1 || inputPlayer > 4)
    {
        Clear();
        WriteLine("Introduce un valor válido");
    }
    else
    {
        switch (inputPlayer)
        {
            case 1:
                Write("Nombre artista: ");
                string nombreArtista = ReadLine()?.Trim() ?? "Desconocido";
                Write("Título canción: ");
                string título = ReadLine()?.Trim() ?? "Desconocido";
                Write("Duración canción: ");
                int duración = int.TryParse(ReadLine()?.Trim(), out int i) ? i : 0;
                Playlist.Agregar(new Canción(){Artista = nombreArtista, Titulo = título, DuraciónSegundos = duración});
                break;
            case 2:
                Write("Nombre de la canción: ");
                string nombreCanción = ReadLine()?.Trim() ?? "";
                Playlist.Quitar(nombreCanción);
                break;
            case 3:
                Playlist.Mostrar();
                break;
            case 4:
                salir = true;
                Salir();
                break;
                
        }
    }
}while(!salir);


return;

void Salir()
{
    WriteLine("Hasta pronto!!!");
}