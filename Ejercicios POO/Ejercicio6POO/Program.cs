using static System.Console;
using Ejercicio6POO.Models;

var semaforo = new Semáforo();
while (true)
{
    Semáforo.Pasar();
    WriteLine(semaforo.ToString());
    Thread.Sleep(2000);
    Clear();
}