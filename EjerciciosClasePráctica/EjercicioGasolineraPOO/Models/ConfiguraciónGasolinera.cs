namespace EjercicioGasolineraPOO.Models;

public static class ConfiguraciónGasolinera
{
    private static double _precioDiesel = 1.6;
    private static double _precioGasolina = 1.4;
    public static void VerPrecios()
    {
        string msj = $"Precio Diesel = {_precioDiesel} \nPrecio Gasolina = {_precioGasolina}";
        Console.WriteLine(msj);
    }
    
    public static double GetDiesel() => _precioDiesel;
    public static double GetGasolina() => _precioGasolina;
}