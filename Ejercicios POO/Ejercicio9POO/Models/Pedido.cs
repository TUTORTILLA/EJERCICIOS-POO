namespace Ejercicio9POO.Models;

public class Pedido
{
    private int _id;
    private string _cliente;

    public static int TotalPedidosCreados { get; private set; } //Si es estático, no pertenece a ningún objeto, es algo propio de la clase. Por eso si quiero acceder a él, puedo acceder solamente escribiendo Pedido.TotalPedidosCreados

    public Pedido(int id, string cliente)
    {
        _id = id;
        _cliente = cliente;
        TotalPedidosCreados++;
    }
}