using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vox.Financial.Domain.Enums;

namespace Vox.Financial.Domain.Requests
{
    public class ContratoFinanciamentoRequest
    {
        public required Guid ContratoId { get; set; }
        public required string ClienteCpfCnpj {  get; set; }
        public required decimal ValorTotal { get; set; }
        public required double TaxaMensal {  get; set; }
        public required int PrazoMeses {  get; set; }
        public required DateTime DataVencimentoPrimeiraParcela { get; set; }
        public required TipoVeiculo TipoVeiculo { get; set; }
        public required CondicaoVeiculo CondicaoVeiculo { get; set; }

    }
}
