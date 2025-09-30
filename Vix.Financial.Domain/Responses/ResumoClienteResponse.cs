using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vox.Financial.Domain.Responses
{
    public class ResumoClienteResponse : PadraoResponse
    {
        public int QuantidadeContratosAtivos {  get; set; }
        public int TotalParcelas { get; set; }
        public int ParcelasPagas { get; set; }
        public int ParcelasEmAtraso { get; set; }
        public int ParcelasAVencer {  get; set; }
        public decimal SaldoDevedorConsolidado { get; set; }
    }
}
