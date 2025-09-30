using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vox.Financial.Domain.Responses;

namespace Vox.Financial.Domain.Interfaces.Services
{
    public interface IClienteContratoService
    {
        /// <summary>
        /// Busca de Resumo do cliente por CPF/CNPJ
        /// </summary>
        /// <param name="cpfCnpj"></param>
        /// <returns></returns>
        Task<ClienteResumoResponse> GetCustomerSummaryAsync(string cpfCnpj);
    }
}
