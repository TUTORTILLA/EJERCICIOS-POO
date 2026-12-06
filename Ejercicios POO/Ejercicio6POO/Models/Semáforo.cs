namespace Ejercicio6POO.Models;

public  class Semáforo
{
    public static EstadoSemaforo estadoSemaforo { get; set; }
    private static int _posicionSemáforo = 0;

    public enum EstadoSemaforo
    {
        Rojo,
        Ambar,
        Verde
    }

    public static void Pasar()
    {
        estadoSemaforo = (EstadoSemaforo)_posicionSemáforo;
        if (_posicionSemáforo < 2)
        {
            _posicionSemáforo++;
        }
        else
        {
            _posicionSemáforo = 0;
        }
        
    }

    public override string ToString() => $"Semáforo en : {estadoSemaforo.ToString()}";
}