using System.Globalization;
using TableroXP.Modelos;

namespace TableroXP.Utils;

public static class Formateador
{
    private static readonly CultureInfo Cultura = new("es-ES");

    public static string FormatearXp(decimal xp) => $"{xp.ToString("N0", Cultura)} XP";
}