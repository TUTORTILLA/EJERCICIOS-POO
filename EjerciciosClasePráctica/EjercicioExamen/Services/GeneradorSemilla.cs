using TableroXP.Modelos;

namespace TableroXP.Services;

public class GeneradorSemilla
{

    private static GeneradorSemilla? _instancia;

    private GeneradorSemilla() { }

    public static GeneradorSemilla Instancia => _instancia ??= new GeneradorSemilla();


    public Personaje[] GenerarSemilla() => new[]
    {
        new Personaje("Marta", 1250, true),
        new Personaje("Diego", 980, false),
        new Personaje("Lucía", 1430, true),
        new Personaje("Omar", 750, false),
        new Personaje("Nora", 300, false)
    };

}