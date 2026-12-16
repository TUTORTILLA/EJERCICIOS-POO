namespace EjercicioGasolineraPOO.Models;

public class Socio
{
    public int Id { get;  private set; }
    private static int _contadorId = 0; //Debe ser static para que se comparta por todas las instancias
    public string Titular { get; private set; }
    public double Saldo { get; private set; }
    public double LitrosAcumulados  { get; private set; } // + un método Rellenar() o algo así
    
    public DateTime FechaNacimiento { get; private set; }
    public Vehículo TipoVehiculo { get; private set; }    
    
    public enum Vehículo
    {
        Diesel = 1,
        Gasolina = 2
    };


    public Socio(string titular, double saldo, double litrosAcumulados, DateTime fechaNacimiento, Vehículo tipoVehiculo)
    {
        Id = ++_contadorId;
        Titular = titular;
        Saldo = saldo;
        LitrosAcumulados = litrosAcumulados;
        FechaNacimiento = fechaNacimiento;
        TipoVehiculo = tipoVehiculo;
    }

    public void CobrarSaldo(double saldoCobro)
    {
        Saldo -= saldoCobro;
    }

    public void RecargarSaldo(double saldoRecarga)
    {
        Saldo += saldoRecarga;
    }



    public override string ToString() =>
        $"Cuenta de {Titular}\nSaldo: {Saldo}\n Litros acumulados: {LitrosAcumulados}\nTipo de Vehículo: {TipoVehiculo}\nFecha de nacimiento: {FechaNacimiento}";
    

    
}