using StarWarsPOO.Structs;

namespace StarWarsPOO.Models;

public class Droide
{
    public int EnergiaActual;
    public int EnergiaMaxima;
    public Coordenada Coordenadas;
    private int _velocidad;
    private int _defensa;
    private TipoDroide _tipoDroide;
    public enum TipoDroide{SW348 , SW447, SW421 };

    public Random Rnd = new Random();

    public Droide(TipoDroide tipoDroide)
    {
        _tipoDroide = tipoDroide;
        if (_tipoDroide == TipoDroide.SW348) //PRIMER DROIDE
        {
            EnergiaMaxima = 50;
            EnergiaActual = EnergiaMaxima;
            _defensa = 0; //No tiene defensa
            _velocidad = 0; //No tiene velocidad
        }
        else if (_tipoDroide == TipoDroide.SW447) //SEGUNDO DROIDE
        {
            EnergiaMaxima = 100;
            EnergiaActual = EnergiaMaxima;

            _defensa = Rnd.Next(9, 13); //Entre 9 y 12
            _velocidad = 0; //No tiene velocidad
        }
        else if (_tipoDroide == TipoDroide.SW421) //TERCER DROIDE (Valdría poner "else" y ya)
        {
            EnergiaMaxima = Rnd.Next(100, 151); //Entre 100 y 150
            EnergiaActual = EnergiaMaxima;

            _defensa = 0; //No tiene defensa
            _velocidad = Rnd.Next(10, 31); //Entre 10 y 30
        }
    }
}