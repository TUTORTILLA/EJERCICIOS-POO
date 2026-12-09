namespace EjercicioGasolineraPOO.Models;
using static System.Console;


public static class Repostar
{
    public static void PedirLitros(int tipoCombustible, out double precio) //Si es 1, es diesel. Si es 2, es gasolina
    {
        precio = 0;
        int inputPlayer;
        do
        { 
            Clear();
            Write("CANTIDAD DE LITROS A REPOSTAR: ");
            int.TryParse(ReadLine(), out inputPlayer);

            if (inputPlayer <= 0)
                WriteLine("ERROR: SELECCIONA UNA CANTIDAD MÍNIMA");
            else
            {
                WriteLine($"Se van a recargar {inputPlayer} Litros ");
                var coste = CalcularImporte(inputPlayer, tipoCombustible);
                WriteLine($"Su importe es de {coste:C2}"); //No sale porque le tengo que poner el output encoding utf 8 ese pero no se como se pone
                
                WriteLine("¿Desea confirmar? (SI - NO)");
                string  confirmar = ReadLine()?.ToUpper() ?? "NO";
                if (confirmar == "SI")
                {
                    precio = coste;
                }
                else
                {
                    WriteLine("Se ha cancelado su importe");
                }
            }
        }while (inputPlayer <= 0);
    }
    
    public static double CalcularImporte(int litros, int tipo)
    {
        if (tipo == 1) //Diesel
        {
            return litros * ConfiguraciónGasolinera.GetDiesel();
        }
        else //Gasolina
        {
            return litros * ConfiguraciónGasolinera.GetGasolina();
        }
    }

    public static bool TieneSaldo(Socio s1, double precio)
    {
        if (s1.Saldo >= precio)
        {
            return true;
        }
        return false;
    }
}