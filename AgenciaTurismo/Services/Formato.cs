using System.Globalization;

namespace AgenciaTurismo.Services;

public static class Formato
{
    public static readonly CultureInfo Br = new("pt-BR");

    public static string Moeda(decimal valor) => valor.ToString("C", Br);
    public static string Data(DateTime data) => data.ToString("dd/MM/yyyy", Br);
}
