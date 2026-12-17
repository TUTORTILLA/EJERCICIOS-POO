namespace StarWarsPOO.Services;
using StarWarsPOO.Models;

public class SimuladorBatalla
{

    private static SimuladorBatalla? _instancia;

    private SimuladorBatalla() { }
    
    public static SimuladorBatalla Instancia => _instancia ??= new SimuladorBatalla();


    public int Tamaño { get; set; }
    
    private Droide[,] _droidesMatriz = GeneradorDeDroides.Instancia.GenerarDroides(Tamaño);
}