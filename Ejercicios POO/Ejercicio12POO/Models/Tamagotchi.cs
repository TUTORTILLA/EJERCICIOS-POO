namespace Ejercicio12POO.Models;
using static System.Console;

public class Tamagotchi
{
    //Estado
    public string _nombre { get; }
    private int _hambre;
    private int _felicidad;
    
    //Comportamiento
    public Tamagotchi(string nombre)
    {
        _nombre = nombre; //ponemos el nombre
    }

    public void Alimentar()
    {
        if (_hambre >= 100)
        { 
            throw new ArgumentException("Tu tamagotchi está lleno ya, deja de darle comida");
            _hambre = 100;
        }
        WriteLine("Tu tamagotchi está comiendo! Ahora tiene menos hambre");
        _hambre += 20;
    }

    public void Jugar()
    {
        if (_hambre <= 0)
            throw new ArgumentException("Tu tamagotchi necesita comer algo para jugar");
        WriteLine("Tu tamagotchi está jugando! Le sube la felicidad");
        _hambre -= 10; //Restamos hambre

        if (_felicidad >= 100)
            throw new ArgumentException("Tu tamagotchi está super contento!!! Ya no puede ser más feliz");
        _felicidad += 20;
    }

    public void Dormir()
    {
        WriteLine("Tu tamagotchi está durmiendo ahora, no le despiertes");
    }

    public bool EstaContento()
    {
        if (_hambre < 50 || _felicidad < 50)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public override string ToString() =>
        $"Tu tamagotchi {_nombre}: \nComida: {_hambre} / 100 \nFelicidad: {_felicidad} / 100";
}