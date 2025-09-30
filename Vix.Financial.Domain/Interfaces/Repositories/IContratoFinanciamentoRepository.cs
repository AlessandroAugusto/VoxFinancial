using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vox.Financial.Domain.Requests;
using Vox.Financial.Domain.Responses;

namespace Vox.Financial.Domain.Interfaces.Repositories
{
    public interface IContratoFinanciamentoRepository
    {
        /// <summary>
        /// Insere contrato de financiamento do cliente
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PadraoResponse> InsertContratoFinanciamentoAsync(ContratoFinanciamentoRequest request);
        /// <summary>
        /// Seleciona Contrato de financiamento do cliente por CPF/CNPJ
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<ContratoFinanciamentoResponse> SelectContratoFinanciamentoAsync(ContratoFinanciamentoRequest request);
        /// <summary>
        /// Apaga contrato de financiamento do cliente por CPF/CNPJ
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PadraoResponse> DeleteContratoFinanciamentoAsync(ContratoFinanciamentoRequest request);
        /// <summary>
        /// Seleciona contrato de financiamento por identificador (id)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ContratoFinanciamentoResponse> SelectContratoByIdFinanciamentoAsync(Guid id);
        /// <summary>
        /// Seleciona pagamento de parcela do contrato de financiamento por identificador (id)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<PagamentoContratoFinanciamentoResponse> SelectPagamentoByIdFinanciamentoAsync(Guid id);
        /// <summary>
        /// Seleciona os pagamentos de parcelas pagas por id de contrato
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<PagamentoContratoFinanciamentoResponse> SelectPagamentoByIdContratoPagasFinanciamentoAsync(Guid id);
        /// <summary>
        /// Altera a parcela do contrato de financiamento por identificador (id) para paga
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<PadraoResponse> UpdatePagamentoContratoFinanciamentoAsync(PagamentoContratoFinanciamentoRequest request);
    }
}
