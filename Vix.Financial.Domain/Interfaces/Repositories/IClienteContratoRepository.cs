using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vox.Financial.Domain.Responses;

namespace Vox.Financial.Domain.Interfaces.Repositories
{
    public interface IClienteContratoRepository
    {
        /// <summary>
        /// Consulta resumo de cliente por CPF/CNPJ
        /// </summary>
        /// <param name="cpfCnpj"></param>
        /// <returns></returns>
        Task<ClienteResumoResponse> SelecionaResumoCliente(String cpfCnpj);
    }
}
