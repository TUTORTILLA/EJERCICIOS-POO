using static System.Console;
using Ejercicio4POO.Models;

//Creamos a los futbolistas

var futbolista1 = new Futbolista("Izan", 50.00, Futbolista.Posición.Delantero);
var futbolista3 = new Futbolista("Morata", 20.00, Futbolista.Posición.Centro);
var futbolista2 = new Futbolista("Ronaldo", 100.00, Futbolista.Posición.Defensa);

WriteLine(futbolista1.ToString());
WriteLine(futbolista2.ToString());
WriteLine(futbolista3.ToString());