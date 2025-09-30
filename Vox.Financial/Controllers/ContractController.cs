using System.Diagnostics;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Vox.Financial.Domain.Interfaces.Services;
using Vox.Financial.Domain.Requests;
using Vox.Financial.Domain.Responses;
using Vox.Financial.Domain.Uteis;

namespace Vox.Financial.API.Controllers
{
    [Route("api/contratos")]
    [ApiController]
    [Produces("application/json")]
    public class ContractController : ControllerBase
    {
        private readonly ILogger<ContractController> _logger;
        private readonly Validador _validador;
        private readonly IContratoFinanciamentoService _contratoFinanciamentoService;

        public ContractController(ILogger<ContractController> logger, Validador validador, IContratoFinanciamentoService contratoFinanciamentoService)
        {
            _logger = logger;
            _validador = validador;
            _contratoFinanciamentoService = contratoFinanciamentoService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(PadraoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> PostContracts([FromHeader(Name = "x-correlation-id")] string correlationId,
                                                    [FromHeader(Name = "x-idempotency-id")] string idempotencyId,
                                                    [FromHeader(Name = "Token")] string tokenBearer,
                                                    [FromQuery] ContratoFinanciamentoRequest request)
        {
            var stopwatch = Stopwatch.StartNew();

            string token = tokenBearer.ToString();
            token = token.Replace("Bearer", "").Trim();

            if (string.IsNullOrWhiteSpace(token))
                return Unauthorized("Token não preenchido");

            if (string.IsNullOrWhiteSpace(request.ContratoId.ToString()))
                return BadRequest("Por favor preencher o Id do Contrato");

            if (string.IsNullOrWhiteSpace(request.ClienteCpfCnpj.ToString()))
                return BadRequest("Por favor preencher o Cpf/Cnpj do Contrato");

            if (!_validador.ValidaCpfCnpj(request.ClienteCpfCnpj))
                return BadRequest("Por favor preencher o Cpf/Cnpj Válido");

            if (string.IsNullOrWhiteSpace(request.ValorTotal.ToString()))
                return BadRequest("Por favor preencher o Valor Total do Contrato");

            if (string.IsNullOrWhiteSpace(request.TaxaMensal.ToString()))
                return BadRequest("Por favor preencher a Taxa Mensal do Contrato");

            if (string.IsNullOrWhiteSpace(request.PrazoMeses.ToString()))
                return BadRequest("Por favor preencher o Prazo em Meses do Contrato");

            if (string.IsNullOrWhiteSpace(request.DataVencimentoPrimeiraParcela.ToString()))
                return BadRequest("Por favor preencher a Data de Vencimento da Primeira Parcela do Contrato");

            if (string.IsNullOrWhiteSpace(request.TipoVeiculo.ToString()))
                return BadRequest("Por favor preencher o Tipo do Veiculo do Contrato");

            if (string.IsNullOrWhiteSpace(request.CondicaoVeiculo.ToString()))
                return BadRequest("Por favor preencher a Condicao do Veiculo do Contrato");

            if (Guid.TryParse(correlationId, out Guid guidCorrelationId))
                guidCorrelationId = Guid.NewGuid();

            var result = await _contratoFinanciamentoService.PostContratoFinanciamentoAsync(request);

            if (result.IsSuccess)
            {
                _logger.LogInformation(correlationId, "POST", HttpContext.Request.GetDisplayUrl(), System.Net.HttpStatusCode.OK, request, result, stopwatch.ElapsedMilliseconds);
                return Ok(result);
            }

            _logger.LogInformation(correlationId, "POST", HttpContext.Request.GetDisplayUrl(), System.Net.HttpStatusCode.NotFound, request, result, stopwatch.ElapsedMilliseconds);
            return NotFound(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(ContratoFinanciamentoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetContracts([FromHeader(Name = "x-correlation-id")] string correlationId,
                                                    [FromHeader(Name = "x-idempotency-id")] string idempotencyId,
                                                    [FromHeader(Name = "Token")] string tokenBearer,
                                                    [FromQuery] ContratoFinanciamentoRequest request)
        {
            var stopwatch = Stopwatch.StartNew();

            string token = Request.Headers.Authorization.ToString();
            token = token.Replace("Bearer", "").Trim();

            if (string.IsNullOrWhiteSpace(token))
                return Unauthorized("Token não preenchido");

            if (string.IsNullOrWhiteSpace(request.ContratoId.ToString()))
                return BadRequest("Por favor preencher o Id do Contrato");

            if (string.IsNullOrWhiteSpace(request.ClienteCpfCnpj.ToString()))
                return BadRequest("Por favor preencher o Cpf/Cnpj do Contrato");

            if (!_validador.ValidaCpfCnpj(request.ClienteCpfCnpj))
                return BadRequest("Por favor preencher o Cpf/Cnpj Válido");

            if (string.IsNullOrWhiteSpace(request.ValorTotal.ToString()))
                return BadRequest("Por favor preencher o Valor Total do Contrato");

            if (string.IsNullOrWhiteSpace(request.TaxaMensal.ToString()))
                return BadRequest("Por favor preencher a Taxa Mensal do Contrato");

            if (string.IsNullOrWhiteSpace(request.PrazoMeses.ToString()))
                return BadRequest("Por favor preencher o Prazo em Meses do Contrato");

            if (string.IsNullOrWhiteSpace(request.DataVencimentoPrimeiraParcela.ToString()))
                return BadRequest("Por favor preencher a Data de Vencimento da Primeira Parcela do Contrato");

            if (string.IsNullOrWhiteSpace(request.TipoVeiculo.ToString()))
                return BadRequest("Por favor preencher o Tipo do Veiculo do Contrato");

            if (string.IsNullOrWhiteSpace(request.CondicaoVeiculo.ToString()))
                return BadRequest("Por favor preencher a Condicao do Veiculo do Contrato");

            if (Guid.TryParse(correlationId, out Guid guidCorrelationId))
                guidCorrelationId = Guid.NewGuid();

            var result = await _contratoFinanciamentoService.GetContratoFinanciamentoAsync(request);

            if (result.IsSuccess)
            {
                _logger.LogInformation(correlationId, "POST", HttpContext.Request.GetDisplayUrl(), System.Net.HttpStatusCode.OK, request, result, stopwatch.ElapsedMilliseconds);
                return Ok(result);
            }

            _logger.LogInformation(correlationId, "POST", HttpContext.Request.GetDisplayUrl(), System.Net.HttpStatusCode.NotFound, request, result, stopwatch.ElapsedMilliseconds);
            return NotFound(result);
        }

        [HttpDelete]
        [ProducesResponseType(typeof(PadraoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteContracts([FromHeader(Name = "x-correlation-id")] string correlationId,
                                                    [FromHeader(Name = "x-idempotency-id")] string idempotencyId,
                                                    [FromHeader(Name = "Token")] string tokenBearer,
                                                    [FromQuery] ContratoFinanciamentoRequest request)
        {
            var stopwatch = Stopwatch.StartNew();

            string token = Request.Headers.Authorization.ToString();
            token = token.Replace("Bearer", "").Trim();

            if (string.IsNullOrWhiteSpace(token))
                return Unauthorized("Token não preenchido");

            if (string.IsNullOrWhiteSpace(request.ContratoId.ToString()))
                return BadRequest("Por favor preencher o Id do Contrato");

            if (string.IsNullOrWhiteSpace(request.ClienteCpfCnpj.ToString()))
                return BadRequest("Por favor preencher o Cpf/Cnpj do Contrato");

            if (!_validador.ValidaCpfCnpj(request.ClienteCpfCnpj))
                return BadRequest("Por favor preencher o Cpf/Cnpj Válido");

            if (string.IsNullOrWhiteSpace(request.ValorTotal.ToString()))
                return BadRequest("Por favor preencher o Valor Total do Contrato");

            if (string.IsNullOrWhiteSpace(request.TaxaMensal.ToString()))
                return BadRequest("Por favor preencher a Taxa Mensal do Contrato");

            if (string.IsNullOrWhiteSpace(request.PrazoMeses.ToString()))
                return BadRequest("Por favor preencher o Prazo em Meses do Contrato");

            if (string.IsNullOrWhiteSpace(request.DataVencimentoPrimeiraParcela.ToString()))
                return BadRequest("Por favor preencher a Data de Vencimento da Primeira Parcela do Contrato");

            if (string.IsNullOrWhiteSpace(request.TipoVeiculo.ToString()))
                return BadRequest("Por favor preencher o Tipo do Veiculo do Contrato");

            if (string.IsNullOrWhiteSpace(request.CondicaoVeiculo.ToString()))
                return BadRequest("Por favor preencher a Condicao do Veiculo do Contrato");

            if (Guid.TryParse(correlationId, out Guid guidCorrelationId))
                guidCorrelationId = Guid.NewGuid();

            var result = await _contratoFinanciamentoService.DeleteContratoFinanciamentoAsync(request);

            if (result.IsSuccess)
            {
                _logger.LogInformation(correlationId, "DELETE", HttpContext.Request.GetDisplayUrl(), System.Net.HttpStatusCode.OK, request, result, stopwatch.ElapsedMilliseconds);
                return Ok(result);
            }

            _logger.LogInformation(correlationId, "DELETE", HttpContext.Request.GetDisplayUrl(), System.Net.HttpStatusCode.NotFound, request, result, stopwatch.ElapsedMilliseconds);
            return NotFound(result);
        }

        [HttpPost("{id}/pagamentos")]
        [ProducesResponseType(typeof(PadraoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> PostContracts([FromHeader(Name = "x-correlation-id")] string correlationId,
                                                    [FromHeader(Name = "x-idempotency-id")] string idempotencyId,
                                                    [FromHeader(Name = "Token")] string tokenBearer,
                                                    [FromRoute] Guid id)
        {
            var stopwatch = Stopwatch.StartNew();

            string token = Request.Headers.Authorization.ToString();
            token = token.Replace("Bearer", "").Trim();

            if (string.IsNullOrWhiteSpace(token))
                return Unauthorized("Token não preenchido");

            if (string.IsNullOrWhiteSpace(id.ToString()))
                return BadRequest("Por favor preencher o Id da parcela do contrato");

            if (Guid.TryParse(correlationId, out Guid guidCorrelationId))
                guidCorrelationId = Guid.NewGuid();

            var result = await _contratoFinanciamentoService.PostPaymentContractAsync(id);

            if (result.IsSuccess)
            {
                _logger.LogInformation(correlationId, "DELETE", HttpContext.Request.GetDisplayUrl(), System.Net.HttpStatusCode.OK, id, result, stopwatch.ElapsedMilliseconds);
                return Ok(result);
            }

            _logger.LogInformation(correlationId, "DELETE", HttpContext.Request.GetDisplayUrl(), System.Net.HttpStatusCode.NotFound, id, result, stopwatch.ElapsedMilliseconds);
            return NotFound(result);
        }
    }
}
