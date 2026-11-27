namespace AgenciaTurismo.Services;

public delegate decimal CalculateDelegate(decimal preco);

public static class Calculos
{
    public static decimal AplicarDescontoDezPorCento(decimal preco) => Math.Round(preco * 0.90m, 2);

    public static readonly CalculateDelegate CalcularDesconto = AplicarDescontoDezPorCento;

    // (tamanho do pacote em dias, preço da diária) => valor total da reserva
    public static readonly Func<int, int, decimal> CalcularValorTotal = (dias, diaria) => (decimal)dias * diaria;
}
