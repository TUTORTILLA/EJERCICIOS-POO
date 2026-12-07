using System.Globalization;
using static System.Console;
using Ejercicio11POO.Models;
using System.Text;

OutputEncoding = Encoding.UTF8;
CultureInfo esES = new CultureInfo("es-ES"); //No sirve para nada aquí, pero lo pongo igual :)
var producto1 = new Producto(){Precio = 234.2m};

WriteLine($"Precio producto 1: {producto1.Precio:C2}");

//producto1.Precio = 23.2m; //No se puede hacer