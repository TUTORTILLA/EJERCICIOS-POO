namespace StarWarsPOO.Services;
using StarWarsPOO.Models;

public class GeneradorDeDroides
{
    private static GeneradorDeDroides? _instancia; //Singleton

    private GeneradorDeDroides() { }

    public static GeneradorDeDroides Instancia => _instancia ??= new GeneradorDeDroides();

    public Random Rnd = new Random();

    public Droide[,] GenerarDroides(int tamaño)
    {
        Droide[,] listaDroides = new Droide[tamaño, tamaño];
        for (int i = 0; i < tamaño; i++)
        {
            for (int j = 0; j < tamaño; j++)
            {
                
                int probabilidad = Rnd.Next(101); 

                if (probabilidad < 30) // 0 a 29 -> 30% de probabilidad
                {
                    listaDroides[i, j] = new Droide(Droide.TipoDroide.SW348);
                }
                else if (probabilidad < 80) // 30 a 79 -> 50% de probabilidad (30 + 50)
                {
                    listaDroides[i, j] = new Droide(Droide.TipoDroide.SW447);
                }
                else // 80 a 99 -> 20% de probabilidad (el resto hasta 100)
                {
                    listaDroides[i, j] = new Droide(Droide.TipoDroide.SW421);
                }
            }
        }

        return listaDroides;
    }
}