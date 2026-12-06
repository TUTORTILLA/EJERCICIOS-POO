using static System.Console;
using Ejercicio2POO.Clases;


var canal = new Canal();

//Pongo un nombre
canal.Nombre = "TitoDev";

//Ponemos seguidores
canal.GanarSeguidores(500);
WriteLine(canal.Seguidores); //Utilizo el get que tiene

//Empezamos directo
canal.Emitir(true);

//Mostramos todo
WriteLine(canal.ToString());