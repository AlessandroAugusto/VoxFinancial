using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vox.Financial.Domain.Requests;
using Vox.Financial.Domain.Responses;

namespace Vox.Financial.Domain.Interfaces.Services
{
    public interface IContratoFinanciamentoService
    {
        /// <summary>
        /// Insere contrato de financiamento
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PadraoResponse> PostContratoFinanciamentoAsync(ContratoFinanciamentoRequest request);
        /// <summary>
        /// Seleciona contrato de financiamento
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<ContratoFinanciamentoResponse> GetContratoFinanciamentoAsync(ContratoFinanciamentoRequest request);
        /// <summary>
        /// Apaga contrato de financiamento
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PadraoResponse> DeleteContratoFinanciamentoAsync(ContratoFinanciamentoRequest request);
        /// <summary>
        /// Insere o pagamento de parcela de contrato de financiamento por id da parcela
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<PadraoResponse> PostPaymentContractAsync(Guid id);
    }
}
