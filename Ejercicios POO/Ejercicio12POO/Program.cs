using static System.Console;
using Ejercicio12POO.Models;

var tamagotchi1 = new Tamagotchi("Abichuelo");


int playerInput = 0;
bool salir = false;
do
{
    WriteLine("===TAMAGOTCHI===");
    WriteLine($"1. Alimentar a {tamagotchi1._nombre}");
    WriteLine($"2. Jugar con {tamagotchi1._nombre}");
    WriteLine($"3. Acostar a {tamagotchi1._nombre}");
    WriteLine($"4. Ver ficha de {tamagotchi1._nombre}");
    WriteLine($"5. Salir");
    Write("Opción: ");
    int.TryParse(ReadLine().Trim(), out playerInput);

    if (playerInput <= 0 || playerInput > 5)
        WriteLine("Elige una opción válida");
    else
    {
        switch (playerInput)
        {
            case 1:
                try
                {
                    tamagotchi1.Alimentar();
                }
                catch (ArgumentException e)
                {
                    WriteLine(e.Message);
                }
                break;
            case 2:
                try
                {
                    tamagotchi1.Jugar(); 
                }
                catch (ArgumentException e)
                {
                    WriteLine(e.Message);
                }
                break;
            case 3:
                tamagotchi1.Dormir();
                break;
            case 4:
                WriteLine(tamagotchi1.ToString());
                WriteLine(tamagotchi1.EstaContento() ? "Tu tamagotchi SÍ está contento": "Tu tamagotchi NO está contento");
                break;
            case 5: 
                Salir();
                salir = true;
                break;
        }
    }
    
    
}while(!salir);


void Salir()
{
    Clear();
    WriteLine("Hasta luego!!!");
}