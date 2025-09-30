using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vox.Financial.Domain.Responses
{
    public class ClienteResumoResponse : PadraoResponse
    {
        public int QuantidadeContratosAtivos {  get; set; }
        public int QuantidadeParcelas { get; set; }
        public int QuantidadeParcelasPagas { get; set; }
        public int QuantidadeParcelasAtraso { get; set; }
        public int QuantidadeParcelasVencer { get; set; }
        public double PercentualParcelaPagasEmDia { get; set; }
        public decimal SaldoDevedorConsolidado { get; set; }
    }
}
