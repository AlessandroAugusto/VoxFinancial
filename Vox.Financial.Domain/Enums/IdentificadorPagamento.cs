using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vox.Financial.Domain.Enums
{
    public enum IdentificadorPagamento
    {
        [Description("Parcela em aberto")]
        Aberto = 1,
        [Description("Parcela paga em dia")]
        Dia = 2,
        [Description("Parcela paga com atraso")]
        Atraso = 3,
        [Description("Parcela paga antecipada")]
        Antecipado = 4,
        [Description("Parcela em atraso")]
        Atrasada=5
    }
}
