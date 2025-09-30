using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Vox.Financial.Domain.Interfaces.Services;
using Vox.Financial.Domain.Responses;
using Vox.Financial.Domain.Requests;
using Vox.Financial.Domain.Enums;
using Vox.Financial.Domain.Interfaces.Repositories;
using System.Security.Cryptography.X509Certificates;

namespace Vox.Financial.Service.Services
{
    public class ContratoFinanciamentoService : IContratoFinanciamentoService
    {
        private readonly ILogger _logger;
        private IContratoFinanciamentoRepository _contratoFinanciamentoRepository;
        public ContratoFinanciamentoService(ILogger logger, IContratoFinanciamentoRepository contratoFinanciamentoRepository)
        {
            _logger = logger;
            _contratoFinanciamentoRepository = contratoFinanciamentoRepository;
        }

        public async Task<PadraoResponse> PostContratoFinanciamentoAsync(ContratoFinanciamentoRequest request)
        {
            var response = new PadraoResponse();

            try
            {
                var retorno = await _contratoFinanciamentoRepository.InsertContratoFinanciamentoAsync(request);

                if (retorno != null)
                {
                    if (retorno.IsSuccess == true)
                    {
                        response.IsSuccess = retorno.IsSuccess;
                        response.Message = retorno.Message;
                        response.StatusCode = retorno.StatusCode;
                        _logger.LogInformation("Executado com sucesso.");
                    }
                    else
                    {
                        response.IsSuccess = retorno.IsSuccess;
                        response.Message = retorno.Message;
                        response.StatusCode = retorno.StatusCode;
                        _logger.LogInformation("Contrato não inserido.");
                    }
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Não foi possível inserir o contrato.";
                response.StatusCode = StatusCodes.Status417ExpectationFailed;
                _logger.LogError(ex, ex.Message);
                throw;
            }
            return response;
        }

        public async Task<ContratoFinanciamentoResponse> GetContratoFinanciamentoAsync(ContratoFinanciamentoRequest request)
        {
            var response = new ContratoFinanciamentoResponse();

            try
            {
                var retorno = await _contratoFinanciamentoRepository.SelectContratoFinanciamentoAsync(request);

                if (retorno != null)
                {
                    if (retorno.IsSuccess == true)
                    {
                        response.IsSuccess = retorno.IsSuccess;
                        response.Message = retorno.Message;
                        response.StatusCode = retorno.StatusCode;
                        response.listaContratos = retorno.listaContratos;
                        _logger.LogInformation("Executado com sucesso.");
                    }
                    else
                    {
                        response.IsSuccess = retorno.IsSuccess;
                        response.Message = retorno.Message;
                        response.StatusCode = retorno.StatusCode;
                        _logger.LogInformation("Contrato não localizado.");
                    }
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Não foi possível encontrar o contrato";
                response.StatusCode = StatusCodes.Status417ExpectationFailed;
                _logger.LogError(ex, ex.Message);
                throw;
            }

            return response;
        }

        public async Task<PadraoResponse> DeleteContratoFinanciamentoAsync(ContratoFinanciamentoRequest request)
        {
            var response = new PadraoResponse();

            try
            {
                var retorno = await _contratoFinanciamentoRepository.DeleteContratoFinanciamentoAsync(request);

                if (retorno != null)
                {
                    if (retorno.IsSuccess == true)
                    {
                        response.IsSuccess = retorno.IsSuccess;
                        response.Message = retorno.Message;
                        response.StatusCode = retorno.StatusCode;
                        _logger.LogInformation("Executado com sucesso.");
                    }
                    else
                    {
                        response.IsSuccess = retorno.IsSuccess;
                        response.Message = retorno.Message;
                        response.StatusCode = retorno.StatusCode;
                        _logger.LogInformation("Contrato não localizado.");
                    }
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Não foi possível excluir o contrato";
                response.StatusCode = StatusCodes.Status417ExpectationFailed;
                _logger.LogError(ex, ex.Message);
                throw;
            }

            return response;
        }

        public async Task<PadraoResponse> PostPaymentContractAsync(Guid id)
        {
            var request = new PagamentoContratoFinanciamentoRequest();
            var response = new PadraoResponse();
            try
            {
                var pagamento = await _contratoFinanciamentoRepository.SelectPagamentoByIdFinanciamentoAsync(request.id);
                var IdContrato = Guid.NewGuid();
                var contrato = new ContratoFinanciamentoResponse();
                var parcelasPagas = new PagamentoContratoFinanciamentoResponse();
                var valorPago = decimal.Zero;
                var saldoDevedor = decimal.Zero;
                DateTime dataVencimento = DateTime.Now;
                if (pagamento != null)
                {
                    foreach (var itemPagamento in pagamento.listaPagamentoContrato)
                    {
                        IdContrato = itemPagamento.idContrato;
                        dataVencimento = itemPagamento.DataVencimento;
                        request.id = itemPagamento.id;
                        request.idContrato = itemPagamento.idContrato;
                        request.ValorParcela = itemPagamento.ValorParcela;
                        request.DataVencimento = itemPagamento.DataVencimento;
                    }
                    contrato = await _contratoFinanciamentoRepository.SelectContratoByIdFinanciamentoAsync(IdContrato);
                }

                if (contrato != null)
                {
                    parcelasPagas = await _contratoFinanciamentoRepository.SelectPagamentoByIdContratoPagasFinanciamentoAsync(IdContrato);
                    foreach (var itemPagos in parcelasPagas.listaPagamentoContrato)
                    {
                        valorPago = valorPago + itemPagos.ValorParcela;
                    }
                    foreach (var itemContrato in contrato.listaContratos)
                    {
                        saldoDevedor = itemContrato.ValorTotal - (valorPago + request.ValorParcela);
                    }
                }

                request.SaldoDevedor = saldoDevedor;

                var comparaDataVencimento = DateTime.Compare(dataVencimento, DateTime.Now);
                if (comparaDataVencimento < 0)
                {
                    request.IdentificadorPagamento = IdentificadorPagamento.Antecipado;
                }else if (comparaDataVencimento == 0)
                {
                    request.IdentificadorPagamento = IdentificadorPagamento.Dia;
                }
                else
                {
                    request.IdentificadorPagamento = IdentificadorPagamento.Atraso;
                }

                var retorno = await _contratoFinanciamentoRepository.UpdatePagamentoContratoFinanciamentoAsync(request);

                if (retorno != null)
                {
                    if (retorno.IsSuccess == true)
                    {
                        response.IsSuccess = retorno.IsSuccess;
                        response.Message = retorno.Message;
                        response.StatusCode = retorno.StatusCode;
                        _logger.LogInformation("Executado com sucesso.");
                    }
                    else
                    {
                        response.IsSuccess = retorno.IsSuccess;
                        response.Message = retorno.Message;
                        response.StatusCode = retorno.StatusCode;
                        _logger.LogInformation("Contrato não localizado.");
                    }
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Não foi possível incluir o pagamento";
                response.StatusCode = StatusCodes.Status417ExpectationFailed;
                _logger.LogError(ex, ex.Message);
                throw;

                throw;
            }

            return response;
        }
    }
}
