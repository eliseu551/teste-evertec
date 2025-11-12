namespace CalculadoraEVTC.Models;

public class CalculoResponse
{
    public decimal FatorAcumulado { get; set; }
    public decimal ValorAtualizado { get; set; }
    public string Mensagem { get; set; } = string.Empty;
}

