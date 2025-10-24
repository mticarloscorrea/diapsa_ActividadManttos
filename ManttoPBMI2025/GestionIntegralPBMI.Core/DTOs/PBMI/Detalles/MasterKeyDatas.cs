using GestionIntegralPBMI.Infraestructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionIntegralPBMI.Core.DTOs.PBMI.Detalles
{
    public class MasterKeyDatas
    {
        public string masterKey { get; set; }
        public DateOnly masterDate { get; set; }
        public int actividadesTotales { get; set; }
        public int ejercicioInicial { get; set; }
        public int ejercicioFinal { get; set; }
        public List<MasterKeyDetalles> masterKeyDetalles { get; set; }

    }
}
