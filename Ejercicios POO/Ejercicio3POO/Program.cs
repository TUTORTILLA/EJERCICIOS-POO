using static System.Console;
using Ejercicio3POO.Models;

var moneda = new Moneda();

moneda.Lanzar();
moneda.Lanzar();
moneda.Lanzar();
moneda.Lanzar();
moneda.Lanzar();
moneda.Lanzar();
moneda.Lanzar();
moneda.Lanzar();

WriteLine($"Lanzamientos: {moneda._lanzamientos} ");