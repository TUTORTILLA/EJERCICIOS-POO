using System.Text.RegularExpressions;
using TableroXP.Modelos;
using TableroXP.Utils;
using static System.Console;

namespace TableroXP.Services;

public class SistemaJuego
{
    private static SistemaJuego? _instancia; //Hacemos un singleton para verificar que no se cree más de una vez
    private SistemaJuego() { }

    public static SistemaJuego Instancia => _instancia ??= new SistemaJuego();

    //Matriz de Personajes
    private Personaje[] lista = GeneradorSemilla.Instancia.GenerarSemilla();    
    
    public void EmpezarJuego()
    {
        bool salir = false;
        do
        {
            WriteLine("===MENÚ===");
            WriteLine("1. Ganar XP");
            WriteLine("2. Gastar XP");
            WriteLine("3. Regalar XP");
            WriteLine("4. Listar Personajes");
            WriteLine("5. Salir");
            Write("Opción a elegir: ");

            if (!int.TryParse(ReadLine(), out int opcionMenu) || opcionMenu > 5 || opcionMenu < 1)
                WriteLine("ERROR: Introduzca un valor válido");
            else
            {
                switch (opcionMenu)
                {
                    case 1:
                        GanarXp();
                        break;
                    case 2:
                        GastarXp();
                        break;
                    case 3:
                        RegalarXp();
                        break;
                    case 4:
                        ListarPersonajes();
                        break;
                    case 5:
                        Salir();
                        salir = true;
                        break;
                }
            }

        } while (!salir);
    }
    private void GanarXp()
    {
        string patrón = @"^[A-Z]{2}[0-9]{2}:[0-9]{1,}$";
        bool patrónVálido = false;
        bool salir = false;
        do
        {
            WriteLine("Introduzca de la siguiente forma su clave y la cantidad a ganar: CLAVE:CANTIDAD");
            string inputPlayer = ReadLine()?.Trim().ToUpper() ?? "";
            patrónVálido = Regex.IsMatch(inputPlayer, patrón);
            string[] partes = inputPlayer.Split(":");
            if (!patrónVálido)
                WriteLine("Introduce correctamente la clave (CLAVE:CANTIDAD)");
            else if (int.Parse(partes[1]) < 0)
                WriteLine("No puedes ganar 0 o menos XP");
            else
            {
                if (ValidarClave(partes[0], out int indice))
                {
                    lista[indice].GanarXpPersonaje(int.Parse(partes[1])); //Le pasamos la parte de "Cantidad"
                    salir = true;
                }
                else
                {
                    WriteLine("No se ha encontrado esa clave");
                }
            }
        } while (!salir);
    }

    private bool ValidarClave(string clave, out int indice)
    {
        indice = -1;
        for (int i = 0; i < lista.Length; i++)
        {
            if (lista[i].ClaveFormateada == clave)
            {
                indice = i;
                return true;
            }
        }

        return false;
    }

    private void GastarXp()
    {
        string patrón = @"^[A-Z]{2}[0-9]{2}:[0-9]{1,}$";
        bool patrónVálido = false;
        bool salir = false;
        do
        {
            WriteLine("Introduzca de la siguiente forma su clave y la cantidad a gastar: CLAVE:CANTIDAD");
            string inputPlayer = ReadLine()?.Trim().ToUpper() ?? "";
            patrónVálido = Regex.IsMatch(inputPlayer, patrón);
            string[] partes = inputPlayer.Split(":");
            if (!patrónVálido)
                WriteLine("Introduce correctamente la clave (CLAVE:CANTIDAD)");
            else if (int.Parse(partes[1]) < 0)
                WriteLine("No puedes gastar 0 o menos XP");
            else
            {
                if (ValidarClave(partes[0], out int indice))
                {
                    if(lista[indice].Xp < 0)
                        WriteLine("Tu XP ya es 0, no puedes gastar más");
                    else
                    {
                        lista[indice].GastarXpPersonaje(int.Parse(partes[1])); //Le pasamos la parte de "Cantidad"
                    }
                    salir = true;
                }
                else
                {
                    WriteLine("No se ha encontrado esa clave");
                }
            }
        } while (!salir);
    }

    private void RegalarXp()
    {
        string patrón = @"^[A-Z]{2}[0-9]{2}:[A-Z]{2}[0-9]{2}:[0-9]{1,}$";
        bool patrónVálido = false;
        bool salir = false;
        do
        {
            WriteLine("Introduzca de la siguiente forma su clave del jugador que regala, la clave del jugador que recibe y la cantidad a regalar: CLAVE:CLAVE:CANTIDAD");
            string inputPlayer = ReadLine()?.Trim().ToUpper() ?? "";
            patrónVálido = Regex.IsMatch(inputPlayer, patrón);
            string[] partes = inputPlayer.Split(":");
            if (!patrónVálido)
                WriteLine("Introduce correctamente la clave (CLAVE:CANTIDAD)");
            else if (int.Parse(partes[2]) < 0)
                WriteLine("No puedes gastar 0 o menos XP");
            else
            {
                if (ValidarClave(partes[0], out int indice) && ValidarClave(partes[1], out int indice2))
                {
                    if(partes[0] == partes[1])
                        WriteLine("Los dos jugadores son el mismo");
                    else if(lista[indice].Xp < 0)
                        WriteLine("La XP del primer jugador ya es 0, no puede gastar más");
                    else
                    {
                        lista[indice].GastarXpPersonaje(int.Parse(partes[2])); //Le pasamos la parte de "Cantidad"
                        lista[indice2].GanarXpPersonaje(int.Parse(partes[2])); //Sumamos la cantidad al segundo jugador
                    }
                    salir = true;
                }
                else
                {
                    WriteLine("No se ha encontrado esa clave");
                }
            }
        } while (!salir);
    }

    private void ListarPersonajes()
    {
        for (int i = 0; i < lista.Length - 1; i++)
        {
            if (lista[i].Xp > lista[i + 1].Xp)
            {
                (lista[i], lista[i + 1]) = (lista[i + 1], lista[i]);
                i = -1;
            }
        }

        for (int n = 0; n < lista.Length; n++)
        {
            WriteLine(lista[n].ToString());
        }
    }

    private void Salir()
    {
        WriteLine("Hasta luego !!!");
    }
    
    
    

}