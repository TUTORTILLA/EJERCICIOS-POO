namespace Ejercicio2POO.Clases;

public class Canal
{
    public string Nombre { get; set; }
    public int Seguidores { get; private set; }
    public bool EnDirecto { get; private set; }

    public bool Emitir(bool directo)
    {
        return  EnDirecto == directo; 
    }

    public void GanarSeguidores(int n)
    {
        if (n < 0)
            throw new ArgumentException("Los seguidores no pueden ser negativos");
        Seguidores += n;
    }
    
    public override string ToString() => $"Nombre: {Nombre}, Seguidores: {Seguidores}, Estado: {(EnDirecto? "En directo" : "Offline")}";


}