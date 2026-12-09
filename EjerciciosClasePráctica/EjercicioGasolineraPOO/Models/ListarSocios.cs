namespace EjercicioGasolineraPOO.Models;
using static System.Console;
public static class ListarSocios
{
    public static void ListarAscendente(Socio[] valores)
    {
        
        for (int i = 0; i < valores.Length - 1; i++)
        {
            if (valores[i].LitrosAcumulados > valores[i + 1].LitrosAcumulados)
            {
                (valores[i], valores[i + 1]) = (valores[i + 1], valores[i]);
                i = -1;
            }
        }
        for (int j = 0; j < valores.Length; j++)
        {
            WriteLine($"SOCIO {j + 1}: {valores[j].Titular} | ID: {valores[j].Id} - {valores[j].LitrosAcumulados} L");
        }
    }
}