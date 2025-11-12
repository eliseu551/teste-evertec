using CalculadoraEVTC.Models;

namespace CalculadoraEVTC.Services;

public interface ICalculoService
{
    Task<CalculoResponse> CalcularInvestimentoAsync(CalculoRequest request);
    decimal CalcularFatorDiario(decimal taxaAnual);
    decimal CalcularFatorAcumulado(List<decimal> fatoresDiarios);
    decimal CalcularValorAtualizado(decimal valorAplicado, decimal fatorAcumulado);
}

