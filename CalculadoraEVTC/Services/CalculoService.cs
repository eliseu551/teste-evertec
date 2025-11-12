using CalculadoraEVTC.Data;
using CalculadoraEVTC.Models;
using Microsoft.EntityFrameworkCore;

namespace CalculadoraEVTC.Services;

public class CalculoService : ICalculoService
{
    private readonly ApplicationDbContext _context;
    private readonly IBusinessDayService _businessDayService;

    public CalculoService(ApplicationDbContext context, IBusinessDayService businessDayService)
    {
        _context = context;
        _businessDayService = businessDayService;
    }

    public decimal CalcularFatorDiario(decimal taxaAnual)
    {
        var baseValue = 1 + (taxaAnual / 100);
        var exponent = 1.0 / 252.0;
        var fatorDiario = Math.Pow((double)baseValue, exponent);

        return Math.Round((decimal)fatorDiario, 8, MidpointRounding.AwayFromZero);
    }

    public decimal CalcularFatorAcumulado(List<decimal> fatoresDiarios)
    {
        if (fatoresDiarios == null || fatoresDiarios.Count == 0)
        {
            return 1.0m;
        }

        decimal produto = 1.0m;
        foreach (var fator in fatoresDiarios)
        {
            produto *= fator;
        }

        return TruncateDecimal(produto, 16);
    }

    public decimal CalcularValorAtualizado(decimal valorAplicado, decimal fatorAcumulado)
    {
        var valorCalculado = valorAplicado * fatorAcumulado;
        return TruncateDecimal(valorCalculado, 8);
    }

    public async Task<CalculoResponse> CalcularInvestimentoAsync(CalculoRequest request)
    {
        try
        {
            var dataInicioRentabilidade = request.DataAplicacao.AddDays(1);
            var dataFinal = request.DataFinal;

            if (dataInicioRentabilidade >= dataFinal)
            {
                return new CalculoResponse
                {
                    FatorAcumulado = 1.0m,
                    ValorAtualizado = request.ValorAplicado,
                    Mensagem = "Período insuficiente para cálculo de rentabilidade."
                };
            }

            var diasUteis = _businessDayService.GetBusinessDaysBetween(dataInicioRentabilidade, dataFinal);

            if (diasUteis.Count == 0)
            {
                return new CalculoResponse
                {
                    FatorAcumulado = 1.0m,
                    ValorAtualizado = request.ValorAplicado,
                    Mensagem = "Não há dias úteis no período informado."
                };
            }

            var fatoresDiarios = new List<decimal>();

            var todasCotacoes = await _context.Cotacoes
                .Where(c => c.Indexador == request.Indexador)
                .ToListAsync();

            if (!todasCotacoes.Any())
            {
                return new CalculoResponse
                {
                    Mensagem = $"Não foram encontradas cotações para o indexador {request.Indexador}."
                };
            }

            foreach (var diaUtil in diasUteis)
            {
                var diaAnteriorUtil = _businessDayService.GetPreviousBusinessDay(diaUtil);
                
                var cotacao = todasCotacoes
                    .Where(c => c.Data.Date == diaAnteriorUtil.Date)
                    .OrderByDescending(c => c.Data)
                    .FirstOrDefault();

                if (cotacao == null)
                {
                    cotacao = todasCotacoes
                        .Where(c => c.Data.Date <= diaAnteriorUtil.Date)
                        .OrderByDescending(c => c.Data)
                        .FirstOrDefault();
                }

                if (cotacao == null)
                {
                    return new CalculoResponse
                    {
                        Mensagem = $"Não foi encontrada cotação para o dia {diaAnteriorUtil:dd/MM/yyyy} (dia útil anterior a {diaUtil:dd/MM/yyyy}). Total de cotações disponíveis: {todasCotacoes.Count}"
                    };
                }

                var fatorDiario = CalcularFatorDiario(cotacao.Valor);
                fatoresDiarios.Add(fatorDiario);
            }

            var fatorAcumulado = CalcularFatorAcumulado(fatoresDiarios);

            var valorAtualizado = CalcularValorAtualizado(request.ValorAplicado, fatorAcumulado);

            return new CalculoResponse
            {
                FatorAcumulado = fatorAcumulado,
                ValorAtualizado = valorAtualizado,
                Mensagem = "Cálculo realizado com sucesso."
            };
        }
        catch (Exception ex)
        {
            return new CalculoResponse
            {
                Mensagem = $"Erro ao calcular investimento: {ex.Message}"
            };
        }
    }

    private decimal TruncateDecimal(decimal value, int decimalPlaces)
    {
        var multiplier = (decimal)Math.Pow(10, decimalPlaces);
        return Math.Truncate(value * multiplier) / multiplier;
    }
}

