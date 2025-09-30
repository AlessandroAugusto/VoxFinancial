using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vox.Financial.Domain.Enums
{
    public enum CondicaoVeiculo
    {
        [Description("Veiculo novo")]
        NOVO = 1,
        [Description("Veiculo usado")]
        USADO = 2,
        [Description("Veiculo seminovo")]
        SEMINOVO = 3
    }
}
