using System.ComponentModel;
using EjercicioGasolineraPOO.Models;
using static System.Console;


//Voy a hacer un array de socios
Socio[] socios = new  Socio[8];

//Pongo semilla de socios (full IA) --Para poner una fecha hay que poner "new", interesante
var s1 = new Socio("Ana Busado Demi", 125.50, 340.5, new DateTime(1988, 4, 12), Socio.Vehículo.Diesel);
var s2 = new Socio("Lola Montero", 42.00, 85.0, new DateTime(1995, 11, 23), Socio.Vehículo.Gasolina);
var s3 = new Socio("Nethan Yahoo", 0.00, 1210.75, new DateTime(1979, 2, 5), Socio.Vehículo.Diesel);
var s4 = new Socio("Joaquim Ecorri", 89.90, 15.2, new DateTime(2001, 7, 30), Socio.Vehículo.Gasolina);
var s5 = new Socio("Tumira Minabo", 210.15, 640.0, new DateTime(1983, 9, 18), Socio.Vehículo.Diesel);
var s6 = new Socio("Abraham Elano", 15.75, 230.4, new DateTime(1992, 12, 1), Socio.Vehículo.Gasolina);
var s7 = new Socio("Alberto Canenes", 310.00, 980.0, new DateTime(1974, 6, 14), Socio.Vehículo.Diesel);
var s8 = new Socio("Felipe Neduro", 5.20, 45.8, new DateTime(1999, 3, 27), Socio.Vehículo.Gasolina);

WriteLine("====BIENVENIDO A REP-LUNA====");
AsignarSocios(socios);
MenúPrincipal();


return;

void AsignarSocios(Socio[] valores)
{
    Socio[] semillas = { s1, s2, s3, s4, s5, s6, s7, s8 };
    for (int i = 0; i < valores.Length; i++)
    {
        valores[i] = semillas[i];
    }
}

void MenúPrincipal()
{ 
    bool salir = false;
    int opciónInput;
    do
    {
        WriteLine("1. Acceder a SOCIO");
        WriteLine("2. Listar Socios");
        WriteLine("3. Ver Precios Actuales");
        WriteLine("4. Salir");
        Write("Opción: ");
        if (!int.TryParse(ReadLine(), out opciónInput))
        {
            WriteLine("Opción NO VÁLIDA");
        }
        else
        {
            switch (opciónInput)
            {
                case 1:
                    MenuSocio(socios);
                    break;
                case 2:
                    ListarSocios.ListarAscendente(socios);
                    break;
                case 3:
                    ConfiguraciónGasolinera.VerPrecios();
                    break;
                case 4:
                    Salir();
                    salir = true;
                    break;
                default:
                    WriteLine("Opción NO VÁLIDA");
                    break;
            }
        }


    } while (!salir);
}

void MenuSocio(Socio[]  valores)
{
    bool socioEncontrado = false;
    int idSocio;
    int indiceSocioSeleccionado = -1;
    do
    {
        WriteLine("ID SOCIO: ");
        idSocio = int.TryParse(ReadLine(), out int id) ? id : 0;

        for (int i = 0; i < valores.Length; i++)
        {
            if (valores[i].Id == idSocio)
            {
                socioEncontrado = true;
                indiceSocioSeleccionado = i;
            }
        }
        if(!socioEncontrado)
            WriteLine("No se ha encontrado a ningún socio con ese ID");
        else
            WriteLine($"Socio encontrado, bienvenido {valores[indiceSocioSeleccionado].Titular}");

    } while (!socioEncontrado);

    int inputPlayer;
    do
    {
        WriteLine($"===CUENTA DE {valores[indiceSocioSeleccionado].Titular}===");
        WriteLine("1. Repostar Gasolina");
        WriteLine("2. Recargar Saldo");
        WriteLine("3. Ver Ficha (Información)");
        WriteLine("4. Salir");

        if (!int.TryParse(ReadLine(), out inputPlayer))
            WriteLine("Introduce un valor válido");
        else
        {
            switch (inputPlayer)
            {
                case 1:
                    WriteLine($"Combustible que se va a usar: {valores[indiceSocioSeleccionado].TipoVehiculo}");
                    Repostar.PedirLitros((int)valores[indiceSocioSeleccionado].TipoVehiculo, out double precio);
                    if (Repostar.TieneSaldo(valores[indiceSocioSeleccionado], precio))
                    {
                        valores[indiceSocioSeleccionado].CobrarSaldo(precio);
                    }
                    else
                    {
                        WriteLine("No tienes suficiente saldo, se ha cancelado el servicio");
                    }

                    break;

                case 2:
                    Write("Saldo a recargar: ");
                    int.TryParse(ReadLine(), out int saldoRecarga);
                    valores[indiceSocioSeleccionado].RecargarSaldo(saldoRecarga);
                    WriteLine($"Se ha añadido saldo correctamente. Su saldo: {valores[indiceSocioSeleccionado].Saldo}");
                    break;
                
                case 3:
                    Clear();
                    WriteLine("====FICHA====");
                    WriteLine(valores[indiceSocioSeleccionado].ToString());
                    break;

                case 4: //Salir
                    return;
                
                default:
                    WriteLine("ERROR: introduce un valor válido");
                    break;

            }
        }

    } while (true);  //salimos con un return
}

void Salir()
{
    WriteLine("Hasta luego!!");
}