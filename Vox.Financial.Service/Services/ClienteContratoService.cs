using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Vox.Financial.Domain.Interfaces.Repositories;
using Vox.Financial.Domain.Interfaces.Services;
using Vox.Financial.Domain.Responses;

namespace Vox.Financial.Service.Services
{
    public class ClienteContratoService : IClienteContratoService
    {
        private readonly ILogger<ClienteContratoService> _logger;
        private IClienteContratoRepository _clienteRepository;

        public ClienteContratoService(ILogger<ClienteContratoService> logger, IClienteContratoRepository clienteRepository)
        {
            _logger = logger;
            _clienteRepository = clienteRepository;
        }

        public async Task<ClienteResumoResponse> GetCustomerSummaryAsync(string cpfCnpj)
        {
            var response = new ClienteResumoResponse();
            try
            {
                var retorno = await _clienteRepository.SelecionaResumoCliente(cpfCnpj);

                if (retorno != null)
                {
                    if (retorno.IsSuccess == true)
                    {
                        response = retorno;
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
                        _logger.LogInformation("Resumo do cliente não localizado.");
                    }
                }
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = "Não foi possível encontrar o resumo do cliente";
                response.StatusCode = StatusCodes.Status417ExpectationFailed;
                _logger.LogError(ex, ex.Message);
                throw;
            }

            return response;
        }
    }
}
