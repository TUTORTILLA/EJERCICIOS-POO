namespace Ejercicio11POO.Models;

public class Producto
{
    public decimal Precio 
    { 
        get;
        init //para que solo se pueda inicializar y no cambiar
        {
            if (value < 0)
                throw new ArgumentException("No se puede tener un precio negativo");
            field = value;
        }
    }
}