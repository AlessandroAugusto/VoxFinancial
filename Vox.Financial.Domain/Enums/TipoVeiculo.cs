using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vox.Financial.Domain.Enums
{
    public enum TipoVeiculo
    {
        [Description("Automovel")]
        AUTOMOVEL = 1,
        [Description("Moto")]
        MOTO = 2,
        [Description("Caminhao")]
        CAMINHAO = 3,
        [Description("Van")]
        VAN = 4,
        [Description("Furgao")]
        FURGAO = 5,
        [Description("Onibus")]
        ONIBUS = 6
    }
}
