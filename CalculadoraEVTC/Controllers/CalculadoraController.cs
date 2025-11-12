using CalculadoraEVTC.Models;
using CalculadoraEVTC.Services;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraEVTC.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CalculadoraController : ControllerBase
{
    private readonly ICalculoService _calculoService;
    private readonly ILogger<CalculadoraController> _logger;

    public CalculadoraController(ICalculoService calculoService, ILogger<CalculadoraController> logger)
    {
        _calculoService = calculoService;
        _logger = logger;
    }

    /// <summary>
    /// Calcula o fator acumulado e o valor atualizado de um investimento
    /// </summary>
    /// <param name="request">Dados do investimento: valor aplicado, data de aplicação, data final e indexador</param>
    /// <returns>Fator acumulado e valor atualizado do investimento</returns>
    [HttpPost("calcular")]
    [ProducesResponseType(typeof(CalculoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CalculoResponse>> CalcularInvestimento([FromBody] CalculoRequest request)
    {
        if (request == null)
        {
            return BadRequest("Request não pode ser nulo.");
        }

        if (request.ValorAplicado <= 0)
        {
            return BadRequest("O valor aplicado deve ser maior que zero.");
        }

        if (request.DataFinal <= request.DataAplicacao)
        {
            return BadRequest("A data final deve ser posterior à data de aplicação.");
        }

        if (string.IsNullOrWhiteSpace(request.Indexador))
        {
            return BadRequest("O indexador deve ser informado.");
        }

        try
        {
            var resultado = await _calculoService.CalcularInvestimentoAsync(request);
            
            if (!string.IsNullOrEmpty(resultado.Mensagem) && resultado.Mensagem.Contains("Erro"))
            {
                return BadRequest(resultado);
            }

            return Ok(resultado);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao calcular investimento");
            return StatusCode(500, new CalculoResponse
            {
                Mensagem = $"Erro interno do servidor: {ex.Message}"
            });
        }
    }
}

