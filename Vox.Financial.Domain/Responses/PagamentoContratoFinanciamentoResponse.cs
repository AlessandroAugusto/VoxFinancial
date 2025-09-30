using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vox.Financial.Domain.Enums;

namespace Vox.Financial.Domain.Responses
{
    public class PagamentoContratoFinanciamentoResponse : PadraoResponse
    {
        public List<PagamentoContratoFinanciamento> listaPagamentoContrato { get; set; }

        public class PagamentoContratoFinanciamento
        {
            public Guid id { get; set; }
            public Guid idContrato { get; set; }
            public decimal ValorParcela { get; set; }
            public DateTime DataVencimento { get; set; }
            public decimal SaldoDevedor { get; set; }
            public IdentificadorPagamento IdentificadorPagamento { get; set; }
        }
    }
}
