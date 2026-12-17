using System.Text.RegularExpressions;
using static System.Console;
using Serilog;
using StarWarsPOO.Services;


Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("logs/miapp.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();


var p1 = SimuladorBatalla.Instancia;

int tamañoMatriz = int.TryParse(args[0], out int i) ? i : 0;

int numDrones = int.TryParse(args[1], out int n) ? n : 0;

int tiempo = int.TryParse(args[2], out int m) ? m : 0;

ComprobarArgumentos();

return;

void ComprobarArgumentos()
{
    string patron = @"^[0-9]{1,}-[0-9]{1,}-[0-9]{1,}$";
    bool patronValido = false;
    if (tamañoMatriz == 0 || numDrones == 0 || tiempo == 0)
    {
        WriteLine("Los argumentos son incorrectos");
        do
        {
            Write("Vuelve a escribirlos así (N-N-N) :");
            string inputPlayer = ReadLine()?.Trim() ?? string.Empty;

            patronValido = Regex.IsMatch(inputPlayer, patron);
            if (!patronValido)
                WriteLine("Patrón incorrecto");
            string[] partes = inputPlayer.Split("-");
            if (int.Parse(partes[0]) == 0 || int.Parse(partes[1]) == 0 || int.Parse(partes[2]) == 0)
            {
                WriteLine("No pueden ser 0");
            }
            if(int.Parse(partes[1]) > int.Parse(partes[0]) * int.Parse(partes[0]))
                WriteLine("No caben tantos droides el la matriz");
        } while (!patronValido);

    }
    
}
