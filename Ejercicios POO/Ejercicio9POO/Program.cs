using static System.Console;
using Ejercicio9POO.Models;

var p1 = new Pedido(123123, "Juan");
var p2 = new Pedido(12312313, "Matias Prats");
var p3 = new Pedido(1211, "Pedro");

WriteLine($"Total de pedidos: {Pedido.TotalPedidosCreados}");