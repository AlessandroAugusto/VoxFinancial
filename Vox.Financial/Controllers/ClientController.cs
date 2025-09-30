using System.Diagnostics;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Vox.Financial.Domain.Interfaces.Services;
using Vox.Financial.Domain.Responses;

namespace Vox.Financial.API.Controllers
{
    [Route("api/clientes")]
    [ApiController]
    [Produces("application/json")]
    public class ClientController : ControllerBase
    {
        private readonly ILogger<ClientController> _logger;
        private IClienteContratoService _clienteContratoService;

        public ClientController(ILogger<ClientController> logger, IClienteContratoService clienteContratoService)
        {
            _logger = logger;
            _clienteContratoService = clienteContratoService;
        }

        [HttpGet("{cpfCnpj}/resumo")]
        [ProducesResponseType(typeof(ResumoClienteResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> FindCustomerSummary([FromHeader(Name = "x-correlation-id")] string correlationId,
                                                    [FromHeader(Name = "x-idempotency-id")] string idempotencyId,
                                                    [FromHeader(Name = "Token")] string tokenBearer,
                                                    [FromRoute] string cpfCnpj)
        {
            var stopwatch = Stopwatch.StartNew();

            string token = Request.Headers.Authorization.ToString();
            token = token.Replace("Bearer", "").Trim();

            if (string.IsNullOrWhiteSpace(token))
                return Unauthorized("Token não preenchido");

            if (string.IsNullOrWhiteSpace(cpfCnpj))
                return BadRequest("Por favor preencher o cpf/Cnpj do Contrato");

            if (Guid.TryParse(correlationId, out Guid guidCorrelationId))
                guidCorrelationId = Guid.NewGuid();

            var result = await _clienteContratoService.GetCustomerSummaryAsync(cpfCnpj);

            if (result.IsSuccess)
            {
                _logger.LogInformation(correlationId, "GET", HttpContext.Request.GetDisplayUrl(), System.Net.HttpStatusCode.OK, cpfCnpj, result, stopwatch.ElapsedMilliseconds);
                return Ok(result);
            }

            _logger.LogInformation(correlationId, "GET", HttpContext.Request.GetDisplayUrl(), System.Net.HttpStatusCode.NotFound, cpfCnpj, result, stopwatch.ElapsedMilliseconds);
            return NotFound(result);
        }
    }
}
