namespace CalculadoraEVTC.Models;

public class CalculoRequest
{
    public decimal ValorAplicado { get; set; }
    public DateTime DataAplicacao { get; set; }
    public DateTime DataFinal { get; set; }
    public string Indexador { get; set; } = "SQI";
}

