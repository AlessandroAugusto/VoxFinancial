using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vox.Financial.Domain.Enums;

namespace Vox.Financial.Domain.Responses
{
    public class ContratoFinanciamentoResponse : PadraoResponse
    {
        public List<ContratoFinanciamento> listaContratos {  get; set; }

        public class ContratoFinanciamento
        {
            public Guid ContratoId { get; set; }
            public string ClienteCpfCnpj { get; set; }
            public decimal ValorTotal { get; set; }
            public double TaxaMensal { get; set; }
            public int PrazoMeses { get; set; }
            public DateTime DataVencimentoPrimeiraParcela { get; set; }
            public TipoVeiculo TipoVeiculo { get; set; }
            public CondicaoVeiculo CondicaoVeiculo { get; set; }
        }
    }
}
